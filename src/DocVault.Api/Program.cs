using DocVault.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
var builder = WebApplication.CreateBuilder(args);

// Scoped means each request gets its own store and database connection.
builder.Services.AddScoped<IDocumentStore, SqlDocumentStore>();
builder.Services.AddDbContext<DocVaultDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DocVault")));
builder.Services.AddSingleton<IFileStorage>(
    new LocalFileStorage(Path.Combine(builder.Environment.ContentRootPath, "uploads")));
var app = builder.Build();

app.MapPost("/documents", async ([FromForm] string? title, IFormFile? file, IDocumentStore store, IFileStorage storage) =>
{
    if (!DocumentRules.IsValidTitle(title))
        return Results.BadRequest(new { error = "Title is required and can be at most 200 characters." });

    if (file == null || !DocumentRules.IsValidFile(file.FileName, file.Length))
        return Results.BadRequest(new { error = "File must be a PDF, DOCX or XLSX of at most 10 MB." });

    var document = store.Create(title!, file.FileName, file.Length);

    await using var content = file.OpenReadStream();
    await storage.SaveAsync($"{document.Id}-1", content);

    return Results.Created($"/documents/{document.Id}", document);
}).DisableAntiforgery();


app.MapGet("/documents/{id:guid}", (Guid id, IDocumentStore store) =>
{
    var document = store.Get(id);

    if (document == null)
        return Results.NotFound();   // 404

    return Results.Ok(document);         // 200 with the document
});


app.MapGet("/documents", (string? search, IDocumentStore store) =>
{
    return Results.Ok(store.Search(search));
});

app.MapPost("/documents/{id:guid}/versions", async (Guid id, IFormFile? file, IDocumentStore store, IFileStorage storage) =>
{
    if (file == null || !DocumentRules.IsValidFile(file.FileName, file.Length))
        return Results.BadRequest(new { error = "File must be a PDF, DOCX or XLSX of at most 10 MB." });

    var version = store.AddVersion(id, file.FileName, file.Length);
    if (version == null)
        return Results.NotFound();

    await using var content = file.OpenReadStream();
    await storage.SaveAsync($"{id}-{version.Number}", content);

    return Results.Created($"/documents/{id}", version);
}).DisableAntiforgery();
app.MapGet("/documents/{id:guid}/versions/{number:int}/file", (Guid id, int number, IDocumentStore store, IFileStorage storage) =>
{
    var version = store.Get(id)?.Versions.FirstOrDefault(v => v.Number == number);
    if (version == null)
        return Results.NotFound();

    var content = storage.OpenRead($"{id}-{version.Number}");
    if (content == null)
        return Results.NotFound();

    return Results.File(content, "application/octet-stream", version.FileName);
});
app.Run();
