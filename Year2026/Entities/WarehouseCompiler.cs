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

        public WarehouseCompiler(string src, BigInteger init) 
        {
            Source = src;
            Accumulator = init;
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

                    var LeftOperand = left == "acc" ? Accumulator : BigInteger.Parse(left);
                    var RightOperand = right == "acc" ? Accumulator: BigInteger.Parse(right);
                    
                    if (!conditionSatisfied) continue;
                    
                    var Opresult = op == "+" ? LeftOperand + RightOperand : LeftOperand - RightOperand;

                    Accumulator = Opresult;

                }
            }

            return Accumulator;
        }
    }
}
