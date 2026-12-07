using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days;

public class Day7 : IDay
{
    public void Part1(string path)
    {
        var points = LoadCoordinates(path, "SHOVEL");

        var shovel = points.First(p => p.Name == "SHOVEL");

        Console.WriteLine($"SHOVEL coordinates are: {shovel.Y},{shovel.X}");
    }

    public void Part2(string path)
    {
        if (path.Contains("example"))
            return;

        var points = LoadCoordinates(path, "SHOVEL");

        var (equationsY, equationsX) = BuildEquations(points);
        
        
        var x = JsonSerializer.Serialize(equationsY);

        var parsedY = equationsY.Select(ParseEquation).ToList();
        var parsedX = equationsX.Select(ParseEquation).ToList();

        var result = LinearSolver.Solve(parsedY, parsedX, "X");
        
        Console.WriteLine($"Y:{result.Value.Y}, X:{result.Value.X}");
    }

    public (List<string> equationsY, List<string> equationsX) BuildEquations(List<Point> points)
    {
        var yEquations = new List<string>();
        var xEquations = new List<string>();

        foreach (var p in points)
        {
            var d = p.Directions;

            if (d.Contains("at"))
            {
                var coords = d.Last().Split(',');
                yEquations.Add($"{int.Parse(coords[0])}={p.Name}");
                xEquations.Add($"{int.Parse(coords[1])}={p.Name}");
            }
            else if (d.Contains("from"))
            {
                var offsets = d[1].Split(',');
                yEquations.Add($"{p.Name}-{d.Last()}={int.Parse(offsets[0])}");
                xEquations.Add($"{p.Name}-{d.Last()}={int.Parse(offsets[1])}");
            }
            else if (d.Contains("between"))
            {
                var equation = $"2{p.Name}-{d[2]}-{d[4]}=0";
                yEquations.Add(equation);
                xEquations.Add(equation);
            }
        }

        return (yEquations, xEquations);
    }

    static (Dictionary<string, double> Terms, double Rhs) ParseEquation(string equation)
    {
        var sides = equation.Split('=');

        if (double.TryParse(sides[0], NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            (sides[0], sides[1]) = (sides[1], sides[0]);

        var terms = new Dictionary<string, double>();

        foreach (Match m in Regex.Matches(sides[0], @"([+-]?)(\d*)([A-Za-z]\w*)"))
        {
            double number = m.Groups[2].Value.Length > 0
                ? double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)
                : 1;
            if (m.Groups[1].Value == "-") number = -number;

            string name = m.Groups[3].Value;
            terms[name] = terms.GetValueOrDefault(name) + number;
        }

        return (terms, double.Parse(sides[1], CultureInfo.InvariantCulture));
    }

    public List<Point> LoadCoordinates(string path, string pointLookingFor)
    {
        var points = File.ReadAllLines(path)
            .Select(line => line.Split(' ', 2))
            .Select(point => new Point(point[0], point[1].Split(' '), null, null))
            .ToList();

        while (!points.First(p => p.Name == pointLookingFor).HasCoordinates())
        {
            foreach (var point in points)
            {
                if (point.HasCoordinates())
                    continue;

                if (point.Directions.Contains("at"))
                {
                    var coords = point.Directions.Last().Split(',');

                    point.Y = int.Parse(coords[0]);
                    point.X = int.Parse(coords[1]);
                    continue;
                }

                if (point.Directions.Contains("from"))
                {
                    var distance = point.Directions[1];
                    var from = points.FirstOrDefault(p => p.Name == point.Directions.Last());

                    if (from is null)
                        continue;

                    if (!from.HasCoordinates())
                        continue;

                    var parsedCoords = distance.Split(',').Select(d
                        => int.Parse(d.Contains('+') ? d[1..] : d)).ToList();

                    point.Y = from.Y + parsedCoords[0];
                    point.X = from.X + parsedCoords[1];

                    continue;
                }

                if (point.Directions.Contains("between"))
                {
                    var pointFrom = points.FirstOrDefault(p => p.Name == point.Directions[2]);
                    var pointTo = points.FirstOrDefault(p => p.Name == point.Directions[4]);

                    if (pointFrom is null || pointTo is null)
                        continue;

                    if (!pointFrom.HasCoordinates() || !pointTo.HasCoordinates())
                        continue;

                    var dY = pointTo.Y - pointFrom.Y;
                    var dX = pointTo.X - pointFrom.X;

                    point.Y = pointFrom.Y + dY / 2;
                    point.X = pointFrom.X + dX / 2;
                }
            }
        }

        return points;
    }

    public class Point(string name, string[] directions, int? y, int? x)
    {
        public string Name { get; } = name;
        public string[] Directions { get; } = directions;
        public int? Y { get; set; } = y;
        public int? X { get; set; } = x;

        public bool HasCoordinates()
            => Y != null && X != null;
    }
}

//Yes, I stole it from Internets. No, I'm not writing solver from scratch myself. Even for AoC
public static class LinearSolver
{
    const double Eps = 1e-9;
    
    public static (double Y, double X)? Solve(
        List<(Dictionary<string, double> Terms, double Rhs)> parsedY,
        List<(Dictionary<string, double> Terms, double Rhs)> parsedX,
        string target)
    {
        var names = new List<string>();
        var column = new Dictionary<string, int>();
        foreach (var (terms, _) in parsedY)
        {
            foreach (var name in terms.Keys.Where(name => !column.ContainsKey(name)))
            {
                column[name] = names.Count;
                names.Add(name);
            }
        }

        var rows = parsedY.Count;
        var cols = names.Count;

        var grid = new double[rows, cols];
        var y = new double[rows];
        var x = new double[rows];
        var fromLines = new List<HashSet<int>>();

        for (var r = 0; r < rows; r++)
        {
            foreach (var (name, number) in parsedY[r].Terms)
                grid[r, column[name]] = number;

            y[r] = parsedY[r].Rhs;
            x[r] = parsedX[r].Rhs;
            fromLines.Add([r + 1]);
        }

        var pivotRowOfColumn = Enumerable.Repeat(-1, cols).ToArray();
        var isPivotRow = new bool[rows];

        for (var c = 0; c < cols; c++)
        {
            var best = -1;
            var bestSize = Eps;
            for (var r = 0; r < rows; r++)
            {
                if (isPivotRow[r] || !(Math.Abs(grid[r, c]) > bestSize)) continue;
                best = r;
                bestSize = Math.Abs(grid[r, c]);
            }
            if (best == -1)
                continue;
            
            var f = grid[best, c];
            for (var k = 0; k < cols; k++)
            {
                grid[best, k] /= f;
            }

            y[best] /= f;
            x[best] /= f;

            for (var r = 0; r < rows; r++)
            {
                if (r == best || grid[r, c] == 0)
                    continue;

                var m = grid[r, c];
                for (var k = 0; k < cols; k++)
                {
                    grid[r, k] -= m * grid[best, k];
                    if (Math.Abs(grid[r, k]) < Eps) grid[r, k] = 0;
                }
                y[r] -= m * y[best];
                x[r] -= m * x[best];
                fromLines[r].UnionWith(fromLines[best]);
            }

            pivotRowOfColumn[c] = best;
            isPivotRow[best] = true;
        }

        column.TryGetValue(target, out var value);
        
        return (Math.Round(y[pivotRowOfColumn[value]], 6),
            Math.Round(x[pivotRowOfColumn[value]], 6));
    }
}