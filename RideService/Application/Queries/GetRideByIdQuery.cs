using MediatR;
using RideService.Application.DTOs;

namespace RideService.Application.Queries;

public class GetRideByIdQuery : IRequest<RideDto>
{
    public int Id { get; set; }

    public GetRideByIdQuery(int id)
    {
        Id = id;
    }
}