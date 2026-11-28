using AdventOfCodeCore;
using Year2016.Entities;

namespace Year2016.Solvers;

/// <summary>
/// 2016 Day 11: Radioisotope Thermoelectric Generators.
/// </summary>
public class Day12Solver : ISolver
{


    public int Year => 2016;

    public int Day => 12;

    public string SolvePart1(string input)
    {
        var assembunny = ParseInput(input);
        assembunny.Execute();
        return assembunny.GetRegisterValue("a").ToString();

    }

    public string SolvePart2(string input)
    {
        var assembunny = ParseInput(input);
        assembunny.SetRegisterValue("c", 1);
        assembunny.Execute();
        return assembunny.GetRegisterValue("a").ToString();
    }

    private Assembunny ParseInput(string input) 
    {
        var assembunny = new Assembunny(input);
        return assembunny;
    }

}
