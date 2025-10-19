namespace EntriesSample.Entities;

public class Entity : IEntity
{
    public virtual Guid Id { get; set; } = Guid.NewGuid();
    public virtual Guid CreatedBy { get; set; } 
    public virtual DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public virtual Guid? UpdatedBy { get; set; }
    public virtual DateTimeOffset? UpdatedAt { get; set; }
    public virtual Guid? DeletedBy { get; set; }
    public virtual DateTimeOffset? DeletedAt { get; set; }
}