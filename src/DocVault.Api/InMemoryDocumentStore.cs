namespace DocVault.Api;

public class InMemoryDocumentStore : IDocumentStore
{
    private readonly Dictionary<Guid, Document> _documents = [];

    // A web server handles many requests at the same time, and Dictionary isn't safe for that.
    // Put the body of each method inside:  lock (_lock) { ... }
    private readonly Lock _lock = new();


    public Document Create(string title, string fileName, long sizeBytes)
    {
        lock (_lock)
        {
            var document = new Document { Title = title };
            document.Versions.Add(new DocumentVersion(1, fileName, sizeBytes, DateTimeOffset.UtcNow));
            _documents[document.Id] = document;
            return document;
        }
    }


    public Document? Get(Guid id)
    {
        lock (_lock)
        {
            return _documents.GetValueOrDefault(id);
        }
    }


    public DocumentVersion? AddVersion(Guid id, string fileName, long sizeBytes)
    {
        lock (_lock)
        {
            var document = _documents.GetValueOrDefault(id);
            if (document == null)
            {
                return null;
            }
            var version = new DocumentVersion(document.Versions.Count + 1, fileName, sizeBytes, DateTimeOffset.UtcNow);
            document.Versions.Add(version);
            return version;
        }
    }


    public IReadOnlyList<Document> Search(string? text)
    {
        lock (_lock)
        {
            return _documents.Values.Where(d => string.IsNullOrWhiteSpace(text) || d.Title.Contains(text, StringComparison.OrdinalIgnoreCase)).OrderBy(d => d.Title).ToList();
        }
    }
}
