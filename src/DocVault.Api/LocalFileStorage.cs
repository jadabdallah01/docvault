namespace DocVault.Api;

public class LocalFileStorage(string folder) : IFileStorage
{
    public async Task SaveAsync(string key, Stream content)
    {
        Directory.CreateDirectory(folder);
        await using var file = File.Create(Path.Combine(folder, key));
        await content.CopyToAsync(file);
    }

    public Stream? OpenRead(string key)
    {
        var path = Path.Combine(folder, key);
        if (!File.Exists(path))
            return null;

        return File.OpenRead(path);
    }
}