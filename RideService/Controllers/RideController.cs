using MediatR;
using Microsoft.AspNetCore.Mvc;
using RideService.Application.Commands;
using RideService.Application.Queries;

namespace RideService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RideController : ControllerBase
{
    private readonly IMediator _mediator;

    public RideController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // 🔹 Create Ride (Command)
    [HttpPost]
    public async Task<IActionResult> CreateRide(CreateRideCommand command)
    {
        var rideId = await _mediator.Send(command);
        return Ok(new { RideId = rideId });
    }

    // 🔹 Get Ride (Query)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRide(int id)
    {
        var result = await _mediator.Send(new GetRideByIdQuery(id));
        return Ok(result);
    }

    // 🔥 Complete Ride (Command + RabbitMQ Event)
    [HttpPost("complete/{id}")]
    public async Task<IActionResult> CompleteRide(int id)
    {
        await _mediator.Send(new CompleteRideCommand
        {
            RideId = id
        });

        return Ok(new { Message = "Ride Completed Successfully" });
    }
}