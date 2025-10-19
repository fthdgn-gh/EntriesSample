namespace EntriesSample.Core.Models.Abstractions;

public interface ISession
{
    DateTimeOffset CreatedAt { get; set; }
    DateTimeOffset ValidUntil { get; set; }
}