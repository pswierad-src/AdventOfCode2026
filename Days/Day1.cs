namespace AdventOfCode2026.Days;

public class Day1 : IDay
{
    public void Part1(string path)
    {
        var lines = File.ReadAllLines(path);
        
        var numbers = lines.Select(int.Parse);

        var groups = numbers
            .CountBy(x => x)
            .OrderByDescending(y => y.Value);

        var top = groups.Take(3).Select(y => y.Key).ToList();
        var mult = top[0] * top[1] * top[2];

        Console.WriteLine($"Multiplying top 3 appearing yields: {mult}");
    }

    public void Part2(string path)
    {
        var lines = File.ReadAllLines(path);
        
        var numbers = lines.Select(int.Parse);

        var groups = numbers
            .CountBy(x => x)
            .OrderBy(y => y.Value);

        var low = groups.Take(3).Select(y => y.Key).ToList();
        var mult = low[0] * low[1] * low[2];

        Console.WriteLine($"Multiplying top 3 least appearing yields: {mult}");
    }
}
