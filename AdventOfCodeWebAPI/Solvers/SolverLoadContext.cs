using System.Reflection;
using System.Runtime.Loader;
using AdventOfCodeCore;

namespace AdventOfCodeWebAPI.Solvers;

/// <summary>
/// Loads one year's solver assembly (and its own dependencies) in isolation,
/// while sharing AdventOfCodeCore with the host so <see cref="ISolver"/> is the same type on both sides.
/// </summary>
internal sealed class SolverLoadContext : AssemblyLoadContext
{
    private static readonly string SharedAssemblyName = typeof(ISolver).Assembly.GetName().Name!;

    private readonly AssemblyDependencyResolver _resolver;

    public SolverLoadContext(string assemblyPath)
        : base(name: Path.GetFileNameWithoutExtension(assemblyPath))
    {
        _resolver = new AssemblyDependencyResolver(assemblyPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        // Returning null falls back to the host's copy.
        if (assemblyName.Name == SharedAssemblyName)
        {
            return null;
        }

        var path = _resolver.ResolveAssemblyToPath(assemblyName);
        return path is null ? null : LoadFromAssemblyPath(path);
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        return path is null ? IntPtr.Zero : LoadUnmanagedDllFromPath(path);
    }
}
