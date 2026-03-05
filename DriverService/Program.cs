using DriverService.Data;
using DriverService.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;

var builder = WebApplication.CreateBuilder(args);

// =============================
// Database Configuration (MySQL)
// =============================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<DriverDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));

// =============================
// Services
// =============================
builder.Services.AddControllers();

//Redis

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
    options.InstanceName = "RideBooking_";
});
// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// =============================
// Build App
// =============================
var app = builder.Build();

// =============================
// Middleware
// =============================
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// =============================
// Apply Migrations + Seed Data
// =============================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DriverDbContext>();

    db.Database.Migrate();

    if (!db.Drivers.Any())
    {
        db.Drivers.AddRange(
            new Driver { Name = "Ramesh", IsAvailable = true },
            new Driver { Name = "Suresh", IsAvailable = true },
            new Driver { Name = "Mahesh", IsAvailable = true }
        );

        db.SaveChanges();
    }
}

// =============================
app.Run();