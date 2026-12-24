namespace DocVault.Api;

public class InMemoryDocumentStore : IDocumentStore
{
    private readonly Dictionary<Guid, Document> _documents = [];

    // A web server handles many requests at the same time, and Dictionary isn't safe for that.
    // Put the body of each method inside:  lock (_lock) { ... }
    private readonly Lock _lock = new();

    // TODO(2): make a Document with this title, add version 1 to its Versions,
    //          save it in _documents under its Id, and return it.
    //          Use DateTimeOffset.UtcNow for the upload time.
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

    // TODO(3): return the document, or null when the id doesn't exist.
    //          (TryGetValue or GetValueOrDefault; _documents[id] would throw)
    public Document? Get(Guid id)
    {
        lock (_lock)
        {
            return _documents.GetValueOrDefault(id);
        }
    }

    // TODO(4): add the next version to an existing document and return that version.
    //          Older versions must stay. Return null when the id doesn't exist.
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

    // TODO(5): return the documents whose title contains text, ignoring upper/lower case,
    //          sorted by title. Null or blank text means "return everything".
    //          Use LINQ: Where, OrderBy, ToList.
    public IReadOnlyList<Document> Search(string? text)
    {
        lock (_lock)
        {
            return _documents.Values.Where(d => string.IsNullOrWhiteSpace(text) || d.Title.Contains(text, StringComparison.OrdinalIgnoreCase)).OrderBy(d => d.Title).ToList();
        }
    }
}
