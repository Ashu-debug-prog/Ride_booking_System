using MediatR;
using Microsoft.EntityFrameworkCore;
using RideService.Application.DTOs;
using RideService.Application.Queries;
using RideService.Data;

namespace RideService.Application.Handlers;

public class GetRideByIdHandler : IRequestHandler<GetRideByIdQuery, RideDto>
{
    private readonly RideDbContext _context;

    public GetRideByIdHandler(RideDbContext context)
    {
        _context = context;
    }

    public async Task<RideDto> Handle(GetRideByIdQuery request,
                                      CancellationToken cancellationToken)
    {
        var ride = await _context.Rides
            .Where(r => r.Id == request.Id)
            .Select(r => new RideDto
            {
                Id = r.Id,
                UserId = r.UserId,
                DriverId = r.DriverId,
                Status = r.Status,
                CreatedAt = r.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (ride == null)
            throw new Exception("Ride not found");

        return ride;
    }
}