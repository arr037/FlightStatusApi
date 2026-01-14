using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace FlightStatusApi.Application.Flights.Queries;

/// <summary>
/// Query
/// </summary>
/// <param name="Origin"></param>
/// <param name="Destination"></param>
public record GetFlightsQuery(string? Origin, string? Destination) : IRequest<IResult>;

/// <summary>
/// Validator
/// </summary>
public class GetFlightsQueryValidator : AbstractValidator<GetFlightsQuery>
{
    public GetFlightsQueryValidator()
    {
        RuleFor(x => x.Origin)
            .MaximumLength(256).WithMessage("Origin must not exceed 256 characters")
            .When(x => !string.IsNullOrEmpty(x.Origin));

        RuleFor(x => x.Destination)
            .MaximumLength(256).WithMessage("Destination must not exceed 256 characters")
            .When(x => !string.IsNullOrEmpty(x.Destination));
    }
}

/// <summary>
/// Handler
/// </summary>
public class GetFlightsQueryHandler : IRequestHandler<GetFlightsQuery, IResult>
{
    private readonly IFlightRepository _flightRepository;
    private readonly ICacheService _cacheService;
    private const string CacheKeyPrefix = "flights";

    public GetFlightsQueryHandler(IFlightRepository flightRepository, ICacheService cacheService)
    {
        _flightRepository = flightRepository;
        _cacheService = cacheService;
    }

    public async Task<IResult> Handle(GetFlightsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"{CacheKeyPrefix}:{request.Origin ?? "all"}:{request.Destination ?? "all"}";

        var cachedFlights = await _cacheService.GetAsync<FlightDto[]>(cacheKey);
        if (cachedFlights != null)
        {
            return Results.Ok(cachedFlights);
        }

        var flights = await _flightRepository.GetAllAsync(request.Origin, request.Destination);

        var flightDtos = flights
            .OrderBy(f => f.Arrival)
            .Select(f => new FlightDto
            {
                Id = f.Id,
                Origin = f.Origin,
                Destination = f.Destination,
                Departure = f.Departure,
                Arrival = f.Arrival,
                Status = f.Status
            });

        await _cacheService.SetAsync(cacheKey, flightDtos, TimeSpan.FromMinutes(5));

        return Results.Ok(flightDtos);
    }
}