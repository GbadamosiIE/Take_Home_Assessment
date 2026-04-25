using SecurePaymentMiddleware.Domain;

namespace SecurePaymentMiddleware.Services;

public interface IPaymentTransactionRepository
{
    Task SaveAsync(PaymentTransaction transaction, CancellationToken cancellationToken);
}
