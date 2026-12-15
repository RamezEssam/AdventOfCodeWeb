using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Year2026.Entities
{
    internal class WarehouseCompiler
    {
        private static readonly Regex Grammar = new Regex(
            @"(?<target>acc)\s+=\s+(?<leftOperand>acc|-?\d+)\s+(?<operator>[+-])\s+(?<rightOperand>acc|-?\d+)(?:\s+if\s+(?<conditionTarget>acc)\s+(?<conditionOperator>[><])\s+(?<conditionValue>-?\d+))?",
            RegexOptions.Compiled);

        private readonly string Source = string.Empty;

        private BigInteger Accumulator;

        private BigInteger? Target;

        public WarehouseCompiler(string src, BigInteger init, BigInteger? target = null) 
        {
            Source = src;
            Accumulator = init;
            Target = target;
        }



        public BigInteger CompileAndRun()
        {
            var lines = Source.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var line in lines) 
            {
                var match = Grammar.Match(line);
                if (match.Success) 
                {
                    var target = match.Groups["target"].Value;
                    var left = match.Groups["leftOperand"].Value;
                    var op = match.Groups["operator"].Value;
                    var right = match.Groups["rightOperand"].Value;

                    var hasCondition = match.Groups["conditionTarget"].Success;

                    string? conditionOperator;
                    BigInteger? conditionValue;
                    bool conditionSatisfied = true;

                    if (hasCondition)
                    {
                        conditionOperator = match.Groups["conditionOperator"].Value;
                        conditionValue = BigInteger.Parse(match.Groups["conditionValue"].Value);
                        conditionSatisfied = conditionOperator == ">" ? Accumulator > conditionValue : Accumulator < conditionValue;
                    }

                    if (!conditionSatisfied) continue;

                    var LeftOperand = left == "acc" ? Accumulator : BigInteger.Parse(left);
                    var RightOperand = right == "acc" ? Accumulator: BigInteger.Parse(right);

                    
                    var Opresult = op == "+" ? LeftOperand + RightOperand : LeftOperand - RightOperand;

                    Accumulator = Opresult;

                }
            }

            return Accumulator;
        }

        /// <summary>
        /// Counts the initial accumulator values that end up at the target given to the constructor.
        /// Works backwards from the last line, tracking the possible accumulator values
        /// as a list of disjoint ranges. For each line, a value before it either
        /// satisfied the condition (undo the assignment) or did not (value unchanged).
        /// </summary>
        public BigInteger CountInitialValuesReachingTarget()
        {
            var target = Target ?? throw new InvalidOperationException("No target accumulator value was given.");
            var instructions = ParseInstructions();
            var ranges = new List<ValueRange> { new ValueRange(target, target) };

            for (int i = instructions.Count - 1; i >= 0; i--)
            {
                var instruction = instructions[i];
                var previous = new List<ValueRange>();

                foreach (var range in ranges)
                {
                    // The line ran: undo acc = sign * acc + constant, keep values satisfying the condition.
                    var undone = instruction.Sign == 1
                        ? new ValueRange(range.Low - instruction.Constant, range.High - instruction.Constant)
                        : new ValueRange(instruction.Constant - range.High, instruction.Constant - range.Low);
                    AddIfNotEmpty(previous, instruction.Clip(undone, satisfied: true));

                    // The line was skipped: the value is unchanged and must fail the condition.
                    if (instruction.HasCondition)
                    {
                        AddIfNotEmpty(previous, instruction.Clip(range, satisfied: false));
                    }
                }

                ranges = Merge(previous);
            }

            return ranges.Aggregate(BigInteger.Zero, (total, range) => total + range.High - range.Low + 1);
        }

        private List<Instruction> ParseInstructions()
        {
            var instructions = new List<Instruction>();
            var lines = Source.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var line in lines)
            {
                var match = Grammar.Match(line);
                if (!match.Success) continue;

                var left = match.Groups["leftOperand"].Value;
                var op = match.Groups["operator"].Value;
                var right = match.Groups["rightOperand"].Value;

                int sign;
                BigInteger constant;

                if (left == "acc" && right != "acc")
                {
                    // acc = acc +/- c
                    sign = 1;
                    constant = op == "+" ? BigInteger.Parse(right) : -BigInteger.Parse(right);
                }
                else if (left != "acc" && right == "acc")
                {
                    // acc = c +/- acc
                    sign = op == "+" ? 1 : -1;
                    constant = BigInteger.Parse(left);
                }
                else
                {
                    throw new InvalidOperationException($"Unsupported instruction: {line}");
                }

                string? conditionOperator = null;
                BigInteger conditionValue = BigInteger.Zero;

                if (match.Groups["conditionTarget"].Success)
                {
                    conditionOperator = match.Groups["conditionOperator"].Value;
                    conditionValue = BigInteger.Parse(match.Groups["conditionValue"].Value);
                }

                instructions.Add(new Instruction(sign, constant, conditionOperator, conditionValue));
            }

            return instructions;
        }

        private static void AddIfNotEmpty(List<ValueRange> ranges, ValueRange range)
        {
            if (range.Low <= range.High) ranges.Add(range);
        }

        private static List<ValueRange> Merge(List<ValueRange> ranges)
        {
            var merged = new List<ValueRange>();

            foreach (var range in ranges.OrderBy(r => r.Low))
            {
                if (merged.Count > 0 && range.Low <= merged[^1].High + 1)
                {
                    var last = merged[^1];
                    merged[^1] = new ValueRange(last.Low, BigInteger.Max(last.High, range.High));
                }
                else
                {
                    merged.Add(range);
                }
            }

            return merged;
        }

        private readonly record struct ValueRange(BigInteger Low, BigInteger High);

        private readonly record struct Instruction(int Sign, BigInteger Constant, string? ConditionOperator, BigInteger ConditionValue)
        {
            public bool HasCondition => ConditionOperator != null;

            /// <summary>
            /// Restricts a range to the values that satisfy (or fail) this instruction's condition.
            /// </summary>
            public ValueRange Clip(ValueRange range, bool satisfied)
            {
                if (!HasCondition) return satisfied ? range : new ValueRange(BigInteger.One, BigInteger.Zero);

                // "acc > v" holds on [v + 1, inf) and fails on (-inf, v]; "acc < v" holds on (-inf, v - 1] and fails on [v, inf).
                var keepsHighSide = (ConditionOperator == ">") == satisfied;

                return keepsHighSide
                    ? new ValueRange(BigInteger.Max(range.Low, ConditionOperator == ">" ? ConditionValue + 1 : ConditionValue), range.High)
                    : new ValueRange(range.Low, BigInteger.Min(range.High, ConditionOperator == ">" ? ConditionValue : ConditionValue - 1));
            }
        }
    }
}
