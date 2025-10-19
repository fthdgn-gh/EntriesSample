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

public interface ILogout : ICommandBuilder;

public class Logout(IUsersService service) : ILogout
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("logout", "Logout from the system.");
        cmd.SetAction(async () =>
        {
            var result = await service.LogoutAsync();
            result.Match(
                e => e.WriteAsJson(),
                u => u.WriteAsJson("Logged out successfully!")
            );
        });
        return ValueTask.FromResult(cmd);
    }
}