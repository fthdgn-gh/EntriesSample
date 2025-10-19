using System.CommandLine;
using EntriesSample.CLI.Commands.Abstractions;
using EntriesSample.CLI.Commands.Extensions;
using EntriesSample.Services.Abstractions;

namespace EntriesSample.CLI.Commands.Entries;

public interface IUpdateEntry : ICommandBuilder;

public class UpdateEntry(IEntriesService service) : IUpdateEntry
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("update", "Update an entry"); 
        var argKey = cmd.AddArgument<string>("key", "The key of the entry");
        var argValue =  cmd.AddArgument<string>("value", "The value of the entry");
        cmd.SetAction(argKey, argValue, async (key, value) =>
        {
            var result = await service.UpdateAsync(key, value);
            result.Match(
                e => e.WriteAsJson(),
                el => el.WriteAsJson()
            );
        });
        return ValueTask.FromResult(cmd);
    }
}