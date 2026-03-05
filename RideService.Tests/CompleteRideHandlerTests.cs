using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using MassTransit;
using MediatR;
using RideService.Application.Commands;
using RideService.Application.Handlers;
using RideService.Data;
using RideService.Entities;
using RideBookingSystem.Contracts.Contracts;
using System.Threading;
using System.Threading.Tasks;

public class CompleteRideHandlerTests
{
    [Fact]
    public async Task Handle_Should_Complete_Ride_And_Publish_Event()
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
            Status = "Assigned"
        };

        context.Rides.Add(ride);
        await context.SaveChangesAsync();

        var publishEndpointMock = new Mock<IPublishEndpoint>();

        var handler = new CompleteRideHandler(
            context,
            publishEndpointMock.Object
        );

        var command = new CompleteRideCommand
        {
            RideId = 1
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert

        // Ride status updated
        var updatedRide = await context.Rides.FirstAsync();
        updatedRide.Status.Should().Be("Completed");

        // Event published
        publishEndpointMock.Verify(
            x => x.Publish(
                It.IsAny<RideCompletedEvent>(),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        // Handler returned Unit
        result.Should().Be(Unit.Value);
    }

    [Fact]
    public async Task Handle_Should_Throw_Exception_When_Ride_Not_Found()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<RideDbContext>()
            .UseInMemoryDatabase("RideDbTest2")
            .Options;

        var context = new RideDbContext(options);

        var publishEndpointMock = new Mock<IPublishEndpoint>();

        var handler = new CompleteRideHandler(
            context,
            publishEndpointMock.Object
        );

        var command = new CompleteRideCommand
        {
            RideId = 999
        };

        // Act
        Func<Task> act = async () =>
            await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Ride not found");
    }
}