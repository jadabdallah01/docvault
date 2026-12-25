using DocVault.Api;

namespace DocVault.Tests;

public class DocumentRulesTests
{
    [Theory]
    [InlineData("contract.pdf", 1, true)]
    [InlineData("CONTRACT.PDF", 2048, true)]
    [InlineData("budget.xlsx", 10485760, true)]   // exactly 10 MB is allowed
    [InlineData("budget.xlsx", 10485761, false)]  // one byte over
    [InlineData("empty.pdf", 0, false)]
    [InlineData("virus.exe", 2048, false)]
    [InlineData("contract.pdf.exe", 2048, false)]
    [InlineData("noextension", 2048, false)]
    [InlineData("   ", 2048, false)]
    [InlineData(null, 2048, false)]
    public void IsValidFile(string? fileName, long sizeBytes, bool expected)
    {
        Assert.Equal(expected, DocumentRules.IsValidFile(fileName, sizeBytes));
    }
    [Theory]
    [InlineData(1, true)]
    [InlineData(200, true)]
    [InlineData(201, false)]
    [InlineData(0, false)]
    public void IsValidTitle(int length, bool expected)
    {
        var title = new string('a', length);   // the letter "a" repeated

        Assert.Equal(expected, DocumentRules.IsValidTitle(title));
    }
}
