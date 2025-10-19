using EntriesSample.Context.Extensions;
using EntriesSample.Core.Models;
using EntriesSample.Entities;
using Microsoft.EntityFrameworkCore;

namespace EntriesSample.Context;

public class EntriesDb(DbContextOptions<EntriesDb> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Entry> Entries { get; set; }
    public UserSession? CurrentUser { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().Configure();
        modelBuilder.Entity<Entry>().Configure();
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=entries.db");
        base.OnConfiguring(optionsBuilder);
    }

    protected virtual void OnSaveChanges()
    {
        foreach (var entry in ChangeTracker.Entries().Where(e => e.Entity is IEntity))
        {
            if(entry.Entity is not IEntity entity) continue;
            switch (entry.State)
            {
                case EntityState.Added:
                    entity.CreatedBy = CurrentUser?.Id ?? Guid.Empty;
                    entity.CreatedAt = DateTimeOffset.Now;
                    break;
                case EntityState.Modified:
                    entity.UpdatedBy = CurrentUser?.Id ?? Guid.Empty;
                    entity.UpdatedAt = DateTimeOffset.Now;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entity.DeletedBy = CurrentUser?.Id ?? Guid.Empty;
                    entity.DeletedAt = DateTimeOffset.Now;
                    break;
                case EntityState.Detached:
                case EntityState.Unchanged:
                default:
                    break;
            }
        }
    }
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = new CancellationToken())
    {
        OnSaveChanges();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        OnSaveChanges();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        OnSaveChanges();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override int SaveChanges()
    {
        OnSaveChanges();
        return base.SaveChanges();
    }
}