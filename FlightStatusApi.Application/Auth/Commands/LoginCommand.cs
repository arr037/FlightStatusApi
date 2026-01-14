using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Application.DTOs;
using FlightStatusApi.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FlightStatusApi.Application.Auth.Commands;

/// <summary>
/// Login command
/// </summary>
/// <param name="Username"></param>
/// <param name="Password"></param>
public record LoginCommand(string Username, string Password) : IRequest<IResult>;

public record LoginError(string Code, string Detail);

/// <summary>
/// Validator
/// </summary>
public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required")
            .MaximumLength(256).WithMessage("Username must not exceed 256 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MaximumLength(256).WithMessage("Password must not exceed 256 characters");
    }
}

/// <summary>
/// Handler
/// </summary>
public class LoginCommandHandler : IRequestHandler<LoginCommand, IResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<LoginCommand> _logger;

    private static IResult InvalidUser => Results.BadRequest<LoginError>(new LoginError("invalid_user", "Invalid username or password"));

    public LoginCommandHandler(
        IUserRepository userRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher,
        ILogger<LoginCommand> logger)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<IResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user == null)
        {
            _logger.LogWarning("Login attempt failed: User '{Username}' not found", request.Username);
            
            return InvalidUser;
        }

        if (!_passwordHasher.Verify(request.Password, user.Password))
        {
            _logger.LogWarning("Login attempt failed: Invalid password for user '{Username}'", request.Username);
            return InvalidUser;
        }

        var token = _jwtService.GenerateToken(user);

        _logger.LogInformation("User '{Username}' logged in successfully", request.Username);

        return Results.Ok(new LoginResponse
        {
            Token = token,
            Username = user.Username,
            Role = user.Role.Code
        });
    }
}
