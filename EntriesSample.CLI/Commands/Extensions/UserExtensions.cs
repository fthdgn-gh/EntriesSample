using System.Text.Json;
using EntriesSample.Entities;
using Spectre.Console;
using Spectre.Console.Json;

namespace EntriesSample.CLI.Commands.Extensions;

public static class UserExtensions
{
    public static void WriteAsJson(this User self) =>
        AnsiConsole.Write(new JsonText(JsonSerializer.Serialize(new { self.Handle })));
}