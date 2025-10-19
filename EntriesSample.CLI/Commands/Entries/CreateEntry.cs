using System.CommandLine;
using EntriesSample.CLI.Commands.Abstractions;
using EntriesSample.CLI.Commands.Extensions;
using EntriesSample.Services.Abstractions;

namespace EntriesSample.CLI.Commands.Entries;

public interface ICreateEntry : ICommandBuilder;

public class CreateEntry(IEntriesService service) : ICreateEntry
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("create", "Create an entry");
        var argKey = cmd.AddArgument<string>("key", "The key of the entry");
        var argValue =  cmd.AddArgument<string>("value", "The value of the entry");
        cmd.SetAction(argKey, argValue, async (key, value) =>
        {
            var result = await service.CreateAsync(key, value);
            result.Match(
                e => e.WriteAsJson(),
                el => el.WriteAsJson()
            );
        });
        return ValueTask.FromResult(cmd);
    }
}