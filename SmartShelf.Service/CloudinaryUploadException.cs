namespace SmartShelf.Service;

public sealed class CloudinaryUploadException(int providerStatus, string reason)
    : Exception("The image provider rejected the upload.")
{
    public int ProviderStatus { get; } = providerStatus;
    public string Reason { get; } = reason;
}
