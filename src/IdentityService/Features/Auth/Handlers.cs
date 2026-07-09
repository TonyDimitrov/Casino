using System;
using System.Threading.Tasks;
using IdentityService.Services;

namespace IdentityService.Features.Auth;

public class RegisterCommandHandler : ICommandHandler<RegisterCommand, bool>
{
    private readonly IUserStore _users;

    public RegisterCommandHandler(IUserStore users) => _users = users;

    public Task<bool> Handle(RegisterCommand command)
    {
        var created = _users.CreateUser(command.Username, command.Password);
        return Task.FromResult(created);
    }
}

public class LoginCommandHandler : ICommandHandler<LoginCommand, AuthResult?>
{
    private readonly IUserStore _users;
    private readonly ITokenService _tokens;

    public LoginCommandHandler(IUserStore users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public Task<AuthResult?> Handle(LoginCommand command)
    {
        if (!_users.ValidateCredentials(command.Username, command.Password))
            return Task.FromResult<AuthResult?>(null);

        var (access, expires) = _tokens.CreateAccessToken(command.Username);
        var refresh = _tokens.IssueRefreshToken(command.Username);
        var result = new AuthResult(access, refresh, expires);
        return Task.FromResult<AuthResult?>(result);
    }
}

public class RefreshCommandHandler : ICommandHandler<RefreshCommand, AuthResult?>
{
    private readonly ITokenService _tokens;

    public RefreshCommandHandler(ITokenService tokens) => _tokens = tokens;

    public Task<AuthResult?> Handle(RefreshCommand command)
    {
        var username = _tokens.ValidateRefreshTokenAndGetUser(command.RefreshToken);
        if (username is null)
            return Task.FromResult<AuthResult?>(null);

        // rotate refresh token
        _tokens.RevokeRefreshToken(command.RefreshToken);
        var newRefresh = _tokens.IssueRefreshToken(username);
        var (access, expires) = _tokens.CreateAccessToken(username);
        var result = new AuthResult(access, newRefresh, expires);
        return Task.FromResult<AuthResult?>(result);
    }
}