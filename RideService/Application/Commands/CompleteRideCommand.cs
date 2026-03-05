using MediatR;

namespace RideService.Application.Commands;

public class CompleteRideCommand : IRequest
{
    public int RideId { get; set; }
}