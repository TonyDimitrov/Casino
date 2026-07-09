using System;
using System.Threading.Tasks;

namespace IdentityService.Features.Auth;

// DTOs used by controller
public record RegisterRequestDto(string Username, string Password);
public record LoginRequestDto(string Username, string Password);
public record RefreshRequestDto(string RefreshToken);

// Commands
public record RegisterCommand(string Username, string Password);
public record LoginCommand(string Username, string Password);
public record RefreshCommand(string RefreshToken);

// Result
public record AuthResult(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt);

// CQRS abstractions
public interface ICommandHandler<TCommand, TResult>
{
    Task<TResult> Handle(TCommand command);
}

// Simple dispatcher resolving handlers from DI
public class CommandDispatcher
{
    private readonly IServiceProvider _provider;

    public CommandDispatcher(IServiceProvider provider)
    {
        _provider = provider;
    }

    public Task<TResult> Send<TCommand, TResult>(TCommand command)
    {
        var serviceType = typeof(ICommandHandler<TCommand, TResult>);
        var handler = (ICommandHandler<TCommand, TResult>)_provider.GetRequiredService(serviceType);
        return handler.Handle(command);
    }
}