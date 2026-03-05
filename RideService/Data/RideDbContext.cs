using Microsoft.EntityFrameworkCore;
using RideService.Entities;

namespace RideService.Data;

public class RideDbContext : DbContext
{
    public RideDbContext(DbContextOptions<RideDbContext> options)
        : base(options) { }

    public DbSet<Ride> Rides => Set<Ride>();
}