using System.CommandLine;
using EntriesSample.CLI.Commands.Abstractions;
using EntriesSample.CLI.Commands.Extensions;
using EntriesSample.Services.Abstractions;

namespace EntriesSample.CLI.Commands.Entries;

public interface IListEntries : ICommandBuilder;

public class ListEntries(IEntriesService service) : IListEntries
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("list", "List the entries");
        cmd.SetAction(async () =>
        {
            var result = await service.ListAsync();
            result.Match(
                e => e.WriteAsJson(),
                el => el.WriteAsJson()
            );
        });
        return ValueTask.FromResult(cmd);
    }
}