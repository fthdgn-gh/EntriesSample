using System.CommandLine;
using EntriesSample.CLI.Commands.Abstractions;
using EntriesSample.CLI.Commands.Base;
using EntriesSample.CLI.Commands.Entries;

namespace EntriesSample.CLI.Commands;

public interface IRoot : ICommandBuilder;

public class Root(
    IEntries cmdEntries,
    ISession cmdSession,
    ILogin cmdLogin,
    ILogout cmdLogout,
    IRegister cmdRegister
) : IRoot
{
    public async ValueTask<Command> BuildAsync()
    {
        var cmd = new RootCommand("EntriesSample CLI");
        cmd.Add(await cmdEntries.BuildAsync());
        cmd.Add(await cmdSession.BuildAsync());
        cmd.Add(await cmdLogin.BuildAsync());
        cmd.Add(await cmdLogout.BuildAsync());
        cmd.Add(await cmdRegister.BuildAsync());
        return cmd;
    }
}