using System.Reflection;
using AdventOfCodeCore;

namespace AdventOfCodeWebAPI.Solvers;

public class SolverOptions
{
    public const string SectionName = "Solvers";

    /// <summary>Folder holding the year assemblies, relative to the app's base directory unless absolute.</summary>
    public string Directory { get; set; } = "solvers";

    /// <summary>File name pattern of the year assemblies to load (searched in all subfolders).</summary>
    public string SearchPattern { get; set; } = "Year*.dll";
}

public static class SolverServiceCollectionExtensions
{
    /// <summary>
    /// Loads every assembly matching <see cref="SolverOptions.SearchPattern"/> under
    /// <see cref="SolverOptions.Directory"/> and registers each concrete <see cref="ISolver"/> it contains.
    /// </summary>
    public static IServiceCollection AddSolversFromDirectory(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(SolverOptions.SectionName).Get<SolverOptions>() ?? new SolverOptions();
        var directory = Path.GetFullPath(options.Directory, AppContext.BaseDirectory);

        if (System.IO.Directory.Exists(directory))
        {
            foreach (var assemblyPath in System.IO.Directory.EnumerateFiles(directory, options.SearchPattern, SearchOption.AllDirectories))
            {
                var assembly = new SolverLoadContext(assemblyPath).LoadFromAssemblyPath(assemblyPath);

                foreach (var type in GetSolverTypes(assembly))
                {
                    services.AddSingleton(typeof(ISolver), type);
                }
            }
        }

        services.AddSingleton<SolverRegistry>();
        services.AddSingleton(new SolverDirectory(directory));
        return services;
    }

    private static IEnumerable<Type> GetSolverTypes(Assembly assembly)
    {
        Type?[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            types = ex.Types;
        }

        return types.Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ISolver).IsAssignableFrom(t))!;
    }
}

/// <summary>The resolved folder solvers were loaded from (used for startup logging).</summary>
public record SolverDirectory(string Path);
