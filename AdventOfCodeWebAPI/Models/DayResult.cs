using AdventOfCodeCore;
using AdventOfCodeWebAPI.Formatters;
using System.Text.Json.Serialization;

namespace AdventOfCodeWebAPI.Models;

/// <summary>
/// The answer for one part and how long the solver took, e.g. <c>{"Answer":"7","ElapsedTime":"45 milliseconds"}</c>.
/// <see cref="ElapsedTime"/> is left out when the part isn't implemented.
/// </summary>
public class PartResult
{
    [JsonPropertyName("Answer")]
    public string Answer { get; init; } = string.Empty;

    [JsonPropertyName("ElapsedTime")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ElapsedTime { get; init; }

    public static PartResult Solved(string answer, TimeSpan elapsed) =>
        new() { Answer = answer, ElapsedTime = ElapsedTimeFormatter.Format(elapsed) };

    public static PartResult NotImplemented { get; } = new() { Answer = SolverResult.NotImplemented };
}

/// <summary>
/// The result(s) for a request. Parts that weren't requested are left out of the JSON,
/// e.g. <c>{"Part1":{"Answer":"7","ElapsedTime":"45 milliseconds"}}</c> for a single part.
/// </summary>
public class DayResult
{
    [JsonPropertyName("Part1")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PartResult? Part1 { get; set; }

    [JsonPropertyName("Part2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PartResult? Part2 { get; set; }

    public static DayResult ForPart(int part, PartResult result) =>
        part == 1 ? new DayResult { Part1 = result } : new DayResult { Part2 = result };

    public static DayResult ForBoth(PartResult part1, PartResult part2) =>
        new() { Part1 = part1, Part2 = part2 };
}
