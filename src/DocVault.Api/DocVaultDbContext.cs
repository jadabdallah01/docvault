using Microsoft.EntityFrameworkCore;

namespace DocVault.Api;

public class DocVaultDbContext(DbContextOptions<DocVaultDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(document =>
        {
            document.Property(d => d.Id).ValueGeneratedNever();
            document.Property(d => d.Title).HasMaxLength(200);

            document.OwnsMany(d => d.Versions, version =>
            {
                version.ToTable("DocumentVersions");
                version.WithOwner().HasForeignKey("DocumentId");
                version.HasKey("DocumentId", "Number");
                version.Property(v => v.Number).ValueGeneratedNever();
                version.Property(v => v.FileName).HasMaxLength(260);
            });
        });
    }
}