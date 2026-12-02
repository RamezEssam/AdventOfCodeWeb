using System.Diagnostics;
using AdventOfCodeCore;
using AdventOfCodeWebAPI.Models;
using AdventOfCodeWebAPI.Solvers;
using Microsoft.AspNetCore.Mvc;

namespace AdventOfCodeWebAPI.Controllers;

[ApiController]
[Route("api/year/{year:int:min(2015)}/[controller]")]
[Consumes("text/plain")]
[ProducesResponseType(typeof(DayResult), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public class DayController : ControllerBase
{
    private readonly SolverRegistry _solvers;

    public DayController(SolverRegistry solvers)
    {
        _solvers = solvers;
    }

    // POST api/year/2016/day/12
    // Body: the raw puzzle input as plain text. Returns both parts, solved in parallel.
    [HttpPost("{day:int:range(1,25)}")]
    public Task<ActionResult<DayResult>> SolveBoth(int year, int day, [FromBody] string input, CancellationToken cancellationToken) =>
        RunAsync(input, async () =>
        {
            var part1 = RunPartAsync(year, day, 1, input, cancellationToken);
            var part2 = RunPartAsync(year, day, 2, input, cancellationToken);

            await Task.WhenAll(part1, part2);

            return DayResult.ForBoth(part1.Result, part2.Result);
        });

    // POST api/year/2016/day/12/part/1
    // Body: the raw puzzle input as plain text. Returns only the requested part.
    [HttpPost("{day:int:range(1,25)}/part/{part:int:range(1,2)}")]
    public Task<ActionResult<DayResult>> Solve(int year, int day, int part, [FromBody] string input, CancellationToken cancellationToken) =>
        RunAsync(input, async () => DayResult.ForPart(part, await RunPartAsync(year, day, part, input, cancellationToken)));

    private async Task<ActionResult<DayResult>> RunAsync(string input, Func<Task<DayResult>> solve)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return BadRequest("Puzzle input is required in the request body.");
        }

        try
        {
            return Ok(await solve());
        }
        catch (OperationCanceledException)
        {
            // The client went away before a part started; let ASP.NET Core abort the request.
            throw;
        }
        catch (Exception ex)
        {
            // Any failure inside a solver is treated as a problem with the puzzle input.
            return BadRequest($"Invalid puzzle input: {ex.Message}");
        }
    }

    /// <summary>
    /// Runs one part on the thread pool, since solvers are synchronous and CPU-bound.
    /// Returns "Not Implemented" (with no elapsed time) when there's no solver for the day or the part isn't written yet.
    /// </summary>
    private Task<PartResult> RunPartAsync(int year, int day, int part, string input, CancellationToken cancellationToken)
    {
        var solver = _solvers.Get(year, day);

        if (solver is null)
        {
            return Task.FromResult(PartResult.NotImplemented);
        }

        return Task.Run(() =>
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var answer = part == 1 ? solver.SolvePart1(input) : solver.SolvePart2(input);

                return PartResult.Solved(answer, stopwatch.Elapsed);
            }
            catch (NotImplementedException)
            {
                return PartResult.NotImplemented;
            }
        }, cancellationToken);
    }
}
