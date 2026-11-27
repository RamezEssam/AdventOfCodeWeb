using AdventOfCodeCore;
using AdventOfCodeWebAPI.Models;
using AdventOfCodeWebAPI.Solvers;
using Microsoft.AspNetCore.Mvc;

namespace AdventOfCodeWebAPI.Controllers;

[ApiController]
[Route("api/year/{year:int:min(2015)}/[controller]")]
public class DayController : ControllerBase
{
    private readonly SolverRegistry _solvers;

    public DayController(SolverRegistry solvers)
    {
        _solvers = solvers;
    }

    // POST api/year/2016/day/1/part/1
    // Body: the raw puzzle input as plain text.
    [HttpPost("{day:int:range(1,25)}/part/{part:int:range(1,2)}")]
    [Consumes("text/plain")]
    [ProducesResponseType(typeof(DayResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<DayResult> Solve(int year, int day, int part, [FromBody] string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return BadRequest("Puzzle input is required in the request body.");
        }

        var solver = _solvers.Get(year, day);

        if (solver is null)
        {
            return Ok(DayResult.ForPart(part, SolverResult.NotImplemented));
        }

        try
        {
            var answer = part == 1 ? solver.SolvePart1(input) : solver.SolvePart2(input);
            return Ok(DayResult.ForPart(part, answer));
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            // Solvers throw FormatException (or OverflowException from int.Parse) for malformed puzzle input.
            return BadRequest($"Invalid puzzle input: {ex.Message}");
        }
    }
}
