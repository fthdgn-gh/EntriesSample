using System.Text.Json;
using LanguageExt;
using Spectre.Console;
using Spectre.Console.Json;

namespace EntriesSample.CLI.Commands.Extensions;

public static class UnitExtensions
{
    public static void WriteAsJson(this Unit self, string message) =>
        AnsiConsole.Write(new JsonText(JsonSerializer.Serialize(new { Message = message })));
}