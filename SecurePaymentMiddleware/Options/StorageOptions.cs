using System.ComponentModel.DataAnnotations;

namespace SecurePaymentMiddleware.Options;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    [Required]
    public string TransactionsFilePath { get; init; } = "App_Data/transactions.jsonl";
}
