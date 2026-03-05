using DriverService.Controllers;
using DriverService.Data;
using DriverService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Moq;
using System.Text;
using System.Text.Json;
using Xunit;

public class DriverControllerTests
{
    private readonly Mock<IDistributedCache> _cacheMock;

    public DriverControllerTests()
    {
        _cacheMock = new Mock<IDistributedCache>();
    }

    private DriverDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<DriverDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DriverDbContext(options);
    }

    // Test 1 : Driver returned from Cache
    [Fact]
    public async Task GetAvailableDriver_ReturnsDriver_FromCache()
    {
        var drivers = new List<Driver>
        {
            new Driver { Id = 1, Name = "Ramesh", IsAvailable = true }
        };

        var json = JsonSerializer.Serialize(drivers);
        var bytes = Encoding.UTF8.GetBytes(json);

        _cacheMock.Setup(x => x.GetAsync("available_drivers", default))
                  .ReturnsAsync(bytes);

        var context = GetDbContext();
        var controller = new DriverController(context, _cacheMock.Object);

        var result = await controller.GetAvailableDriver();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var driver = Assert.IsType<Driver>(okResult.Value);

        Assert.Equal("Ramesh", driver.Name);
    }

    // Test 2 : Driver returned from Database
    [Fact]
    public async Task GetAvailableDriver_ReturnsDriver_FromDatabase()
    {
        _cacheMock.Setup(x => x.GetAsync("available_drivers", default))
                  .ReturnsAsync((byte[])null);

        var context = GetDbContext();

        context.Drivers.Add(new Driver
        {
            Id = 1,
            Name = "Suresh",
            IsAvailable = true
        });

        context.SaveChanges();

        var controller = new DriverController(context, _cacheMock.Object);

        var result = await controller.GetAvailableDriver();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var driver = Assert.IsType<Driver>(okResult.Value);

        Assert.Equal("Suresh", driver.Name);
    }

    // Test 3 : No Drivers Available
    [Fact]
    public async Task GetAvailableDriver_ReturnsNotFound_WhenNoDrivers()
    {
        _cacheMock.Setup(x => x.GetAsync("available_drivers", default))
                  .ReturnsAsync((byte[])null);

        var context = GetDbContext();

        var controller = new DriverController(context, _cacheMock.Object);

        var result = await controller.GetAvailableDriver();

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // Test 4 : Driver becomes unavailable after assignment
    [Fact]
    public async Task GetAvailableDriver_MakesDriverUnavailable()
    {
        _cacheMock.Setup(x => x.GetAsync("available_drivers", default))
                  .ReturnsAsync((byte[])null);

        var context = GetDbContext();

        var driver = new Driver
        {
            Id = 1,
            Name = "Mahesh",
            IsAvailable = true
        };

        context.Drivers.Add(driver);
        context.SaveChanges();

        var controller = new DriverController(context, _cacheMock.Object);

        await controller.GetAvailableDriver();

        var updatedDriver = context.Drivers.First();

        Assert.False(updatedDriver.IsAvailable);
    }

    // Test 5 : Cache removed when driver assigned
    [Fact]
    public async Task GetAvailableDriver_RemovesCache()
    {
        _cacheMock.Setup(x => x.GetAsync("available_drivers", default))
                  .ReturnsAsync((byte[])null);

        var context = GetDbContext();

        context.Drivers.Add(new Driver
        {
            Id = 1,
            Name = "Ravi",
            IsAvailable = true
        });

        context.SaveChanges();

        var controller = new DriverController(context, _cacheMock.Object);

        await controller.GetAvailableDriver();

        _cacheMock.Verify(
            x => x.RemoveAsync("available_drivers", default),
            Times.Once);
    }
}