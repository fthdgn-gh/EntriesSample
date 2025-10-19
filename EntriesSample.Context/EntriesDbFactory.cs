using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EntriesSample.Context;

public class EntriesDbFactory : IDesignTimeDbContextFactory<EntriesDb>
{
    public EntriesDb CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EntriesDb>();
        optionsBuilder.UseSqlite("Data Source=entries.db");

        return new EntriesDb(optionsBuilder.Options);
    }
}