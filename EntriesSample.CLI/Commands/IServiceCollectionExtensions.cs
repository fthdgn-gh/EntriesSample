using System.Reflection;
using EntriesSample.CLI.Commands.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace EntriesSample.CLI.Commands;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddCommands(this IServiceCollection services)
    {
        var commandBuilderType = typeof(ICommandBuilder);
        var types = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t =>
                t.IsClass &&
                t.IsAssignableTo(commandBuilderType)
            );
        foreach (var type in types)
        {
            var interfaceType = type.GetInterfaces().FirstOrDefault(t => t.IsAssignableTo(commandBuilderType));
            if(interfaceType is null) continue;
            services.AddScoped(interfaceType, type);
        }

        return services;
    }
}