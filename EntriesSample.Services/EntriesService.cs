using EntriesSample.Context;
using EntriesSample.Entities;
using EntriesSample.Services.Abstractions;
using LanguageExt;
using LanguageExt.Common;
using LanguageExt.SomeHelp;
using Microsoft.EntityFrameworkCore;

namespace EntriesSample.Services;

public class EntriesService : IEntriesService
{
    private readonly EntriesDb _context;

    public EntriesService(IContextService contextService)
    {
        _context = contextService.Context;
    }
    
    public async Task<Either<IEnumerable<Entry>, Error>> ListAsync()
    {
        if (_context.CurrentUser is null)
            return Error.New("You must be logged in to do this operation");
        return await _context.Entries.Where(x => x.CreatedBy == _context.CurrentUser.Id).ToListAsync();
    }

    public async Task<Either<Entry, Error>> GetAsync(string key)
    {
        if (_context.CurrentUser is null)
            return Error.New("You must be logged in to do this operation");
        var entry = await _context.Entries.FirstOrDefaultAsync(x => x.CreatedBy == _context.CurrentUser.Id && x.Key == key);
        if (entry is null)
            return Error.New("Entry not found");
        return entry;
    }

    public async Task<Either<Entry, Error>> CreateAsync(string key, string value)
    {
        if (_context.CurrentUser is null)
            return Error.New("You must be logged in to do this operation");
        var entityEntry = await _context.Entries.AddAsync(new (){ Key = key, Value = value });
        await _context.SaveChangesAsync();
        return entityEntry.Entity;
    }

    public async Task<Either<Entry, Error>> UpdateAsync(string key, string value)
    {
        if (_context.CurrentUser is null)
            return Error.New("You must be logged in to do this operation");
        
        var entry = await _context.Entries.FirstOrDefaultAsync(x => x.CreatedBy == _context.CurrentUser.Id && x.Key == key);
        if (entry is null)
            return Error.New("Entry not found");
        entry.Value = value;
        await _context.SaveChangesAsync();
        return entry;
    }

    public async Task<Either<Unit, Error>> DeleteAsync(string key)
    {
        if (_context.CurrentUser is null)
            return Error.New("You must be logged in to do this operation");
        var entry = await _context.Entries.FirstOrDefaultAsync(x => x.CreatedBy == _context.CurrentUser.Id && x.Key == key);
        if (entry is null)
            return Error.New("Entry not found");
        _context.Entries.Remove(entry);
        await _context.SaveChangesAsync();
        return Unit.Default;
    }
}