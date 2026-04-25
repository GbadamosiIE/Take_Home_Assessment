using SecurePaymentMiddleware.Contracts.Payments;

namespace SecurePaymentMiddleware.Services;

public sealed class PaymentProcessingResult
{
    private PaymentProcessingResult(
        bool isSuccess,
        int httpStatusCode,
        PaymentSuccessResponse? successResponse,
        PaymentFailureResponse? failureResponse)
    {
        IsSuccess = isSuccess;
        HttpStatusCode = httpStatusCode;
        SuccessResponse = successResponse;
        FailureResponse = failureResponse;
    }

    public bool IsSuccess { get; }

    public int HttpStatusCode { get; }

    public PaymentSuccessResponse? SuccessResponse { get; }

    public PaymentFailureResponse? FailureResponse { get; }

    public static PaymentProcessingResult Success(Guid transactionId) =>
        new(
            true,
            StatusCodes.Status200OK,
            new PaymentSuccessResponse
            {
                TransactionId = transactionId
            },
            null);

    public static PaymentProcessingResult Failure(int statusCode, string errorCode, string message) =>
        new(
            false,
            statusCode,
            null,
            new PaymentFailureResponse
            {
                ErrorCode = errorCode,
                Message = message
            });
}
