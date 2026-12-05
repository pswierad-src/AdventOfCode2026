namespace AdventOfCode2026.Days;

public class Day5 : IDay
{
    public void Part1(string path)
    {
        var buttons = File.ReadAllLines(path).First().Split(" ");

        var combinations = GetPermutations(Enumerable.Range(0, buttons.Length).ToList(), 3);
        
        var numbers = new List<long>();

        foreach (var combination in combinations)
        {
            long startingNum = 0;

            foreach (var operation in combination)
            {
                startingNum = PressButton(buttons[operation], startingNum);
            }
            
            numbers.Add(startingNum);
        }

        numbers = numbers.OrderBy(n => n).Distinct().ToList();

        Console.WriteLine($"Sum of all distinct numbers: {numbers.Sum()}");
    }

    public void Part2(string path)
    {
        var buttons = File.ReadAllLines(path).First().Split(" ");

        List<long> allNumbers = [0];
        List<long> lastSeen = [0];

        do
        {
            var next = new List<long>();
            
            foreach (var number in lastSeen)
            {
                foreach (var button in buttons)
                {
                    var result = PressButton(button, number);
                    
                    if(result is < 10000 and > 0)
                        next.Add(result);
                }
            }
            
            lastSeen = next;
            lastSeen = lastSeen.Except(allNumbers).ToList();

            if (lastSeen.Count == 0)
                break;
            
            allNumbers.AddRange(lastSeen);
        } while (true);

        Console.WriteLine($"Sum of all distinct numbers: {allNumbers.Distinct().Sum()}");
    }

    private static long PressButton(string button, long input)
    {
        var operation = button.TrimStart('[').TrimEnd(']');

        if (operation == "bksp")
        {
            return long.TryParse(input.ToString()[..^1], out var output)
                ? output
                : 0;
        }

        if (operation == "oct")
        {
            var octal = Convert.ToString(input, 8);
            
            return long.Parse(octal);
        }

        if (operation.Contains("->"))
        {
            var (from, to) = operation.Split("->") switch
            {
                var p => (long.Parse(p[0]), long.Parse(p[1])) 
            };

            return long.Parse(input.ToString().Replace(from.ToString(), to.ToString()));
        }

        if (operation.Contains('/'))
        {
            var divisor = long.Parse(operation[1..]);

            return input / divisor;
        }

        if (operation.Contains('*'))
        {
            var multiplier = long.Parse(operation[1..]);
            
            return input * multiplier;
        }

        if (long.TryParse(operation, out var append))
        {
            return input == 0 
                ? append 
                : long.Parse($"{input}{append}");
        }

        throw new Exception("Does this operation even exist brother?");
    }

    private static IEnumerable<IEnumerable<int>> GetPermutations(IList<int> buttons, int length)
    {
        if (length == 1)
        {
            return buttons.Select(t => new[] { t });
        }
        
        return GetPermutations(buttons, length - 1)
            .SelectMany(t => buttons, (t1, t2) => t1.Concat([t2]));
    }

    private static long Factorial(int n)
    {
        if (n < 0)
            throw new Exception("Factorial must be counted from positive number dumbass");

        long result = 1;

        for (var i = 2; i <= n; i++)
            result *= i;
        
        return result;
    }
}
