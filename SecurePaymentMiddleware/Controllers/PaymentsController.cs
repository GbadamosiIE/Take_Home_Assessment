using Microsoft.AspNetCore.Mvc;
using SecurePaymentMiddleware.Contracts.Payments;
using SecurePaymentMiddleware.Services;

namespace SecurePaymentMiddleware.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PaymentsController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(PaymentSuccessResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(PaymentFailureResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(PaymentFailureResponse), StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(typeof(PaymentFailureResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PostPaymentAsync(
        [FromBody] PaymentRequest request,
        [FromServices] IPaymentProcessor paymentProcessor,
        CancellationToken cancellationToken)
    {
        var result = await paymentProcessor.ProcessAsync(request, cancellationToken);

        return StatusCode(
            result.HttpStatusCode,
            result.IsSuccess ? result.SuccessResponse : result.FailureResponse);
    }
}
