namespace SecurePaymentMiddleware.Services;

public interface IEncryptionService
{
    Task<string> EncryptAsync(string plaintext, CancellationToken cancellationToken);
}
