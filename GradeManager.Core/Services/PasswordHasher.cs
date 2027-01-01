using System.Security.Cryptography;

namespace GradeManager.Core.Services;

/// <summary>
/// Hashes passwords with PBKDF2-SHA256 and a random salt. The salt and iteration count
/// are kept with the hash, so the count can be raised later without breaking old hashes.
/// </summary>
public static class PasswordHasher
{
    private const int SaltBytes = 16;
    private const int HashBytes = 32;
    private const int Iterations = 600_000;

    public static string Hash(string secret)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltBytes);
        var hash = Derive(secret, salt, Iterations);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string secret, string stored)
    {
        var parts = stored.Split('.');
        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Derive(secret, salt, int.Parse(parts[0]));

        // Takes the same time whether or not the hashes match, so timing reveals nothing.
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static byte[] Derive(string secret, byte[] salt, int iterations) =>
        Rfc2898DeriveBytes.Pbkdf2(
            secret, salt, iterations, HashAlgorithmName.SHA256, HashBytes);
}
