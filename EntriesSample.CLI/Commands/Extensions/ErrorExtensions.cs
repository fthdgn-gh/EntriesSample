using System.Text.Json;
using LanguageExt.Common;
using Spectre.Console;
using Spectre.Console.Json;

namespace EntriesSample.CLI.Commands.Extensions;

public static class ErrorExtensions
{
    public static void WriteAsJson(this Error self) =>
        AnsiConsole.Write(new JsonText(JsonSerializer.Serialize(new { Error = self.Message })));
}