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

public interface ILogin : ICommandBuilder;

public class Login(IUsersService service) : ILogin
{
    public ValueTask<Command> BuildAsync()
    {
        var cmd = new Command("login", "Login with the handle and password.");
        var aHandle = new Argument<string>("handle") { Description = "Handle of the user" };
        var aPassword = new Argument<string>("password") { Description = "Password of the user" };
        cmd.Add(aHandle);
        cmd.Add(aPassword);
        cmd.SetAction(aHandle, aPassword, async (handle, password) =>
        {
            var result = await service.LoginAsync(handle, password);
            result.Match(
                e => e.WriteAsJson(),
                u => u.WriteAsJson()
            );
        });
        return ValueTask.FromResult(cmd);
    }
}