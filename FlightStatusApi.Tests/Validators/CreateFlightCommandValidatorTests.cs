using FlightStatusApi.Application.Flights.Commands;
using FlightStatusApi.Domain.Enums;
using FluentAssertions;

namespace FlightStatusApi.Tests.Validators;

public class CreateFlightCommandValidatorTests
{
    private readonly CreateFlightCommandValidator _validator;

    public CreateFlightCommandValidatorTests()
    {
        _validator = new CreateFlightCommandValidator();
    }

    [Fact]
    public void Validate_ShouldPass_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreateFlightCommand(
            "Almaty",
            "Astana",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddHours(2),
            FlightStatus.InTime);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldFail_WhenOriginIsEmpty()
    {
        // Arrange
        var command = new CreateFlightCommand(
            "",
            "Astana",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddHours(2),
            FlightStatus.InTime);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Origin");
    }

    [Fact]
    public void Validate_ShouldFail_WhenDestinationIsEmpty()
    {
        // Arrange
        var command = new CreateFlightCommand(
            "Almaty",
            "",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddHours(2),
            FlightStatus.InTime);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Destination");
    }

    [Fact]
    public void Validate_ShouldFail_WhenArrivalIsBeforeDeparture()
    {
        // Arrange
        var departure = DateTimeOffset.UtcNow.AddHours(5);
        var arrival = DateTimeOffset.UtcNow.AddHours(2);

        var command = new CreateFlightCommand(
            "Almaty",
            "Astana",
            departure,
            arrival,
            FlightStatus.InTime);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Arrival");
    }

    [Fact]
    public void Validate_ShouldFail_WhenOriginExceedsMaxLength()
    {
        // Arrange
        var longOrigin = new string('A', 257);

        var command = new CreateFlightCommand(
            longOrigin,
            "Astana",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddHours(2),
            FlightStatus.InTime);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Origin");
    }
}
