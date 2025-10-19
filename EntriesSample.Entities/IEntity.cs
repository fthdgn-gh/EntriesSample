namespace EntriesSample.Entities;

public interface IEntity
{
    Guid Id { get; set; }
    Guid CreatedBy { get; set; }
    DateTimeOffset CreatedAt { get; set; }
    Guid? UpdatedBy { get; set; }
    DateTimeOffset? UpdatedAt { get; set; }
    Guid? DeletedBy { get; set; }
    DateTimeOffset? DeletedAt { get; set; }
}