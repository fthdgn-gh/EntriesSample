using System.CommandLine;

namespace EntriesSample.CLI.Commands.Abstractions;

public interface ICommandBuilder
{
    ValueTask<Command> BuildAsync();
}