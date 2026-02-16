namespace CalendarSyncAPI.Utilities;

/// <summary>
/// Static helper for generating a 256-bit key for Encryption:Key (store in config/secrets).
/// Use: Convert.ToBase64String(EncryptionHelper.GenerateKey())
/// </summary>
public static class EncryptionHelper
{
    public static byte[] GenerateKey()
    {
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        var key = new byte[32];
        rng.GetBytes(key);
        return key;
    }
}
