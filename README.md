# DocVault

A small document management API built with C# and ASP.NET Core (.NET 10). It stores documents, keeps every version and lets you search by title.

## Run it
You need the .NET 10 SDK, SQL Server LocalDB and the EF Core tool (`dotnet tool install --global dotnet-ef --version 10.*`).
```bash
dotnet ef database update --project src/DocVault.Api
dotnet test
dotnet run --project src/DocVault.Api
```

Then send the requests in `src/DocVault.Api/requests.http`.

## Endpoints

| Method | Path | What it does |
|---|---|---|
| POST | `/documents` | Create a document with its first version |
| GET | `/documents/{id}` | Get one document and its version history |
| GET | `/documents?search=text` | Search by title |
| POST | `/documents/{id}/versions` | Add a new version |

## Roadmap

- [x] Stage 1: API with in-memory storage and unit tests
- [x] Stage 2: SQL database with EF Core
- [ ] Stage 3: real file upload, then Azure (Blob Storage, Azure SQL, App Service)
- [ ] Stage 4: ask questions about a document (RAG)
