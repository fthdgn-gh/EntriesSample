using System.CommandLine;
using EntriesSample.CLI.Commands.Abstractions;

namespace EntriesSample.CLI.Commands.Entries;

public interface IEntries : ICommandBuilder;
public class Entries(
    IGetEntry cmdGet,
    IListEntries cmdList,
    ICreateEntry cmdCreate,
    IUpdateEntry cmdUpdate,
    IDeleteEntry cmdDelete
) : IEntries
{
    public async ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("entries", "Do operations on the entries");
        cmd.Add(await cmdGet.BuildAsync());
        cmd.Add(await cmdList.BuildAsync());
        cmd.Add(await cmdCreate.BuildAsync());
        cmd.Add(await cmdUpdate.BuildAsync());
        cmd.Add(await cmdDelete.BuildAsync());
        return cmd;
    }
}