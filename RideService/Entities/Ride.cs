namespace RideService.Entities;

public class Ride
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int DriverId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}