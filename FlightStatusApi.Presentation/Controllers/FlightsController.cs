using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Application.Flights.Commands;
using FlightStatusApi.Application.Flights.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightStatusApi.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FlightsController : ControllerBase
{
    private readonly IMediator _mediator;

    public FlightsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all flights, optionally filtered by origin and/or destination
    /// </summary>
    /// <param name="origin">Filter by origin city</param>
    /// <param name="destination">Filter by destination city</param>
    /// <returns>List of flights sorted by arrival time</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FlightDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetFlights([FromQuery] GetFlightsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Create a new flight (Moderator only)
    /// </summary>
    /// <param name="request">Flight details</param>
    /// <returns>Created flight</returns>
    [HttpPost]
    [Authorize(Roles = "Moderator")]
    [ProducesResponseType(typeof(FlightDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IResult> CreateFlight([FromBody] CreateFlightCommand command)
    {
        return await _mediator.Send(command);
    }

    /// <summary>
    /// Update flight status (Moderator only)
    /// </summary>
    /// <param name="id">Flight ID</param>
    /// <param name="request">New status</param>
    /// <returns>Updated flight</returns>
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Moderator")]
    [ProducesResponseType(typeof(FlightDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> UpdateFlightStatus(int id, [FromBody] UpdateFlightStatusCommand command)
    {
        return await _mediator.Send(command);
    }
}
