namespace SecurePaymentMiddleware.Domain;

public sealed class PaymentTransaction
{
    public Guid TransactionId { get; init; }

    public string MaskedAccountNumber { get; init; } = string.Empty;

    public string? EncryptedAccountNumber { get; init; }

    public decimal Amount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public string Reference { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string? ErrorCode { get; init; }

    public string Message { get; init; } = string.Empty;

    public DateTime CreatedUtc { get; init; }
}
