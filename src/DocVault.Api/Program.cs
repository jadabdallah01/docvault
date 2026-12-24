using DocVault.Api;

var builder = WebApplication.CreateBuilder(args);

// Dependency injection: whenever an endpoint asks for an IDocumentStore, hand it this one.
// Singleton means one shared store for the whole app, so data survives between requests.
builder.Services.AddSingleton<IDocumentStore, InMemoryDocumentStore>();

var app = builder.Build();

// Worked example. Read this one closely, then write the other three yourself.
app.MapPost("/documents", (CreateDocumentRequest request, IDocumentStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
        return Results.BadRequest(new { error = "Title is required." });

    if (!DocumentRules.IsValidFile(request.FileName, request.SizeBytes))
        return Results.BadRequest(new { error = "File must be a PDF, DOCX or XLSX of at most 10 MB." });

    var document = store.Create(request.Title, request.FileName!, request.SizeBytes);
    return Results.Created($"/documents/{document.Id}", document); // 201 + where to find it
});

// TODO(6): GET /documents/{id:guid}            -> 200 with the document, or 404
app.MapGet("/documents/{id:guid}", (Guid id, IDocumentStore store) =>
{
    var document = store.Get(id);

    if (document == null)
        return Results.NotFound();   // 404

    return Results.Ok(document);         // 200 with the document
});
// TODO(7): GET /documents?search=contract      -> 200 with the matching documents
// TODO(8): POST /documents/{id:guid}/versions  -> 400 for a bad file, 404 for an unknown id,
//                                                 otherwise 201 with the new version

app.Run();
