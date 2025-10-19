using EntriesSample.Core.Models.Abstractions;

namespace EntriesSample.Core.Models;

public class UserSession : ISession
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ValidUntil { get; set; }
}