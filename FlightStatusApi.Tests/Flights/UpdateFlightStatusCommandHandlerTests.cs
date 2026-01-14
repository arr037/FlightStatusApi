using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Application.Flights.Commands;
using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Enums;
using FlightStatusApi.Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using Moq;

namespace FlightStatusApi.Tests.Flights;

public class UpdateFlightStatusCommandHandlerTests
{
    private readonly Mock<IFlightRepository> _flightRepositoryMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly Mock<ILogger<UpdateFlightStatusCommandHandler>> _loggerMock;
    private readonly UpdateFlightStatusCommandHandler _handler;

    public UpdateFlightStatusCommandHandlerTests()
    {
        _flightRepositoryMock = new Mock<IFlightRepository>();
        _cacheServiceMock = new Mock<ICacheService>();
        _loggerMock = new Mock<ILogger<UpdateFlightStatusCommandHandler>>();
        _handler = new UpdateFlightStatusCommandHandler(
            _flightRepositoryMock.Object,
            _cacheServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateFlightStatus_WhenFlightExists()
    {
        // Arrange
        var existingFlight = new Flight
        {
            Id = 1,
            Origin = "Almaty",
            Destination = "Astana",
            Departure = DateTimeOffset.UtcNow,
            Arrival = DateTimeOffset.UtcNow.AddHours(2),
            Status = FlightStatus.InTime
        };

        _flightRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(existingFlight);

        var command = new UpdateFlightStatusCommand(1, FlightStatus.Delayed);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeOfType<Ok<FlightDto>>();
        var okResult = (Ok<FlightDto>)result;
        okResult.Value!.Status.Should().Be(FlightStatus.Delayed);

        _flightRepositoryMock.Verify(x => x.UpdateAsync(It.Is<Flight>(f =>
            f.Id == 1 && f.Status == FlightStatus.Delayed)), Times.Once);

        _cacheServiceMock.Verify(x => x.RemoveByPrefixAsync("flights"), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnNoContent_WhenFlightNotFound()
    {
        // Arrange
        _flightRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Flight?)null);

        var command = new UpdateFlightStatusCommand(999, FlightStatus.Cancelled);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeOfType<NoContent>();
        _flightRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<Flight>()), Times.Never);
        _cacheServiceMock.Verify(x => x.RemoveByPrefixAsync(It.IsAny<string>()), Times.Never);
    }
}
