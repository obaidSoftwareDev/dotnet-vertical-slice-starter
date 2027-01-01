using Microsoft.EntityFrameworkCore;
using SliceStarter.Api.Features.Tasks;

namespace SliceStarter.Api.Infrastructure;

public sealed class StarterDb(DbContextOptions<StarterDb> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        var task = builder.Entity<TaskItem>();
        task.ToTable("tasks");
        task.HasKey(x => x.Id);
        task.Property(x => x.Title).HasMaxLength(160).IsRequired();
        task.Property(x => x.Description).HasMaxLength(2000);
        task.Property(x => x.Version).IsConcurrencyToken();
        task.HasIndex(x => new { x.CreatedAt, x.Id });
    }
}
