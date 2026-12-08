using System.Text;

namespace AdventOfCode2026.Days;

public class Day8 : IDay
{
    public void Part1(string path)
    {
        var settings = LoadPasswordSettings(path, false);
        var extendedSeed = new StringBuilder();

        extendedSeed.Append(settings.Seed);

        var n = 1;

        while (extendedSeed.Length < settings.Start + settings.Length)
        {
            var newPartOfSeed = extendedSeed.ToString().Substring(n - 1, n);
            
            extendedSeed.Append(string.Join("", newPartOfSeed.Reverse()));

            n++;
        }
        
        var password = extendedSeed.ToString().Substring((int)settings.Start - 1, settings.Length);

        Console.WriteLine($"Password is: {password}");
    }

    public void Part2(string path)
    {
        var settings = LoadPasswordSettings(path, true);
        
        var passwordIndexes = new List<long>();
        
        for (long i = 0; i < settings.Length; i++)
        {
            passwordIndexes.Add(settings.Start - 1 + i);
        }

        var password = new StringBuilder();

        foreach (var passwordIndex in passwordIndexes)
        {
            double i = passwordIndex;

            while (i >= settings.Seed.Length)
            {
                var n = Math.Floor((1 + Math.Sqrt(8 * (i - settings.Seed.Length) + 1)) / 2);
                var k = i - settings.Seed.Length - n * (n - 1) / 2;
                var j = 2 * n - 2 - k;

                i = j;
            }

            password.Append(settings.Seed[(int)i]);
        }

        Console.WriteLine($"Password is: {password}");
    }

    private record PasswordSettings(string Seed, long Start, int Length);

    private static PasswordSettings LoadPasswordSettings(string path, bool part2)
    {
        var lines = File.ReadAllLines(path);

        var seed = lines[0].Split(':').Last().TrimStart(' ');
        var start = long.Parse(lines[1].Split(':').Last().TrimStart(' '));
        var length = int.Parse(lines[2].Split(':').Last().TrimStart(' '));

        return part2
            ? new PasswordSettings(seed, start + 100000000000000, length)
            : new PasswordSettings(seed, start, length);
    }
}