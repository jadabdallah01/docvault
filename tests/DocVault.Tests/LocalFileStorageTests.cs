using DocVault.Api;

namespace DocVault.Tests;

public class LocalFileStorageTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    private readonly LocalFileStorage _storage;

    public LocalFileStorageTests()
    {
        _storage = new LocalFileStorage(_folder);
    }

    [Fact]
    public async Task SaveAsync_ThenOpenRead_ReturnsTheSameContent()
    {
        byte[] original = [1, 2, 3];
        await _storage.SaveAsync("test-1", new MemoryStream(original));

        using var saved = _storage.OpenRead("test-1");
        Assert.NotNull(saved);

        using var copy = new MemoryStream();
        await saved.CopyToAsync(copy);
        Assert.Equal(original, copy.ToArray());
    }

    [Fact]
    public void OpenRead_UnknownKey_ReturnsNull()
    {
        Assert.Null(_storage.OpenRead("missing"));
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);
    }
}