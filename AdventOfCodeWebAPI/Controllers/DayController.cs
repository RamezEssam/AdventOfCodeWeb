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
    // Body: the raw puzzle input as plain text. Returns both parts.
    [HttpPost("{day:int:range(1,25)}")]
    public ActionResult<DayResult> SolveBoth(int year, int day, [FromBody] string input) =>
        Run(input, () => new DayResult
        {
            Part1 = RunPart(year, day, 1, input),
            Part2 = RunPart(year, day, 2, input)
        });

    // POST api/year/2016/day/12/part/1
    // Body: the raw puzzle input as plain text. Returns only the requested part.
    [HttpPost("{day:int:range(1,25)}/part/{part:int:range(1,2)}")]
    public ActionResult<DayResult> Solve(int year, int day, int part, [FromBody] string input) =>
        Run(input, () => DayResult.ForPart(part, RunPart(year, day, part, input)));

    private ActionResult<DayResult> Run(string input, Func<DayResult> solve)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return BadRequest("Puzzle input is required in the request body.");
        }

        try
        {
            return Ok(solve());
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            // Solvers throw FormatException (or OverflowException from int.Parse) for malformed puzzle input.
            return BadRequest($"Invalid puzzle input: {ex.Message}");
        }
    }

    /// <summary>
    /// Runs one part. Returns "Not Implemented" when there's no solver for the day or the part isn't written yet.
    /// </summary>
    private string RunPart(int year, int day, int part, string input)
    {
        var solver = _solvers.Get(year, day);

        if (solver is null)
        {
            return SolverResult.NotImplemented;
        }

        try
        {
            return part == 1 ? solver.SolvePart1(input) : solver.SolvePart2(input);
        }
        catch (NotImplementedException)
        {
            return SolverResult.NotImplemented;
        }
    }
}
