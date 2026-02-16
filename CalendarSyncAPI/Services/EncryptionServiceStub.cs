namespace CalendarSyncAPI.Services;

/// <summary>
/// Stub used when Encryption:Key is not configured (e.g. local dev). Throws if Encrypt/Decrypt is called.
/// </summary>
public class EncryptionServiceStub : IEncryptionService
{
    public string Encrypt(string plainText)
    {
        throw new InvalidOperationException("Encryption is not configured. Set Encryption:Key in configuration.");
    }

    public string Decrypt(string cipherText)
    {
        throw new InvalidOperationException("Encryption is not configured. Set Encryption:Key in configuration.");
    }
}
