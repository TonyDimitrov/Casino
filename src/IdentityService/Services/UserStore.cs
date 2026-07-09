using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace IdentityService.Services;

public interface IUserStore
{
    bool CreateUser(string username, string password);
    bool ValidateCredentials(string username, string password);
}

public class InMemoryUserStore : IUserStore
{
    private readonly ConcurrentDictionary<string, StoredUser> _users = new(StringComparer.OrdinalIgnoreCase);

    public bool CreateUser(string username, string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = ComputeHash(password, salt);
        var user = new StoredUser(Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        return _users.TryAdd(username, user);
    }

    public bool ValidateCredentials(string username, string password)
    {
        if (!_users.TryGetValue(username, out var user))
            return false;

        var salt = Convert.FromBase64String(user.Salt);
        var hash = ComputeHash(password, salt);
        return CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(user.PasswordHash));
    }

    private static byte[] ComputeHash(string password, byte[] salt)
    {
        using var sha = SHA256.Create();
        var pwdBytes = Encoding.UTF8.GetBytes(password);
        var combined = new byte[salt.Length + pwdBytes.Length];
        Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
        Buffer.BlockCopy(pwdBytes, 0, combined, salt.Length, pwdBytes.Length);
        return sha.ComputeHash(combined);
    }

    private record StoredUser(string Salt, string PasswordHash);
}