using EntriesSample.Context;

namespace EntriesSample.Services;

public interface IContextService
{
    EntriesDb Context { get; }
}