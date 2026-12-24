namespace DocVault.Api;

public static class DocumentRules
{
    public const long MaxSizeBytes = 10 * 1024 * 1024; // 10 MB
    public static readonly string[] AllowedExtensions = [".pdf", ".docx", ".xlsx"];

    // TODO(1): return true only when ALL of these are true:
    //   - fileName is not null, empty or only spaces   (string.IsNullOrWhiteSpace)
    //   - its extension is in AllowedExtensions, and ".PDF" counts the same as ".pdf"
    //     (Path.GetExtension, and Contains with StringComparer.OrdinalIgnoreCase)
    //   - sizeBytes is more than 0 and at most MaxSizeBytes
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
