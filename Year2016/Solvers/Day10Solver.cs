using AdventOfCodeCore;
using Year2016.Entities;

namespace Year2016.Solvers;

/// <summary>
/// 2016 Day 10: Balance Bots.
/// </summary>
public class Day10Solver : ISolver
{
    private const int TargetLow = 17;
    private const int TargetHigh = 61;

    public int Year => 2016;

    public int Day => 10;

    public string SolvePart1(string input)
    {
        var comparison = Simulate(ParseInput(input)).Comparisons
            .FirstOrDefault(c => c.Low == TargetLow && c.High == TargetHigh);

        return comparison == default ? "No bot compares those chips" : comparison.BotId.ToString();
    }

    public string SolvePart2(string input)
    {
        var outputs = Simulate(ParseInput(input)).Outputs;
        long product = 1;

        foreach (var id in new[] { 0, 1, 2 })
        {
            if (!outputs.TryGetValue(id, out var chips))
            {
                // Reported as invalid input (400): these instructions never put a chip in this bin.
                throw new FormatException($"Output {id} never receives a chip.");
            }

            product *= chips[0];
        }

        return product.ToString();
    }

    /// <summary>
    /// Runs the factory until no bot holds two chips.
    /// Returns every comparison made (in order) and what ended up in each output bin.
    /// </summary>
    private static (List<(int BotId, int Low, int High)> Comparisons, Dictionary<int, List<int>> Outputs) Simulate(
        List<RobotInstruction> instructions)
    {
        var rules = new Dictionary<int, RobotInstruction>();
        var bots = new Dictionary<int, List<int>>();
        var outputs = new Dictionary<int, List<int>>();
        var comparisons = new List<(int BotId, int Low, int High)>();
        var ready = new Queue<int>();

        void Give(Destination destination, int value)
        {
            var bins = destination.Type == DestinationType.Bot ? bots : outputs;
            if (!bins.TryGetValue(destination.Id, out var chips))
            {
                bins[destination.Id] = chips = new List<int>();
            }

            chips.Add(value);

            if (destination.Type == DestinationType.Bot && chips.Count == 2)
            {
                ready.Enqueue(destination.Id);
            }
        }

        foreach (var instruction in instructions)
        {
            if (instruction.Type == InstructionType.Exchange)
            {
                rules[instruction.BotId] = instruction;
            }
        }

        foreach (var instruction in instructions)
        {
            if (instruction.Type == InstructionType.ValueTransfer)
            {
                Give(new Destination(DestinationType.Bot, instruction.BotId), instruction.Value);
            }
        }

        while (ready.Count > 0)
        {
            var botId = ready.Dequeue();
            var chips = bots[botId];

            if (!rules.TryGetValue(botId, out var rule))
            {
                throw new InvalidOperationException($"Bot {botId} has two chips but no instruction.");
            }

            var low = Math.Min(chips[0], chips[1]);
            var high = Math.Max(chips[0], chips[1]);
            chips.Clear();

            comparisons.Add((botId, low, high));
            Give(rule.Low!, low);
            Give(rule.High!, high);
        }

        return (comparisons, outputs);
    }

    private static List<RobotInstruction> ParseInput(string input)
    {
        var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return lines.Select(line => new RobotInstruction(line)).ToList();
    }
}
