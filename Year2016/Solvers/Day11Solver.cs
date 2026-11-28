using AdventOfCodeCore;
using Year2016.Entities;

namespace Year2016.Solvers;

/// <summary>
/// 2016 Day 11: Radioisotope Thermoelectric Generators.
/// </summary>
public class Day11Solver : ISolver
{


    public int Year => 2016;

    public int Day => 11;

    public string SolvePart1(string input)
    {
        var isolatedArea = ParseInput(input);
        return isolatedArea.MoveEquipments().ToString();
        
    }

    public string SolvePart2(string input)
    {
        var isolatedArea = ParseInput(input);
        Equipment[] extraEquipments = [
            new Equipment(EquipmentType.Generator, "elerium"),
            new Equipment(EquipmentType.Microchip, "elerium"),
            new Equipment(EquipmentType.Generator, "dilithium"),
            new Equipment(EquipmentType.Microchip, "dilithium"),
        ];
        isolatedArea.AddEquipments(1,extraEquipments.ToList());
        return isolatedArea.MoveEquipments().ToString();
    }

    private IsolatedArea ParseInput(string input) 
    {
        var isolatedArea = new IsolatedArea(input);
        return isolatedArea;
    }

}
