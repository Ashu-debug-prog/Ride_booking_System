using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RideService.Application.Handlers;
using RideService.Application.Queries;
using RideService.Data;
using RideService.Entities;

public class GetRideByIdHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_RideDto_When_Ride_Exists()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<RideDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new RideDbContext(options);

        var ride = new Ride
        {
            Id = 1,
            UserId = 10,
            DriverId = 5,
            Status = "Assigned",
            CreatedAt = DateTime.UtcNow
        };

        context.Rides.Add(ride);
        await context.SaveChangesAsync();

        var handler = new GetRideByIdHandler(context);

        var query = new GetRideByIdQuery(1);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.UserId.Should().Be(10);
        result.DriverId.Should().Be(5);
        result.Status.Should().Be("Assigned");
    }
}