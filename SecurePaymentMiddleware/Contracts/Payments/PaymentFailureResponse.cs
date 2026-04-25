namespace SecurePaymentMiddleware.Contracts.Payments;

public sealed class PaymentFailureResponse
{
    public string Status { get; init; } = "FAILED";

    public string ErrorCode { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;
}
