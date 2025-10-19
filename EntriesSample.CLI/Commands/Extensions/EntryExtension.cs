using System.Text.Json;
using EntriesSample.Entities;
using Spectre.Console;
using Spectre.Console.Json;

namespace EntriesSample.CLI.Commands.Extensions;

public static class EntryExtension
{
    public static void WriteAsJson(this Entry self) => AnsiConsole.Write(new JsonText(JsonSerializer.Serialize(new { self.Key, self.Value })));
    public static void WriteAsJson(this IEnumerable<Entry> self) => AnsiConsole.Write(new JsonText(JsonSerializer.Serialize(self.Select(e => new { e.Key, e.Value }))));
}