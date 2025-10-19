using EntriesSample.CLI.Commands;
using EntriesSample.Context;
using EntriesSample.Core;
using EntriesSample.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder()
    .ConfigureServices((context, services) =>
    {
        services
            .AddDbContext<EntriesDb>(options => options.UseSqlite("entries.db"))
            .AddCore(AppContext.BaseDirectory)
            .AddServices()
            .AddCommands();
    })
    .Build();

var context = host.Services.GetService<EntriesDb>();
if (context is null) return;
await context.Database.EnsureCreatedAsync();

var rootBuilder = host.Services.GetService<IRoot>();
if (rootBuilder is null) return;
var root = await rootBuilder.BuildAsync();
await root.Parse(args).InvokeAsync();