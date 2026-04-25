using SecurePaymentMiddleware.Contracts.Payments;

namespace SecurePaymentMiddleware.Services;

public interface IPaymentProcessor
{
    Task<PaymentProcessingResult> ProcessAsync(PaymentRequest request, CancellationToken cancellationToken);
}
