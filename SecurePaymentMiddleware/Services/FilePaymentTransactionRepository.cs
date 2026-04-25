using System.Text.Json;
using Microsoft.Extensions.Options;
using SecurePaymentMiddleware.Domain;
using SecurePaymentMiddleware.Options;

namespace SecurePaymentMiddleware.Services;

public sealed class FilePaymentTransactionRepository : IPaymentTransactionRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    private readonly ILogger<FilePaymentTransactionRepository> _logger;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly string _absoluteFilePath;

    public FilePaymentTransactionRepository(
        IOptions<StorageOptions> options,
        IHostEnvironment hostEnvironment,
        ILogger<FilePaymentTransactionRepository> logger)
    {
        _logger = logger;
        _absoluteFilePath = Path.GetFullPath(
            Path.Combine(hostEnvironment.ContentRootPath, options.Value.TransactionsFilePath));

        Directory.CreateDirectory(Path.GetDirectoryName(_absoluteFilePath)!);
    }

    public async Task SaveAsync(PaymentTransaction transaction, CancellationToken cancellationToken)
    {
        var serializedTransaction = JsonSerializer.Serialize(transaction, SerializerOptions) + Environment.NewLine;

        await _writeLock.WaitAsync(cancellationToken);

        try
        {
            await File.AppendAllTextAsync(_absoluteFilePath, serializedTransaction, cancellationToken);
            _logger.LogInformation(
                "Transaction {TransactionId} persisted to {FilePath}.",
                transaction.TransactionId,
                _absoluteFilePath);
        }
        finally
        {
            _writeLock.Release();
        }
    }
}
