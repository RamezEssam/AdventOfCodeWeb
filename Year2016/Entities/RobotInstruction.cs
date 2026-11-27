namespace Year2016.Entities;

/// <summary>
/// One parsed line of the 2016 Day 10 puzzle input. Either:
/// <code>value 5 goes to bot 2</code>
/// <code>bot 2 gives low to bot 1 and high to output 0</code>
/// </summary>
public class RobotInstruction
{
    public InstructionType Type { get; }

    /// <summary>The chip value. Only set for <see cref="InstructionType.ValueTransfer"/>.</summary>
    public int Value { get; }

    /// <summary>The bot receiving the chip (ValueTransfer) or the bot handing out chips (Exchange).</summary>
    public int BotId { get; }

    /// <summary>Where the lower chip goes. Only set for <see cref="InstructionType.Exchange"/>.</summary>
    public Destination? Low { get; }

    /// <summary>Where the higher chip goes. Only set for <see cref="InstructionType.Exchange"/>.</summary>
    public Destination? High { get; }

    public RobotInstruction(string line)
    {
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        switch (parts[0])
        {
            // value 5 goes to bot 2
            case "value" when parts.Length == 6:
                Type = InstructionType.ValueTransfer;
                Value = int.Parse(parts[1]);
                BotId = int.Parse(parts[5]);
                break;

            // bot 2 gives low to bot 1 and high to bot 0
            case "bot" when parts.Length == 12:
                Type = InstructionType.Exchange;
                BotId = int.Parse(parts[1]);
                Low = Destination.Parse(parts[5], parts[6]);
                High = Destination.Parse(parts[10], parts[11]);
                break;

            default:
                throw new FormatException($"Invalid instruction: '{line}'");
        }
    }
}
