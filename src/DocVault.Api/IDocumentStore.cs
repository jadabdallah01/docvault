namespace DocVault.Api;

// The endpoints only know this interface. Today the data lives in memory.
// In stage 2 you'll write a SQL version, and the endpoints won't need to change.
public interface IDocumentStore
{
    Document Create(string title, string fileName, long sizeBytes);
    Document? Get(Guid id);
    DocumentVersion? AddVersion(Guid id, string fileName, long sizeBytes);
    IReadOnlyList<Document> Search(string? text);
}
