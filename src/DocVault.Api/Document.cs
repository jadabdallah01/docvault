namespace DocVault.Api;

// One uploaded version of a document. A record is a good fit for data that never changes once created.
public record DocumentVersion(int Number, string FileName, long SizeBytes, DateTimeOffset UploadedAt);

// A document has a title and a history of versions.
public class Document
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; init; }
    public List<DocumentVersion> Versions { get; } = [];
}


