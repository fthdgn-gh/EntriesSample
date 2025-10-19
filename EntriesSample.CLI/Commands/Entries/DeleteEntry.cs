using System.CommandLine;
using EntriesSample.CLI.Commands.Abstractions;
using EntriesSample.CLI.Commands.Extensions;
using EntriesSample.Services.Abstractions;

namespace EntriesSample.CLI.Commands.Entries;

public interface IDeleteEntry : ICommandBuilder;

public class DeleteEntry(IEntriesService service) : IDeleteEntry
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("delete", "Delete an entry");
        var argKey = cmd.AddArgument<string>("key", "The key of the entry");
        cmd.SetAction(argKey, async (key) =>
        {
            var result = await service.DeleteAsync(key);
            result.Match(
                e => e.WriteAsJson(),
                u => u.WriteAsJson("Deleted entry successfully")
            );
        });
        return ValueTask.FromResult(cmd);
    }
}