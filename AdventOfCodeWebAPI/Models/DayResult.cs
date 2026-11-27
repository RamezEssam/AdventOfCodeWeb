using System.Text.Json.Serialization;

namespace AdventOfCodeWebAPI.Models;

/// <summary>
/// The answer for the requested part. Only that part is serialized, e.g. <c>{"Part1":"7"}</c>.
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
