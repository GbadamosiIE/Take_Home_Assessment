namespace SecurePaymentMiddleware.Services;

public static class ErrorCodes
{
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string EncryptionTimeout = "ENCRYPTION_TIMEOUT";
    public const string EncryptionFailure = "ENCRYPTION_FAILURE";
    public const string StorageFailure = "STORAGE_FAILURE";
    public const string InternalError = "INTERNAL_ERROR";
}
