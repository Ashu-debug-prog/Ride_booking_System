using MediatR;
using RideService.Data;
using RideBookingSystem.Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using RideService.Application.Commands;
using RideBookingSystem.Contracts.Contracts;

namespace RideService.Application.Handlers;

public class CompleteRideHandler : IRequestHandler<CompleteRideCommand>
{
    private readonly RideDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint;

    public CompleteRideHandler(
        RideDbContext context,
        IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Unit> Handle(
        CompleteRideCommand request,
        CancellationToken cancellationToken)
    {
        var ride = await _context.Rides
            .FirstOrDefaultAsync(r => r.Id == request.RideId, cancellationToken);

        if (ride == null)
            throw new Exception("Ride not found");

        ride.Status = "Completed";
        await _context.SaveChangesAsync(cancellationToken);

        // 🔥 Publish Event to RabbitMQ
        await _publishEndpoint.Publish(new RideCompletedEvent
        {
            RideId = ride.Id,
            DriverId = ride.DriverId,
            UserId = ride.UserId
        }, cancellationToken);

        return Unit.Value;
    }
}