using System.Reflection;
using Confab.Shared.Abstractions.Modules;

namespace Confab.Bootstraper;

internal static class ModuleLoader
{
    public static IList<Assembly> LoadAssemblies()
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies().ToList();
        var locations = assemblies.Where(x => x.IsDynamic).Select(x => x.Location).ToArray();
        var files = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll")
            .Where(x => !locations.Contains(x, StringComparer.InvariantCultureIgnoreCase)).ToList();

        files.ForEach(x => assemblies.Add(AppDomain.CurrentDomain.Load(AssemblyName.GetAssemblyName(x))));
        return assemblies;
    }

    public static IList<IModules> LoadModules(IEnumerable<Assembly> assemblies)
    {
        return assemblies.SelectMany(x => x.GetTypes())
            .Where(x => typeof(IModules).IsAssignableFrom(x) && !x.IsInterface)
            .OrderBy(x => x.Name)
            .Select(Activator.CreateInstance)
            .Cast<IModules>()
            .ToList();
    }

}
