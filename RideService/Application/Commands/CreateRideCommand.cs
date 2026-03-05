using MediatR;

namespace RideService.Application.Commands;

public class CreateRideCommand : IRequest<int>
{
    public int UserId { get; set; }
}