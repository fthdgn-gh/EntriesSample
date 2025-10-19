using EntriesSample.Core.Models;
using EntriesSample.Core.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace EntriesSample.Core;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services, string appDirectory)
    {
        return services.AddSingleton(new SessionManager<UserSession>(appDirectory));
    } 
}