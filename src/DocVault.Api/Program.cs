using DocVault.Api;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Dependency injection: whenever an endpoint asks for an IDocumentStore, hand it this one.
// Singleton means one shared store for the whole app, so data survives between requests.
builder.Services.AddScoped<IDocumentStore, SqlDocumentStore>();
builder.Services.AddDbContext<DocVaultDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DocVault")));
var app = builder.Build();

app.MapPost("/documents", (CreateDocumentRequest request, IDocumentStore store) =>
{
    if (!DocumentRules.IsValidTitle(request.Title))
        return Results.BadRequest(new { error = "Title is required and can be at most 200 characters." });

    if (!DocumentRules.IsValidFile(request.FileName, request.SizeBytes))
        return Results.BadRequest(new { error = "File must be a PDF, DOCX or XLSX of at most 10 MB." });

    var document = store.Create(request.Title!, request.FileName!, request.SizeBytes);
    return Results.Created($"/documents/{document.Id}", document); // 201 + where to find it
});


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

app.MapPost("/documents/{id:guid}/versions", (Guid id, AddVersionRequest request, IDocumentStore store) =>
{
    if (!DocumentRules.IsValidFile(request.FileName, request.SizeBytes))
    {
        return Results.BadRequest(new { error = "File must be a PDF, DOCX or XLSX of at most 10 MB." });
    }
    var version = store.AddVersion(id, request.FileName!, request.SizeBytes);
    if (version == null)
    {
        return Results.NotFound();
    }
    return Results.Created($"/documents/{id}", version);
});
app.Run();
