namespace DocVault.Api;

public class SqlDocumentStore(DocVaultDbContext db) : IDocumentStore
{
    public Document Create(string title, string fileName, long sizeBytes)
    {
        var document = new Document { Title = title };
        document.Versions.Add(new DocumentVersion(1, fileName, sizeBytes, DateTimeOffset.UtcNow));
        db.Documents.Add(document);
        db.SaveChanges();
        return document;
    }

    public Document? Get(Guid id)
    {
        return db.Documents.FirstOrDefault(d => d.Id == id);
    }

    public DocumentVersion? AddVersion(Guid id, string fileName, long sizeBytes)
    {
        var document = Get(id);
        if (document == null)
            return null;

        var version = new DocumentVersion(document.Versions.Count + 1, fileName, sizeBytes, DateTimeOffset.UtcNow);
        document.Versions.Add(version);
        db.SaveChanges();
        return version;
    }

    public IReadOnlyList<Document> Search(string? text)
    {
        var query = db.Documents.AsQueryable();
        if (!string.IsNullOrWhiteSpace(text))
            query = query.Where(d => d.Title.Contains(text));

        return query.OrderBy(d => d.Title).ToList();
    }
}