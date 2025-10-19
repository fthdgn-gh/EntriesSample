using System.Security.Cryptography;

namespace EntriesSample.Core.Utilities;

public static class PasswordHasher
{
    private const int SaltSize = 16; // 128-bit salt
    private const int KeySize = 32;  // 256-bit hash
    private const int Iterations = 100_000;

    // Hash a password with a randomly generated salt
    public static (string Hash, string Salt) HashPassword(string password)
    {
        // Generate salt
        byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSize);

        // Derive key
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
        byte[] hashBytes = pbkdf2.GetBytes(KeySize);

        // Convert to base64 for storage
        string hash = Convert.ToBase64String(hashBytes);
        string salt = Convert.ToBase64String(saltBytes);

        return (hash, salt);
    }

    // Verify password against stored hash and salt
    public static bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        byte[] saltBytes = Convert.FromBase64String(storedSalt);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256);
        byte[] hashBytes = pbkdf2.GetBytes(KeySize);

        string computedHash = Convert.ToBase64String(hashBytes);

        return computedHash == storedHash;
    }
}