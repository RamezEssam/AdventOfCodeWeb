

namespace Year2016.Entities
{
    internal abstract record Operand;
    internal record Register(string Name, int? Value) : Operand;
    internal record Integer(int? Value) : Operand;

    internal enum AssemblyInstructionType
    {
        CPY,
        INC,
        DEC,
        JNZ
    };

    internal class AssemblyInstruction
    {
        public AssemblyInstructionType Type;

        public readonly Operand[] Operands = new Operand[2];

        public AssemblyInstruction(string input) 
        { 
            var parts = input.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            switch (parts[0]) 
            {
                case "cpy":
                    Type = AssemblyInstructionType.CPY;
                    if (parts.Length == 3)
                    {
                        if (Int32.TryParse(parts[1], out var value))
                        {
                            Operands[0] = new Integer(value);
                        }else
                        {
                            Operands[0] = new Register(parts[1], null);
                        }
                        Operands[1] = new Register(parts[2], null);
                    }else
                    {
                        throw new Exception($"Invalid instruction: {input}");
                    }
                    break;
                case "inc":
                    Type = AssemblyInstructionType.INC;
                    if (parts.Length != 2) throw new Exception($"Invalid instruction: {input}");
                    Operands[0] = new Register(parts[1], null);
                    break;
                case "dec":
                    Type = AssemblyInstructionType.DEC;
                    if (parts.Length != 2) throw new Exception($"Invalid instruction: {input}");
                    Operands[0] = new Register(parts[1], null);
                    break;
                case "jnz":
                    Type = AssemblyInstructionType.JNZ;
                    if (parts.Length == 3)
                    {
                        Operands[0] = int.TryParse(parts[1], out var val) ? new Integer(val) : new Register(parts[1], null);
                        if (int.TryParse(parts[2], out var result))
                        {
                            Operands[1] = new Integer(result);
                        }else
                        {
                            throw new Exception($"Invalid instruction: {input}");
                        }
                    }
                    else
                    {
                        throw new Exception($"Invalid instruction: {input}");
                    }
                    break;
                default:
                    throw new ArgumentException($"unsupported instruction: {parts[0]}");

            }
        }
    }

    internal class Assembunny
    {

        private Dictionary<string, int> registers = new();

        private List<AssemblyInstruction> instructions = new();

        public Assembunny(string input)
        {
            registers.Add("a", 0);
            registers.Add("b", 0);
            registers.Add("c", 0);
            registers.Add("d", 0);

            var lines = input.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var line in lines)
            {
                instructions.Add(new AssemblyInstruction(line));
            }
        }

        public void Execute()
        {
            for (int ip = 0; ip < instructions.Count;)
            {
                var instruction = instructions[ip];
                switch (instruction.Type)
                {
                    case AssemblyInstructionType.CPY:
                        switch (instruction.Operands[0])
                        {
                            case Register source:
                                switch (instruction.Operands[1])
                                {
                                    case Register target:
                                        if (registers.ContainsKey(target.Name))
                                        {
                                            registers[target.Name] = registers[source.Name];
                                        }
                                        break;
                                    default:
                                        throw new ArgumentException($"unkown operand type: {instruction.Operands[1]}");
                                }
                                break;
                            case Integer integer:
                                switch(instruction.Operands[1])
                                {
                                    case Register target:
                                        if (registers.ContainsKey(target.Name))
                                        {
                                            registers[target.Name] = integer.Value ?? 0;
                                        }
                                        break;
                                    default:
                                        throw new ArgumentException($"unkown operand type: {instruction.Operands[0]}");
                                }
                                break;
                            default:
                                throw new ArgumentException($"unkown operand type: {instruction.Operands[0]}");
                        }
                        ip++;
                        break;
                    case AssemblyInstructionType.INC:
                        switch(instruction.Operands[0])
                        {
                            case Register register:
                                if (registers.ContainsKey(register.Name))
                                {
                                    registers[register.Name] += 1;
                                }
                                break;
                            case Integer integer:
                            default: throw new ArgumentException($"unkown operand type: {instruction.Operands[0]}");
                        }
                        ip++;
                        break;
                    case AssemblyInstructionType.DEC:
                        switch (instruction.Operands[0])
                        {
                            case Register register:
                                if (registers.ContainsKey(register.Name))
                                {
                                    registers[register.Name] += -1;
                                }
                                break;
                            case Integer integer:
                            default: throw new ArgumentException($"unkown operand type: {instruction.Operands[0]}");
                        }
                        ip++;
                        break;
                    case AssemblyInstructionType.JNZ:
                        switch (instruction.Operands[0])
                        {
                            case Register register:
                                if (registers.ContainsKey(register.Name))
                                {
                                    if (registers[register.Name] != 0) 
                                    {
                                        switch (instruction.Operands[1]) 
                                        {
                                            case Integer jump:
                                                if (jump.Value.HasValue)
                                                {
                                                    ip += (int)jump.Value;
                                                }else
                                                {
                                                    throw new Exception("Invalid jump instruction: ");
                                                }
                                                break;
                                            default:
                                                throw new ArgumentException($"unkown operand type: {instruction.Operands[0]}");
                                        }
                                    }else
                                    {
                                        ip++;
                                    }
                                    
                                }
                                break;
                            case Integer integer:
                                if (integer.Value.HasValue && integer.Value.Value != 0)
                                {
                                    switch(instruction.Operands[1])
                                    {
                                        case Integer jump:
                                            if (jump.Value.HasValue)
                                            {
                                                ip += (int)jump.Value.Value;
                                            }
                                            break;
                                        default : throw new Exception("invalid jump value");
                                    }
                                }else
                                {
                                    ip++;
                                }
                                break;
                            default:
                                throw new ArgumentException($"unkown operand type: {instruction.Operands[0]}");
                        }
                        break;
                    default:
                        throw new Exception($"Invalid instruction: {instruction.Type}");

                    
                }
            }
        }

        public void SetRegisterValue(string name, int value)
        {
            if (registers.ContainsKey(name))
            {
                registers[name] = value;
            }
            else
            {
                throw new Exception($"unknown register {name}");
            }
        }

        public int GetRegisterValue(string name)
        {
            if (registers.ContainsKey(name))
            {
                return registers[name];
            }
            else
            {
                throw new Exception($"unknown register {name}");
            }
        }
    }
}
