using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Domain.Enums;
using FlightStatusApi.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;

namespace FlightStatusApi.Application.Flights.Commands;

/// <summary>
/// Command
/// </summary>
/// <param name="Id"></param>
/// <param name="Status"></param>
public record UpdateFlightStatusCommand(int Id, FlightStatus Status) : IRequest<IResult>;

/// <summary>
/// Validator
/// </summary>
public class UpdateFlightStatusCommandValidator : AbstractValidator<UpdateFlightStatusCommand>
{
    public UpdateFlightStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Flight ID must be greater than 0");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid flight status");
    }
}

/// <summary>
/// Handler
/// </summary>
public class UpdateFlightStatusCommandHandler : IRequestHandler<UpdateFlightStatusCommand, IResult>
{
    private readonly IFlightRepository _flightRepository;
    private readonly ICacheService _cacheService;
    private readonly ILogger<UpdateFlightStatusCommandHandler> _logger;

    public UpdateFlightStatusCommandHandler(
        IFlightRepository flightRepository,
        ICacheService cacheService,
        ILogger<UpdateFlightStatusCommandHandler> logger)
    {
        _flightRepository = flightRepository;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<IResult> Handle(UpdateFlightStatusCommand request, CancellationToken cancellationToken)
    {
        var flight = await _flightRepository.GetByIdAsync(request.Id);

        if (flight == null)
        {
            return Results.NoContent();
        }

        var oldStatus = flight.Status;
        flight.Status = request.Status;

        await _flightRepository.UpdateAsync(flight);

        _logger.LogInformation("Flight {FlightId} status updated: {OldStatus} -> {NewStatus}",
            flight.Id, oldStatus, request.Status);

        await _cacheService.RemoveByPrefixAsync("flights");

        return Results.Ok(new FlightDto
        {
            Id = flight.Id,
            Origin = flight.Origin,
            Destination = flight.Destination,
            Departure = flight.Departure,
            Arrival = flight.Arrival,
            Status = flight.Status
        });
    }
}
