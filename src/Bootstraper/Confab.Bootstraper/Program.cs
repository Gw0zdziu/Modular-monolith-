using System.Reflection;
using Confab.Modules.Conferences.Api;
using Confab.Shared.Abstractions.Modules;
using Confab.Shared.Infrastructure;

namespace Confab.Bootstraper;

public static class Program
{




    public static void Main(string[] args)
    {
        var assemblies = ModuleLoader.LoadAssemblies();
        var modules = ModuleLoader.LoadModules(assemblies);
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddInfrastructure();
        foreach (var module in modules)
        {
            module.Register(builder.Services);
        }
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        #region App
        var app = builder.Build();
        app.UseInfrastructure();
        foreach (var module in modules)
        {
            module.Use(app);
        }
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGet("/", context  => context.Response.WriteAsync("Confab API!"));
        });
        app.Run();
        assemblies.Clear();
        modules.Clear();

        #endregion

    }
}
