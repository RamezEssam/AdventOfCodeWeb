namespace AdventOfCodeCore;

/// <summary>
/// One implementation per Advent of Code day. Shared by every year project and the Web API.
/// </summary>
public interface ISolver
{
    int Year { get; }

    int Day { get; }

    string SolvePart1(string input);

    string SolvePart2(string input);
}
