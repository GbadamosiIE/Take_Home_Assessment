using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using SecurePaymentMiddleware.Options;

namespace SecurePaymentMiddleware.Services;

public sealed class AesGcmEncryptionService(
    IOptions<EncryptionOptions> options,
    ILogger<AesGcmEncryptionService> logger) : IEncryptionService
{
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private readonly byte[] _key = DecodeKey(options.Value.Key);

    public Task<string> EncryptAsync(string plaintext, CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var nonce = new byte[NonceSize];
            var tag = new byte[TagSize];
            var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
            var ciphertext = new byte[plaintextBytes.Length];

            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(_key, TagSize);
            aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);

            var payload = new byte[1 + NonceSize + TagSize + ciphertext.Length];
            payload[0] = 1;
            Buffer.BlockCopy(nonce, 0, payload, 1, NonceSize);
            Buffer.BlockCopy(tag, 0, payload, 1 + NonceSize, TagSize);
            Buffer.BlockCopy(ciphertext, 0, payload, 1 + NonceSize + TagSize, ciphertext.Length);

            logger.LogDebug("Sensitive payment data encrypted.");
            return Convert.ToBase64String(payload);
        }, cancellationToken);
    }

    private static byte[] DecodeKey(string base64Key)
    {
        try
        {
            var key = Convert.FromBase64String(base64Key);
            if (key.Length is not (16 or 24 or 32))
            {
                throw new InvalidOperationException("Encryption key must be 128, 192, or 256 bits.");
            }

            return key;
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("Encryption key must be a valid Base64 value.", exception);
        }
    }
}
