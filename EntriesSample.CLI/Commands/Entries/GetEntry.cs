using System.CommandLine;
using EntriesSample.CLI.Commands.Abstractions;
using EntriesSample.CLI.Commands.Extensions;
using EntriesSample.Services.Abstractions;

namespace EntriesSample.CLI.Commands.Entries;

public interface IGetEntry : ICommandBuilder;

public class GetEntry(IEntriesService service) : IGetEntry
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("get", "Get an entry");
        var argKey = cmd.AddArgument<string>("key", "The key of the entry");
        cmd.SetAction(argKey, async (key) =>
        {
            var result = await service.GetAsync(key);
            result.Match(
                e => e.WriteAsJson(),
                el => el.WriteAsJson()
            );
        });
        return ValueTask.FromResult(cmd);
    }
}