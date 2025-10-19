using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EntriesSample.Core.Models.Abstractions;

namespace EntriesSample.Core.Utilities;

public class SessionManager<TSession>(string appDirectory) where TSession : ISession
{
    private const string Salt = "2sOObqoZP8e0zVVI5gcKyMw6EOmY8hFw0Nsqyd6C3zGRAC7Pr4";
    private readonly string _sessionFilePath = Path.Combine(appDirectory, "session.tmp");

    public void SaveSession(TSession sessionData)
    {
        sessionData.CreatedAt = DateTimeOffset.UtcNow;
        sessionData.ValidUntil = sessionData.CreatedAt.AddHours(2);
        var json = JsonSerializer.Serialize(sessionData);
        var encrypted = Encrypt(json);
        File.WriteAllBytes(_sessionFilePath, encrypted);
    }

    public TSession? LoadSession()
    {
        if (!File.Exists(_sessionFilePath)) return default;

        try
        {
            var encrypted = File.ReadAllBytes(_sessionFilePath);
            var json = Decrypt(encrypted);
            var session = JsonSerializer.Deserialize<TSession>(json);
            if (session is null) return default;
            if (session.ValidUntil < DateTimeOffset.UtcNow)
            {
                ClearSession();
                session = default;
            }
            return session;
        }
        catch
        {
            return default;
        }
    }

    public bool IsSessionValid()
    {
        if (!File.Exists(_sessionFilePath)) return false;
        var session = LoadSession();
        if (session is null) return false;
        return session.ValidUntil > DateTimeOffset.UtcNow;
    }

    public void ClearSession()
    {
        if (File.Exists(_sessionFilePath))
            File.Delete(_sessionFilePath);
    }

    // Encrypt with AES using a key derived from username
    private static byte[] Encrypt(string plaintext)
    {
        var key = GetKey();
        using var aes = Aes.Create();
        aes.Key = key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plaintext);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        // Prepend IV for decryption
        var result = new byte[aes.IV.Length + cipherBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
        Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

        return result;
    }

    private static string Decrypt(byte[] cipher)
    {
        var key = GetKey();
        using var aes = Aes.Create();
        aes.Key = key;

        // Extract IV
        var iv = new byte[aes.BlockSize / 8];
        Buffer.BlockCopy(cipher, 0, iv, 0, iv.Length);
        aes.IV = iv;

        var cipherBytes = new byte[cipher.Length - iv.Length];
        Buffer.BlockCopy(cipher, iv.Length, cipherBytes, 0, cipherBytes.Length);

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
        return Encoding.UTF8.GetString(plainBytes);
    }

    // Derive key from username (so it's per-user)
    private static byte[] GetKey()
    {
        var username = Environment.UserName;
        var salt = Encoding.UTF8.GetBytes(Salt); // constant salt
        using var derive = new Rfc2898DeriveBytes(username, salt, 100_000, HashAlgorithmName.SHA256);
        return derive.GetBytes(32); // AES-256 key
    }
}