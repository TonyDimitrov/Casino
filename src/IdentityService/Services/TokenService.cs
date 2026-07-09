using System;
using System.Collections.Concurrent;
using System.Text;

namespace IdentityService.Services;

public interface ITokenService
{
    (string AccessToken, DateTime ExpiresAt) CreateAccessToken(string username);
    string IssueRefreshToken(string username);
    string? ValidateRefreshTokenAndGetUser(string refreshToken);
    void RevokeRefreshToken(string refreshToken);
}

public class TokenService : ITokenService
{
    private readonly ConcurrentDictionary<string, RefreshInfo> _refreshTokens = new();
    private readonly int _accessLifetimeMinutes = 15;
    private readonly int _refreshLifetimeDays = 7;

    public (string AccessToken, DateTime ExpiresAt) CreateAccessToken(string username)
    {
        var expires = DateTime.UtcNow.AddMinutes(_accessLifetimeMinutes);
        var payload = $"{username}|{expires:o}|{Guid.NewGuid():N}";
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes(payload));
        return (token, expires);
    }

    public string IssueRefreshToken(string username)
    {
        var token = Guid.NewGuid().ToString("N");
        var info = new RefreshInfo(username, DateTime.UtcNow.AddDays(_refreshLifetimeDays));
        _refreshTokens[token] = info;
        return token;
    }

    public string? ValidateRefreshTokenAndGetUser(string refreshToken)
    {
        if (!_refreshTokens.TryGetValue(refreshToken, out var info))
            return null;
        if (info.ExpiresAt < DateTime.UtcNow)
        {
            _refreshTokens.TryRemove(refreshToken, out _);
            return null;
        }
        return info.Username;
    }

    public void RevokeRefreshToken(string refreshToken)
    {
        _refreshTokens.TryRemove(refreshToken, out _);
    }

    private record RefreshInfo(string Username, DateTime ExpiresAt);
}