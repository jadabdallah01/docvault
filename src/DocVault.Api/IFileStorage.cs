namespace DocVault.Api;

public interface IFileStorage
{
    Task SaveAsync(string key, Stream content);
    Stream? OpenRead(string key);
}