using FlightStatusApi.Application.Auth.Commands;
using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace FlightStatusApi.Tests.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ILogger<LoginCommand>> _loggerMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _loggerMock = new Mock<ILogger<LoginCommand>>();
        _handler = new LoginCommandHandler(
            _userRepositoryMock.Object,
            _jwtServiceMock.Object,
            _passwordHasherMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var user = new User
        {
            Id = 1,
            Username = "testuser",
            Password = "hashedpassword",
            Role = new Role { Code = "User" }
        };

        _userRepositoryMock
            .Setup(x => x.GetByUsernameAsync("testuser"))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify("password123", "hashedpassword"))
            .Returns(true);

        _jwtServiceMock
            .Setup(x => x.GenerateToken(user))
            .Returns("jwt-token");

        var command = new LoginCommand("testuser", "password123");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().BeOfType<Ok<LoginResponse>>();
        var okResult = (Ok<LoginResponse>)result;

        // Assert
        okResult.Should().NotBeNull();
        okResult.Value!.Token.Should().Be("jwt-token");
        okResult.Value!.Username.Should().Be("testuser");
        okResult.Value!.Role.Should().Be("User");
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenUserNotFound()
    {
        // Arrange
        _userRepositoryMock
            .Setup(x => x.GetByUsernameAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        var command = new LoginCommand("nonexistent", "password");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert

        var res = (BadRequest<LoginError>)result!;

        res.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenPasswordIsInvalid()
    {
        // Arrange
        var user = new User
        {
            Id = 1,
            Username = "testuser",
            Password = "hashedpassword",
            Role = new Role { Code = "User" }
        };

        _userRepositoryMock
            .Setup(x => x.GetByUsernameAsync("testuser"))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.Verify("wrongpassword", "hashedpassword"))
            .Returns(false);

        var command = new LoginCommand("testuser", "wrongpassword");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var res = (BadRequest<LoginError>)result!;

        res.StatusCode.Should().Be(400);
    }
}
