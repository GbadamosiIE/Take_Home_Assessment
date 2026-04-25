namespace SecurePaymentMiddleware.Contracts.Payments;

public sealed class PaymentSuccessResponse
{
    public Guid TransactionId { get; init; }

    public string Status { get; init; } = "SUCCESS";

    public string Message { get; init; } = "Payment processed";
}
