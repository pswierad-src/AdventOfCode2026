namespace AdventOfCode2026.Days;

public class Day6 : IDay
{
    public void Part1(string path)
    {
        var graph = GetGraph(path);
        var grid = ToGrid(graph);

        var middle = Convert.ToInt32(Math.Ceiling((double)grid.Length / 2.0));

        Console.WriteLine($"Center number is: {grid[middle-1][middle-1]}");
    }

    public void Part2(string path)
    {
        if(path.Contains("example"))
            return;
        
        var graph = GetGraph(path);
        var grid = ToGrid(graph);

        var orientations = new List<int[][]>();
        
        for (var i = 0; i < 4; i++)
        {
            var g = RotateClockwise(grid, i);
            
            orientations.AddRange([
                Mirror(g, false, false),
                Mirror(g, false, true),
                Mirror(g, true, false),
                Mirror(g, true, true),
            ]);
        }

        (int y, int x) a = (-1, -1);
        (int y, int x) b = (-1, -1);
        (int y, int x) c = (-1, -1);
        
        (int y, int x) firstToSecond = (b.y - a.y, b.x - a.x);
        (int y, int x) firstToThird = (c.y - a.y, c.x - a.x);

        foreach (var orientation in orientations)
        {
            var coords = GetCoordOf(orientation, 1);

            try
            {
                var second = orientation[coords.y + firstToSecond.y][coords.x + firstToSecond.x];
                var third = orientation[coords.y + firstToThird.y][coords.x +  firstToThird.x];

                if (second == 2 && third == 3)
                {
                    var light = GetCoordOf(orientation, -1);

                    (int y, int x) finalVector = (light.y - coords.y,  light.x - coords.x);
                    
                    (int y, int x) finalCoord = (a.y + finalVector.y, a.x + finalVector.x);

                    Console.WriteLine($"Coordinates are Y:{finalCoord.y} X:{finalCoord.x}");
                }
            }
            catch
            {
            }
        }
    }

    private static (int y, int x) GetCoordOf(int[][] grid, int value)
    {
        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid.First().Length; x++)
            {
                if(grid[y][x] == value)
                    return (y, x);
                        
            }
        }
        
        throw new Exception("not found");
    }

    private static int[][] Mirror(int[][] grid, bool alongY, bool alongX)
    {
        var result = new int[grid.Length][];

        for (var i = 0; i < grid.Length; i++)
        {
            var srcRow = alongX ? grid.Length - 1 - i : i;
            result[i] = new int[grid.Length];
            
            for (var j = 0; j < grid.Length; j++)
            {
                var srcCol = alongY ? grid.Length - 1 - j : j;
                result[i][j] = grid[srcRow][srcCol];
            }
        }
        
        return result;
    }
    
    private static int[][] RotateClockwise(int[][] matrix, int times)
    {
        if (times == 0)
            return matrix;
        
        var n = matrix.Length;
        var result = new int[n][];
        
        for (var t = 0; t < times; t++)
        {
            for (var i = 0; i < n; i++)
            {
                result[i] = new int[n];
            }

            for (var row = 0; row < n; row++)
            {
                for (var col = 0; col < n; col++)
                {
                    result[col][n - 1 - row] = matrix[row][col];
                }
            }
        }

        return result;
    }

    private static Dictionary<int, List<int>> GetGraph(string path)
    {
        var instructions = File.ReadAllLines(path).Select(i => i.Split("-").ToList()).ToList();

        var nodes = new List<int>();

        foreach (var instruction in instructions)
        {
            nodes.Add(int.Parse(instruction[0]));
            nodes.AddRange(instruction[1].Split(",").Select(int.Parse).ToList());
        }
        
        nodes = nodes.Distinct().ToList();
        
        var lookup = instructions.ToDictionary(
            instruction => int.Parse(instruction[0]),
            instruction => instruction[1].Split(",").Select(int.Parse).ToArray());

        var graph = new Dictionary<int, List<int>>();
        
        foreach (var node in nodes)
        {
            var neighbours = new List<int>();

            if (lookup.TryGetValue(node, out var n))
            {
                neighbours.AddRange(n.ToList());
            }

            var neighboursValues = lookup
                .Where(i => i.Value.Contains(node))
                .Select(i => i.Key);
            
            neighbours.AddRange(neighboursValues);
            
            graph.Add(node, neighbours);
        }

        return graph;
    }

    private static int[][] ToGrid(Dictionary<int, List<int>> graph)
    {
        var side = (int)Math.Round(Math.Sqrt(graph.Count));
        var grid = new int[side][];

        for (var r = 0; r < side; r++)
        {
            grid[r] = new int[side];
        }

        var corner = graph.Keys.First(k => graph[k].Count == 2);
        grid[0][0] = corner;
        var seen = new HashSet<int> {corner};

        for (var i = 1; i < side; i++)
        {
            grid[0][i] = graph[grid[0][i - 1]]
                .Where(nb => !seen.Contains(nb))
                .OrderBy(nb => graph[nb].Count)
                .First();

            seen.Add(grid[0][i]);
        }

        for (var y = 1; y < side; y++)
        {
            for (var x = 0; x < side; x++)
            {
                grid[y][x] = graph[grid[y - 1][x]].First(nb => !seen.Contains(nb));
                seen.Add(grid[y][x]);
            }
        }

        return grid;
    }
}
