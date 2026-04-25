using System.Globalization;
using System.Text.RegularExpressions;
using SecurePaymentMiddleware.Contracts.Payments;

namespace SecurePaymentMiddleware.Services;

public static partial class PaymentRequestValidator
{
    private static readonly HashSet<string> SupportedCurrencies =
    [
        "NGN",
        "USD",
        "EUR",
        "GBP"
    ];

    public static string? Validate(PaymentRequest request)
    {
        if (request is null)
        {
            return "Request body is required.";
        }

        if (string.IsNullOrWhiteSpace(request.AccountNumber) || !DigitsOnlyRegex().IsMatch(request.AccountNumber))
        {
            return "Account number must contain digits only.";
        }

        if (request.AccountNumber.Length is < 10 or > 18)
        {
            return "Account number length must be between 10 and 18 digits.";
        }

        if (request.Amount <= 0)
        {
            return "Amount must be greater than zero.";
        }

        if (decimal.Round(request.Amount, 2) != request.Amount)
        {
            return "Amount cannot have more than two decimal places.";
        }

        var normalizedCurrency = request.Currency?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalizedCurrency) || normalizedCurrency.Length != 3)
        {
            return "Currency must be a 3-letter ISO code.";
        }

        if (!SupportedCurrencies.Contains(normalizedCurrency))
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"Currency '{normalizedCurrency}' is not supported.");
        }

        if (string.IsNullOrWhiteSpace(request.Reference))
        {
            return "Reference is required.";
        }

        if (request.Reference.Length > 50)
        {
            return "Reference length must not exceed 50 characters.";
        }

        return null;
    }

    [GeneratedRegex("^[0-9]+$")]
    private static partial Regex DigitsOnlyRegex();
}
