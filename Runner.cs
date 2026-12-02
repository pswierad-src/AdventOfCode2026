using System.Reflection;
using System.Text.RegularExpressions;

namespace AdventOfCode2026;

public class Runner
{
    private readonly Dictionary<int, Type> _days;

    public Runner()
    {
        _days = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IDay).IsAssignableFrom(t))
            .Select(t => (Type: t, Match: Regex.Match(t.Name, @"^Day(\d+)$")))
            .Where(x => x.Match.Success)
            .ToDictionary(x => int.Parse(x.Match.Groups[1].Value), x => x.Type);
    }

    public void Start()
    {
        while (true)
        {
            Console.WriteLine();
            Console.Write($"Enter day number (empty = today, 0 = exit): ");
            var input = Console.ReadLine();
            
            if (input is null)
                return;

            int day;
            if (string.IsNullOrWhiteSpace(input))
            {
                day = DateTime.Now.Day;
            }
            else if (!int.TryParse(input.Trim(), out day) || day < 0)
            {
                Console.WriteLine($"'{input.Trim()}' is not a valid day number.");
                continue;
            }

            if (day == 0)
            {
                return;
            }

            RunDay(day);
        }
    }

    private void RunDay(int day)
    {
        if (!_days.TryGetValue(day, out var type))
        {
            Console.WriteLine($"Day{day} does not exist.");
            return;
        }

        var instance = (IDay)Activator.CreateInstance(type)!;
        var dir = Path.Combine(AppContext.BaseDirectory, "Inputs", $"Day{day}");

        Console.WriteLine($"--- Day {day} ---");
        RunPart("Part 1 example", instance.Part1, Path.Combine(dir, "example1.txt"));
        RunPart("Part 1 input", instance.Part1, Path.Combine(dir, "input.txt"));
        RunPart("Part 2 example", instance.Part2, Path.Combine(dir, "example2.txt"));
        RunPart("Part 2 input", instance.Part2, Path.Combine(dir, "input.txt"));
    }

    private static void RunPart(string label, Action<string> part, string path)
    {
        try
        {
            Console.WriteLine($"{label}:");
            part(path);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
