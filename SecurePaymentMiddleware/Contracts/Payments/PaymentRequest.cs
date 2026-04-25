using System.ComponentModel.DataAnnotations;

namespace SecurePaymentMiddleware.Contracts.Payments;

public sealed class PaymentRequest
{
    [Required]
    public string AccountNumber { get; init; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; init; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Reference { get; init; } = string.Empty;
}
