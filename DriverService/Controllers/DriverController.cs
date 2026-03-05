using DriverService.Data;
using DriverService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace DriverService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriverController : ControllerBase
    {
        private readonly DriverDbContext _context;
        private readonly IDistributedCache _cache;

        public DriverController(DriverDbContext context, IDistributedCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableDriver()
        {
            var cacheKey = "available_drivers";

            // 1️⃣ Check Redis first
            var cachedDrivers = await _cache.GetStringAsync(cacheKey);

            List<Driver>? drivers;

            if (cachedDrivers != null)
            {
                drivers = JsonSerializer.Deserialize<List<Driver>>(cachedDrivers);
            }
            else
            {
                // 2️⃣ If cache miss → fetch from DB
                drivers = await _context.Drivers
                    .Where(d => d.IsAvailable)
                    .ToListAsync();

                if (drivers == null || drivers.Count == 0)
                    return NotFound("No drivers available");

                // 3️⃣ Store result in Redis
                await _cache.SetStringAsync(
                    cacheKey,
                    JsonSerializer.Serialize(drivers),
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    });
            }

            // 4️⃣ Pick first available driver
            var driver = drivers.FirstOrDefault();

            if (driver == null)
                return NotFound("No drivers available");

            // 5️⃣ Assign driver
            driver.IsAvailable = false;
            await _context.SaveChangesAsync();

            // 6️⃣ Clear cache because availability changed
            await _cache.RemoveAsync(cacheKey);

            return Ok(driver);
        }

        [HttpPost]
        public async Task<IActionResult> AddDriver(Driver driver)
        {
            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();

            // Clear cache since driver list changed
            await _cache.RemoveAsync("available_drivers");

            return Ok(driver);
        }
    }
}