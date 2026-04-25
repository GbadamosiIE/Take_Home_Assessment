using System.ComponentModel.DataAnnotations;

namespace SecurePaymentMiddleware.Options;

public sealed class EncryptionOptions
{
    public const string SectionName = "Encryption";

    [Required]
    public string Key { get; init; } = string.Empty;

    [Range(100, 30000)]
    public int TimeoutMilliseconds { get; init; } = 3000;
}
