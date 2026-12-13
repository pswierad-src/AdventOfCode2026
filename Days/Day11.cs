namespace AdventOfCode2026.Days;

public class Day11 : IDay
{
    //acc = acc + X
    //acc = X - acc
    //... if acc < Y
    
    
    public void Part1(string path)
    {
        var operations = File.ReadAllLines(path).Select(op => op.Split(' '));
        
        long acc = 2026;

        foreach (var operation in operations)
        {
            if (operation.Length > 5)
            {
                if (EvaluateCondition(operation, acc))
                {
                    acc = GetNextAcc(operation, acc);
                }
                
                continue;
            }
            
            acc = GetNextAcc(operation, acc);
        }

        Console.WriteLine($"Location ID: {acc}");
    }
    
    private static bool EvaluateCondition(string[] operation, long acc)
    {
        return operation[7] switch
        {
            ">" => acc > long.Parse(operation[8]),
            "<" => acc < long.Parse(operation[8]),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
    
    private static long GetNextAcc(string[] operation, long acc)
    {
        return operation[3] switch
        {
            "+" => acc + long.Parse(operation[4]),
            "-" => long.Parse(operation[2]) - acc,
            _ => throw new ArgumentOutOfRangeException()
        };
    }


    public void Part2(string path)
    {
        var operations = File.ReadAllLines(path).Select(op => op.Split(' '));
        operations = operations.Reverse();
        
        long acc = 2026;

        List<(long from, long to)> Ranges = [(acc, acc)];
        List<(long from, long to)> Temp = [];

        foreach (var operation in operations)
        {
            Temp.Clear();

            foreach (var range in Ranges)
            {
                long from = 0;
                long to = 0;
                
                if (operation[2] == "acc")
                {
                    to = range.to - long.Parse(operation[4]);
                    from = range.from - long.Parse(operation[4]);
                }
                else
                {
                    to = long.Parse(operation[2]) - range.from;
                    from = long.Parse(operation[2]) - range.to;
                }

                var condition = operation.Length > 5
                    ? operation[7]
                    : string.Empty;

                switch (condition)
                {
                    case ">":
                        Temp.Add((range.from, Math.Min(range.to, long.Parse(operation[8]))));
                        Temp.Add((Math.Max(from, long.Parse(operation[8])+1), to));
                        break;
                    case "<":
                        Temp.Add((Math.Max(range.from, long.Parse(operation[8])),range.to));
                        Temp.Add((from, Math.Min(to, long.Parse(operation[8])-1)));
                        break;
                    default:
                        Temp.Add((from, to));
                        break;
                }
            }

            Ranges.Clear();
            
            Temp.Sort(static (x, y) => x.from.CompareTo(y.from));

            foreach (var range in Temp.Where(range => range.from <= range.to))
            {
                if (Ranges.Count > 0)
                {
                    if (range.from <= Ranges[^1].to + 1)
                    {
                        Ranges[^1] = (Ranges[^1].from, Math.Max(Ranges[^1].to, range.to));
                        continue;
                    }
                }

                Ranges.Add(range);
            }
        }

        var result = Ranges.Sum(r => r.to - r.from + 1);

        Console.WriteLine($"Location ID: {result}");
    }
}