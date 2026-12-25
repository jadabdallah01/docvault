namespace DocVault.Api;

public static class DocumentRules
{
    public const long MaxSizeBytes = 10 * 1024 * 1024; // 10 MB
    public static readonly string[] AllowedExtensions = [".pdf", ".docx", ".xlsx"];
    public const int MaxTitleLength = 200;
    public static bool IsValidTitle(string? title)
    {
        return !string.IsNullOrWhiteSpace(title) && title.Length <= MaxTitleLength;
    }
    public static bool IsValidFile(string? fileName, long sizeBytes)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return false;
        string extension = Path.GetExtension(fileName);
        if (!AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
            return false;
        if (sizeBytes <= 0 || sizeBytes > MaxSizeBytes)
            return false;
        return true;
    }
}
