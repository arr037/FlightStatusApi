using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Enums;
using FlightStatusApi.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FlightStatusApi.Application.Flights.Commands;

/// <summary>
/// Command
/// </summary>
/// <param name="Origin"></param>
/// <param name="Destination"></param>
/// <param name="Departure"></param>
/// <param name="Arrival"></param>
/// <param name="Status"></param>
public record CreateFlightCommand(
    string Origin,
    string Destination,
    DateTimeOffset Departure,
    DateTimeOffset Arrival,
    FlightStatus Status
) : IRequest<IResult>;


/// <summary>
/// Validator
/// </summary>
public class CreateFlightCommandValidator : AbstractValidator<CreateFlightCommand>
{
    public CreateFlightCommandValidator()
    {
        RuleFor(x => x.Origin)
            .NotEmpty().WithMessage("Origin is required")
            .MaximumLength(256).WithMessage("Origin must not exceed 256 characters");

        RuleFor(x => x.Destination)
            .NotEmpty().WithMessage("Destination is required")
            .MaximumLength(256).WithMessage("Destination must not exceed 256 characters");

        RuleFor(x => x.Departure)
            .NotEmpty().WithMessage("Departure time is required");

        RuleFor(x => x.Arrival)
            .NotEmpty().WithMessage("Arrival time is required")
            .GreaterThan(x => x.Departure).WithMessage("Arrival time must be after departure time");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid flight status");
    }
}

/// <summary>
/// Handler
/// </summary>
public class CreateFlightCommandHandler : IRequestHandler<CreateFlightCommand, IResult>
{
    private readonly IFlightRepository _flightRepository;
    private readonly ICacheService _cacheService;
    private readonly ILogger<CreateFlightCommandHandler> _logger;

    public CreateFlightCommandHandler(
        IFlightRepository flightRepository,
        ICacheService cacheService,
        ILogger<CreateFlightCommandHandler> logger)
    {
        _flightRepository = flightRepository;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<IResult> Handle(CreateFlightCommand request, CancellationToken cancellationToken)
    {
        var flight = new Flight
        {
            Origin = request.Origin,
            Destination = request.Destination,
            Departure = request.Departure,
            Arrival = request.Arrival,
            Status = request.Status
        };

        var createdFlight = await _flightRepository.AddAsync(flight);

        _logger.LogInformation("Flight {FlightId} created: {Origin} -> {Destination}",
            createdFlight.Id, createdFlight.Origin, createdFlight.Destination);

        await _cacheService.RemoveByPrefixAsync("flights");

        return Results.Ok(new FlightDto
        {
            Id = createdFlight.Id,
            Origin = createdFlight.Origin,
            Destination = createdFlight.Destination,
            Departure = createdFlight.Departure,
            Arrival = createdFlight.Arrival,
            Status = createdFlight.Status
        });
    }
}
