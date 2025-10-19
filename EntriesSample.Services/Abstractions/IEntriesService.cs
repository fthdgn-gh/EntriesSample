using EntriesSample.Entities;
using LanguageExt;
using LanguageExt.Common;

namespace EntriesSample.Services.Abstractions;

public interface IEntriesService
{
    Task<Either<IEnumerable<Entry>, Error>> ListAsync();
    Task<Either<Entry, Error>> GetAsync(string key);
    Task<Either<Entry, Error>> CreateAsync(string key, string value);
    Task<Either<Entry, Error>> UpdateAsync(string key, string value);
    Task<Either<Unit, Error>> DeleteAsync(string key);
    
}