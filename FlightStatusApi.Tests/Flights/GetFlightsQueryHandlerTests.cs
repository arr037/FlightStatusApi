using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Application.Flights.Queries;
using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Enums;
using FlightStatusApi.Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;

namespace FlightStatusApi.Tests.Flights;

public class GetFlightsQueryHandlerTests
{
    private readonly Mock<IFlightRepository> _flightRepositoryMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly GetFlightsQueryHandler _handler;

    public GetFlightsQueryHandlerTests()
    {
        _flightRepositoryMock = new Mock<IFlightRepository>();
        _cacheServiceMock = new Mock<ICacheService>();
        _handler = new GetFlightsQueryHandler(_flightRepositoryMock.Object, _cacheServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnFlightsFromCache_WhenCacheExists()
    {
        // Arrange
        var cachedFlights = new FlightDto[]
        {
            new() { Id = 1, Origin = "Almaty", Destination = "Astana", Status = FlightStatus.InTime }
        };

        _cacheServiceMock
            .Setup(x => x.GetAsync<FlightDto[]>(It.IsAny<string>()))
            .ReturnsAsync(cachedFlights);

        var query = new GetFlightsQuery(null, null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeOfType<Ok<FlightDto[]>>();
        var okResult = (Ok<FlightDto[]>)result;
        okResult.Value.Should().BeEquivalentTo(cachedFlights);
        _flightRepositoryMock.Verify(x => x.GetAllAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReturnFlightsFromRepository_WhenCacheIsEmpty()
    {
        // Arrange
        var flights = new List<Flight>
        {
            new()
            {
                Id = 1,
                Origin = "Almaty",
                Destination = "Astana",
                Departure = DateTimeOffset.UtcNow,
                Arrival = DateTimeOffset.UtcNow.AddHours(2),
                Status = FlightStatus.InTime
            },
            new()
            {
                Id = 2,
                Origin = "Astana",
                Destination = "Dubai",
                Departure = DateTimeOffset.UtcNow.AddHours(1),
                Arrival = DateTimeOffset.UtcNow.AddHours(5),
                Status = FlightStatus.Delayed
            }
        };

        _cacheServiceMock
            .Setup(x => x.GetAsync<FlightDto[]>(It.IsAny<string>()))
            .ReturnsAsync((FlightDto[]?)null);

        _flightRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(flights);

        var query = new GetFlightsQuery(null, null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeAssignableTo<Ok<IEnumerable<FlightDto>>>();
        _cacheServiceMock.Verify(x => x.SetAsync(It.IsAny<string>(), It.IsAny<IEnumerable<FlightDto>>(), It.IsAny<TimeSpan?>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnFlightsSortedByArrival()
    {
        // Arrange
        var laterArrival = DateTimeOffset.UtcNow.AddHours(10);
        var earlierArrival = DateTimeOffset.UtcNow.AddHours(2);

        var flights = new List<Flight>
        {
            new()
            {
                Id = 1,
                Origin = "Almaty",
                Destination = "Astana",
                Departure = DateTimeOffset.UtcNow,
                Arrival = laterArrival,
                Status = FlightStatus.InTime
            },
            new()
            {
                Id = 2,
                Origin = "Astana",
                Destination = "Dubai",
                Departure = DateTimeOffset.UtcNow,
                Arrival = earlierArrival,
                Status = FlightStatus.Delayed
            }
        };

        _cacheServiceMock
            .Setup(x => x.GetAsync<FlightDto[]>(It.IsAny<string>()))
            .ReturnsAsync((FlightDto[]?)null);

        _flightRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(flights);

        var query = new GetFlightsQuery(null, null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        var okResult = (Ok<IEnumerable<FlightDto>>)result;
        var flightsList = okResult.Value!.ToList();
        flightsList[0].Arrival.Should().Be(earlierArrival);
        flightsList[1].Arrival.Should().Be(laterArrival);
    }
}
