using System.Text.Json.Serialization;

namespace AdventOfCodeWebAPI.Models;

/// <summary>
/// The answer(s) for a request. Parts that weren't requested are left out of the JSON,
/// e.g. <c>{"Part1":"7"}</c> for a single part or <c>{"Part1":"7","Part2":"30"}</c> for both.
/// </summary>
public class DayResult
{
    [JsonPropertyName("Part1")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Part1 { get; set; }

    [JsonPropertyName("Part2")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Part2 { get; set; }

    public static DayResult ForPart(int part, string answer) =>
        part == 1 ? new DayResult { Part1 = answer } : new DayResult { Part2 = answer };
}
