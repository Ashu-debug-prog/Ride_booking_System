namespace RideBookingSystem.Contracts.Contracts;

public class RideCompletedEvent
{
    public int RideId { get; set; }
    public int DriverId { get; set; }
    public int UserId { get; set; }
}