namespace AdventOfCodeWebAPI.Formatters;

/// <summary>
/// Turns a solve duration into a readable string, using the two largest units that apply:
/// "2 minutes, 5 seconds", "3 seconds, 120 milliseconds" or "45 milliseconds".
/// </summary>
public static class ElapsedTimeFormatter
{
    public static string Format(TimeSpan elapsed)
    {
        var totalMinutes = (long)elapsed.TotalMinutes;

        if (totalMinutes > 0)
        {
            return $"{Unit(totalMinutes, "minute")}, {Unit(elapsed.Seconds, "second")}";
        }

        if (elapsed.Seconds > 0)
        {
            return $"{Unit(elapsed.Seconds, "second")}, {Unit(elapsed.Milliseconds, "millisecond")}";
        }

        return Unit(elapsed.Milliseconds, "millisecond");
    }

    private static string Unit(long value, string name) => value == 1 ? $"{value} {name}" : $"{value} {name}s";
}
