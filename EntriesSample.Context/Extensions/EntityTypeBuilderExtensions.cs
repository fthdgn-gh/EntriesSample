using EntriesSample.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntriesSample.Context.Extensions;

public static class EntityTypeBuilderExtensions
{
    public static EntityTypeBuilder<TEntity> Configure<TEntity>(this EntityTypeBuilder<TEntity> self) where TEntity : class, IEntity
    {
        self.HasQueryFilter(x => x.DeletedBy == null && x.DeletedAt == null);
        self.Property(x => x.Id)
            .HasConversion(
                v => v.ToByteArray(),
                v => new Guid(v)
            )
            .HasDefaultValueSql("(lower(hex(randomblob(16))))");
        
        self.Property(x => x.CreatedBy)
            .HasConversion(
                v => v.ToByteArray(),
                v => new Guid(v)
            );
        
        self.Property(x => x.UpdatedBy)
            .HasConversion(
                v => v.HasValue ? v.Value.ToByteArray() : new byte[] { },
                v => new Guid(v)
            );
        
        self.Property(x => x.DeletedBy)
            .HasConversion(
                v => v.HasValue ? v.Value.ToByteArray() : new byte[] { },
                v => new Guid(v)
            );
        
        self.Property(x => x.CreatedAt)
            .HasConversion(
                v => v.ToUnixTimeSeconds(),
                v => DateTimeOffset.FromUnixTimeSeconds(v)
            )
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        
        self.Property(x => x.UpdatedAt)
            .HasConversion(
                v => v.HasValue ? v.Value.ToUnixTimeSeconds() : 0,
                v => DateTimeOffset.FromUnixTimeSeconds(v)
            );
        
        self.Property(x => x.DeletedAt)
            .HasConversion(
                v => v.HasValue ? v.Value.ToUnixTimeSeconds() : 0,
                v => DateTimeOffset.FromUnixTimeSeconds(v)
            );
        return self;
    }
}