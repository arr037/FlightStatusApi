using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Application.Flights.Commands;
using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Enums;
using FlightStatusApi.Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Moq;

namespace FlightStatusApi.Tests.Flights;

public class CreateFlightCommandHandlerTests
{
    private readonly Mock<IFlightRepository> _flightRepositoryMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly Mock<ILogger<CreateFlightCommandHandler>> _loggerMock;
    private readonly CreateFlightCommandHandler _handler;

    public CreateFlightCommandHandlerTests()
    {
        _flightRepositoryMock = new Mock<IFlightRepository>();
        _cacheServiceMock = new Mock<ICacheService>();
        _loggerMock = new Mock<ILogger<CreateFlightCommandHandler>>();
        _handler = new CreateFlightCommandHandler(
            _flightRepositoryMock.Object,
            _cacheServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateFlight_AndInvalidateCache()
    {
        // Arrange
        var command = new CreateFlightCommand(
            "Almaty",
            "Astana",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddHours(2),
            FlightStatus.InTime);

        var createdFlight = new Flight
        {
            Id = 1,
            Origin = command.Origin,
            Destination = command.Destination,
            Departure = command.Departure,
            Arrival = command.Arrival,
            Status = command.Status
        };

        _flightRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Flight>()))
            .ReturnsAsync(createdFlight);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeOfType<Ok<FlightDto>>();
        var okResult = (Ok<FlightDto>)result;
        okResult.Value!.Id.Should().Be(1);
        okResult.Value.Origin.Should().Be("Almaty");
        okResult.Value.Destination.Should().Be("Astana");
        okResult.Value.Status.Should().Be(FlightStatus.InTime);

        _flightRepositoryMock.Verify(x => x.AddAsync(It.Is<Flight>(f =>
            f.Origin == command.Origin &&
            f.Destination == command.Destination)), Times.Once);

        _cacheServiceMock.Verify(x => x.RemoveByPrefixAsync("flights"), Times.Once);
    }
}
