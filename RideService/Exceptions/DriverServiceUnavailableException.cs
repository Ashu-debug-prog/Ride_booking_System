namespace RideService.Exceptions;

public class DriverServiceUnavailableException : Exception
{
    public DriverServiceUnavailableException()
        : base("Driver service is currently unavailable")
    {
    }
}