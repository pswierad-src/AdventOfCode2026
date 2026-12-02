using System.Text;

namespace AdventOfCode2026.Days;

public class Day2 : IDay
{
    public void Part1(string path)
    {
        var lines = File.ReadAllLines(path);

        foreach (var line in lines)
        {
            var travelPath = 'r' + line;
            var totalSteps = 0;
        
            for (var i = 0; i < travelPath.Length-1; i++)
            {
                 var step = TravelStep(travelPath[i], travelPath[i + 1]);
                 totalSteps += step;
            }

            Console.WriteLine($"{totalSteps}");
        }
    }

    public void Part2(string path)
    {
        var lines = File.ReadAllLines(path);
        
        foreach (var line in lines)
        {
            var orderedLine = 'r'+ OrderPath(line);

            var totalSteps = 0;
        
            for (var i = 0; i < orderedLine.Length-1; i++)
            {
                var step = TravelStep(orderedLine[i], orderedLine[i + 1]);
                totalSteps += step;
            }

            Console.WriteLine($"{totalSteps}");
        }
    }

    private static int TravelStep(char from, char to)
    {
        var pattern = "roygbv".ToCharArray();

        var startingPoint = pattern.IndexOf(from);
        var endingPoint = pattern.IndexOf(to);

        if (startingPoint < endingPoint)
        {
            return endingPoint-startingPoint;
        }
        
        if (startingPoint > endingPoint)
        {
            return 6 - (startingPoint - endingPoint);
        }
        
        return 6;
    }

    private static string OrderPath(string input)
    {
        var orderingPattern = "rvbgyo".ToCharArray();

        var orderedPath = "";

        foreach (var color in orderingPattern)
        {
            var count = input.Count(c => c == color);

            var x = new StringBuilder();
            x.Append(color, count);

            orderedPath += x.ToString();
        }
        
        return orderedPath;
    }
}
