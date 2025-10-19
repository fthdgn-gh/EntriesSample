using EntriesSample.Services.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace EntriesSample.Services;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        return services
            .AddScoped<IContextService, ContextService>()
            .AddScoped<IUsersService, UsersService>()
            .AddScoped<IEntriesService, EntriesService>();
    }
}