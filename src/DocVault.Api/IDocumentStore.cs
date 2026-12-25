namespace DocVault.Api;

// Endpoints depend on this interface, so the storage can change without changing them.
public interface IDocumentStore
{
    Document Create(string title, string fileName, long sizeBytes);
    Document? Get(Guid id);
    DocumentVersion? AddVersion(Guid id, string fileName, long sizeBytes);
    IReadOnlyList<Document> Search(string? text);
}
