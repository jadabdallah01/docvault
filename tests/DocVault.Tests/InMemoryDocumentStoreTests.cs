using DocVault.Api;

namespace DocVault.Tests;

public class InMemoryDocumentStoreTests
{
    // xUnit makes a new instance of this class for every test, so each test starts with an empty store.
    private readonly InMemoryDocumentStore _store = new();

    [Fact]
    public void Create_StartsAtVersionOne()
    {
        var document = _store.Create("Site contract", "contract.pdf", 2048);

        Assert.Equal("Site contract", document.Title);
        Assert.Single(document.Versions);
        Assert.Equal(1, document.Versions[0].Number);
        Assert.Equal("contract.pdf", document.Versions[0].FileName);
        Assert.Equal(2048L, document.Versions[0].SizeBytes);
    }

    [Fact]
    public void Get_ReturnsTheSavedDocument()
    {
        var document = _store.Create("Site contract", "contract.pdf", 2048);

        Assert.Equal(document.Id, _store.Get(document.Id)?.Id);
    }

    [Fact]
    public void Get_UnknownId_ReturnsNull()
    {
        Assert.Null(_store.Get(Guid.NewGuid()));
    }

    [Fact]
    public void AddVersion_KeepsTheOldVersion()
    {
        var document = _store.Create("Site contract", "v1.pdf", 100);

        var version = _store.AddVersion(document.Id, "v2.pdf", 200);

        Assert.Equal(2, version?.Number);
        Assert.Equal(new[] { "v1.pdf", "v2.pdf" }, _store.Get(document.Id)!.Versions.Select(v => v.FileName).ToArray());
    }

    [Fact]
    public void AddVersion_UnknownId_ReturnsNull()
    {
        Assert.Null(_store.AddVersion(Guid.NewGuid(), "v2.pdf", 200));
    }

    [Theory]
    [InlineData("CONTRACT", new[] { "Site contract", "Supplier contract" })]
    [InlineData("budget", new[] { "Budget 2026" })]
    [InlineData("nothing", new string[0])]
    [InlineData("  ", new[] { "Budget 2026", "Site contract", "Supplier contract" })]
    [InlineData(null, new[] { "Budget 2026", "Site contract", "Supplier contract" })]
    public void Search_IgnoresCaseAndSortsByTitle(string? text, string[] expected)
    {
        _store.Create("Supplier contract", "a.pdf", 1);
        _store.Create("Budget 2026", "b.xlsx", 1);
        _store.Create("Site contract", "c.pdf", 1);

        Assert.Equal(expected, _store.Search(text).Select(d => d.Title).ToArray());
    }
}
