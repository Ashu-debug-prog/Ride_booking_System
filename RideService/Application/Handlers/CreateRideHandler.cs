using MediatR;
using RideService.Application.Commands;
using RideService.Application.DTOs;
using RideService.Data;
using RideService.Entities;
using RideService.Exceptions;
using System.Net.Http.Json;

namespace RideService.Application.Handlers;

public class CreateRideHandler : IRequestHandler<CreateRideCommand, int>
{
    private readonly RideDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;

    public CreateRideHandler(
        RideDbContext context,
        IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<int> Handle(CreateRideCommand request, CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("DriverService");

        DriverDto driver;

        try
        {
            driver = await client.GetFromJsonAsync<DriverDto>(
                "api/driver/available",
                cancellationToken);
        }
        catch (HttpRequestException)
        {
            throw new DriverServiceUnavailableException();
        }
        catch (TaskCanceledException)
        {
            throw new DriverServiceUnavailableException();
        }

        if (driver == null)
        {
            throw new Exception("No drivers available");
        }

        var ride = new Ride
        {
            UserId = request.UserId,
            DriverId = driver.Id,
            Status = "Assigned",
            CreatedAt = DateTime.UtcNow
        };

        _context.Rides.Add(ride);

        await _context.SaveChangesAsync(cancellationToken);

        return ride.Id;
    }
}