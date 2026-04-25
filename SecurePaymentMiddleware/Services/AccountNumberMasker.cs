namespace SecurePaymentMiddleware.Services;

public static class AccountNumberMasker
{
    public static string Mask(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
        {
            return "**********";
        }

        if (accountNumber.Length <= 4)
        {
            return new string('*', accountNumber.Length);
        }

        return string.Concat(
            new string('*', accountNumber.Length - 4),
            accountNumber[^4..]);
    }
}
