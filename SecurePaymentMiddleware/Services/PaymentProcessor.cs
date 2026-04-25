using Microsoft.Extensions.Options;
using SecurePaymentMiddleware.Contracts.Payments;
using SecurePaymentMiddleware.Domain;
using SecurePaymentMiddleware.Options;

namespace SecurePaymentMiddleware.Services;

public sealed class PaymentProcessor(
    IEncryptionService encryptionService,
    IPaymentTransactionRepository paymentTransactionRepository,
    IOptions<EncryptionOptions> encryptionOptions,
    ILogger<PaymentProcessor> logger) : IPaymentProcessor
{
    public async Task<PaymentProcessingResult> ProcessAsync(PaymentRequest request, CancellationToken cancellationToken)
    {
        var validationError = PaymentRequestValidator.Validate(request);
        if (validationError is not null)
        {
            return PaymentProcessingResult.Failure(
                StatusCodes.Status400BadRequest,
                ErrorCodes.ValidationFailed,
                validationError);
        }

        var transactionId = Guid.NewGuid();
        var normalizedCurrency = request.Currency.Trim().ToUpperInvariant();
        var maskedAccountNumber = AccountNumberMasker.Mask(request.AccountNumber);
        var createdUtc = DateTime.UtcNow;

        try
        {
            using var timeoutCts = new CancellationTokenSource(encryptionOptions.Value.TimeoutMilliseconds);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                timeoutCts.Token);

            var encryptedAccountNumber = await encryptionService.EncryptAsync(
                request.AccountNumber,
                linkedCts.Token);

            var successfulTransaction = new PaymentTransaction
            {
                TransactionId = transactionId,
                MaskedAccountNumber = maskedAccountNumber,
                EncryptedAccountNumber = encryptedAccountNumber,
                Amount = request.Amount,
                Currency = normalizedCurrency,
                Reference = request.Reference.Trim(),
                Status = "SUCCESS",
                Message = "Payment processed",
                CreatedUtc = createdUtc
            };

            await paymentTransactionRepository.SaveAsync(successfulTransaction, cancellationToken);

            logger.LogInformation(
                "Payment {TransactionId} processed successfully for reference {Reference}.",
                transactionId,
                successfulTransaction.Reference);

            return PaymentProcessingResult.Success(transactionId);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            const string message = "Temporary service failure";

            await SaveFailureAsync(
                transactionId,
                maskedAccountNumber,
                request,
                normalizedCurrency,
                createdUtc,
                ErrorCodes.EncryptionTimeout,
                message,
                cancellationToken);

            logger.LogWarning(
                "Payment {TransactionId} failed because encryption timed out.",
                transactionId);

            return PaymentProcessingResult.Failure(
                StatusCodes.Status503ServiceUnavailable,
                ErrorCodes.EncryptionTimeout,
                message);
        }
        catch (IOException exception)
        {
            logger.LogError(
                exception,
                "Payment {TransactionId} failed while persisting the transaction.",
                transactionId);

            return PaymentProcessingResult.Failure(
                StatusCodes.Status503ServiceUnavailable,
                ErrorCodes.StorageFailure,
                "Temporary storage failure");
        }
        catch (Exception exception)
        {
            const string message = "Temporary service failure";

            await SaveFailureAsync(
                transactionId,
                maskedAccountNumber,
                request,
                normalizedCurrency,
                createdUtc,
                ErrorCodes.EncryptionFailure,
                message,
                cancellationToken);

            logger.LogError(
                exception,
                "Payment {TransactionId} failed during encryption.",
                transactionId);

            return PaymentProcessingResult.Failure(
                StatusCodes.Status503ServiceUnavailable,
                ErrorCodes.EncryptionFailure,
                message);
        }
    }

    private async Task SaveFailureAsync(
        Guid transactionId,
        string maskedAccountNumber,
        PaymentRequest request,
        string normalizedCurrency,
        DateTime createdUtc,
        string errorCode,
        string message,
        CancellationToken cancellationToken)
    {
        try
        {
            await paymentTransactionRepository.SaveAsync(
                new PaymentTransaction
                {
                    TransactionId = transactionId,
                    MaskedAccountNumber = maskedAccountNumber,
                    Amount = request.Amount,
                    Currency = normalizedCurrency,
                    Reference = request.Reference.Trim(),
                    Status = "FAILED",
                    ErrorCode = errorCode,
                    Message = message,
                    CreatedUtc = createdUtc
                },
                cancellationToken);
        }
        catch (Exception saveException)
        {
            logger.LogError(
                saveException,
                "Failed to persist failure audit for transaction {TransactionId}.",
                transactionId);
        }
    }
}
