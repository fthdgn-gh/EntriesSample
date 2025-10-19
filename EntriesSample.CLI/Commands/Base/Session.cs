using System.CommandLine;
using System.Text.Json;
using System.Text.Json.Serialization;
using EntriesSample.CLI.Commands.Abstractions;
using EntriesSample.CLI.Commands.Extensions;
using EntriesSample.Services;
using EntriesSample.Services.Abstractions;
using Spectre.Console;
using Spectre.Console.Json;
using Spectre.Console.Json.Syntax;

namespace EntriesSample.CLI.Commands.Base;

public interface ISession : ICommandBuilder;

public class Session(IUsersService service) : ISession
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("session", "Get the current user session.");
        cmd.SetAction(async () =>
        {
            var result = await service.GetCurrentUserAsync();
            result.Match(
                e => e.WriteAsJson(),
                u => u.WriteAsJson()
            );
        });
        return ValueTask.FromResult(cmd);
    }
}