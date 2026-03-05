using Xunit;
using Moq;
using RideService.Application.Handlers;
using RideService.Application.Commands;
using RideService.Data;
using RideService.Entities;
using RideService.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using FluentAssertions;
using Moq.Protected;

public class CreateRideHandlerTests
{
    [Fact]
    public async Task Should_Create_Ride_When_Driver_Available()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<RideDbContext>()
            .UseInMemoryDatabase("RideDbTest")
            .Options;

        var context = new RideDbContext(options);

        var driverDto = new DriverDto
        {
            Id = 1,
            Name = "Ramesh"
        };

        var httpMessageHandler = new Mock<HttpMessageHandler>();

        httpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(driverDto)
            });

        var httpClient = new HttpClient(httpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost/")
        };


        var httpClientFactoryMock = new Mock<IHttpClientFactory>();
        httpClientFactoryMock
            .Setup(x => x.CreateClient("DriverService"))
            .Returns(httpClient);

        var handler = new CreateRideHandler(context, httpClientFactoryMock.Object);

        var command = new CreateRideCommand { UserId = 10 };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeGreaterThan(0);
        context.Rides.CountAsync().Result.Should().Be(1);
    }
}