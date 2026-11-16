using Microsoft.EntityFrameworkCore;

namespace PaikariFlow.Api;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SystemMetadata> SystemMetadata => Set<SystemMetadata>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<SystemMetadata>();
        entity.ToTable("system_metadata");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.SchemaLabel).HasMaxLength(64);
        entity.HasData(new SystemMetadata { Id = 1, SchemaLabel = "milestone-1" });
    }
}
public sealed class SystemMetadata
{
    public int Id { get; set; }
    public string SchemaLabel { get; set; } = "";
}
