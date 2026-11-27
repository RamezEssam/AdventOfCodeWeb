using AdventOfCodeCore;

namespace AdventOfCodeWebAPI.Solvers;

/// <summary>
/// Looks up the solver for a given year and day. Solvers are discovered from the year
/// assemblies in the solvers folder; see <see cref="SolverServiceCollectionExtensions.AddSolversFromDirectory"/>.
/// </summary>
public class SolverRegistry
{
    private readonly Dictionary<(int Year, int Day), ISolver> _solvers;

    public SolverRegistry(IEnumerable<ISolver> solvers, SolverDirectory directory, ILogger<SolverRegistry> logger)
    {
        _solvers = new Dictionary<(int Year, int Day), ISolver>();

        foreach (var solver in solvers)
        {
            if (!_solvers.TryAdd((solver.Year, solver.Day), solver))
            {
                throw new InvalidOperationException(
                    $"More than one solver is registered for {solver.Year} day {solver.Day}: " +
                    $"{_solvers[(solver.Year, solver.Day)].GetType().FullName} and {solver.GetType().FullName}.");
            }
        }

        if (_solvers.Count == 0)
        {
            logger.LogWarning("No solvers found in {Directory}.", directory.Path);
        }

        foreach (var ((year, day), solver) in _solvers.OrderBy(s => s.Key))
        {
            logger.LogInformation("Loaded solver {Year} day {Day}: {Type}", year, day, solver.GetType().FullName);
        }
    }

    public ISolver? Get(int year, int day) => _solvers.GetValueOrDefault((year, day));
}
