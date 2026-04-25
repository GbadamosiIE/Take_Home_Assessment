using SecurePaymentMiddleware.Contracts.Payments;
using SecurePaymentMiddleware.Services;

namespace SecurePaymentMiddleware.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception while processing request.");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new PaymentFailureResponse
            {
                ErrorCode = ErrorCodes.InternalError,
                Message = "Unexpected service failure"
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
