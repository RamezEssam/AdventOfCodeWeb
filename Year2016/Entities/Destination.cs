namespace Year2016.Entities;

public enum DestinationType
{
    Bot,
    Output
}

/// <summary>
/// Where a chip goes: a bot or an output bin. "bot 1" and "output 1" are different destinations.
/// </summary>
public record Destination(DestinationType Type, int Id)
{
    public static Destination Parse(string kind, string id) => kind switch
    {
        "bot" => new Destination(DestinationType.Bot, int.Parse(id)),
        "output" => new Destination(DestinationType.Output, int.Parse(id)),
        _ => throw new FormatException($"Unknown destination '{kind}'.")
    };
}
