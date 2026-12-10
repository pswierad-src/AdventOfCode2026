namespace AdventOfCode2026.Days;

public class Day10 : IDay
{
    private readonly (int dy, int dx)[] _directions =
    [
        (-1, 0), (1, 0), (0, -1), (0, 1)
    ];
    
    public void Part1(string path)
    {
        var grids = LoadGrids(path).Select(s 
            => s.Select(l => l.ToCharArray()).ToArray()).ToList();

        long result = 1;
        
        foreach (var grid in grids)
        {
            var paths = HandleMaze(grid).Where(p => p.Steps is not null).ToList();

            var groupedPaths = paths.GroupBy(p => p.Start);

            var totalSteps = groupedPaths.Sum(groupedPath 
                => groupedPath.Min(p => p.Steps!.Count) - 1);
            
            result *= totalSteps;
        }

        Console.WriteLine($"Minimum instruction required product: {result}");

    }

    public void Part2(string path)
    {
        
    }

    private List<Path> HandleMaze(char[][] grid)
    {
        var robots = FindAll(grid, '@');
        var ends =  FindAll(grid, 'S');
        var results = new List<Path>();

        foreach (var robot in robots)
        {
            var previous = BreadthFirstSearch(grid, robot);

            foreach (var end in ends)
            {
                results.Add(new Path(
                    robot,
                    end,
                    previous.ContainsKey(end) 
                        ? RebuildPath(previous, robot, end)
                        : null));
            }
        }

        return results;
    }

    private List<(int y, int x)> RebuildPath(Dictionary<(int y, int x), (int y, int x)> prev,
        (int y, int x) start, (int y, int x) end)
    {
        var path = new List<(int y, int x)>();

        for (var step = end; step != start; step = prev[step])
        {
            path.Add(step);
        }
        
        path.Add(start);
        path.Reverse();
        
        return path;
    }

    private Dictionary<(int y, int x), (int y, int x)> BreadthFirstSearch(char[][] grid, (int y, int x) start)
    {
        var prev = new Dictionary<(int y, int x), (int y, int x)> { [start] = start };
        var queue = new Queue<(int y, int x)>();
        queue.Enqueue(start);
        
        while (queue.Count > 0)
        {
            var currentStep = queue.Dequeue();
            foreach (var (dy, dx) in _directions)
            {
                var ny = currentStep.y + dy;
                var nx = currentStep.x + dx;
                
                if (ny < 0 || ny >= grid.Length || nx < 0 || nx >= grid[ny].Length) 
                    continue;
                if (grid[ny][nx] == '#') 
                    continue;
                
                var next = (nr: ny, nc: nx);
                
                if (!prev.TryAdd(next, currentStep)) 
                    continue;

                queue.Enqueue(next);
            }
        }
        return prev;
    }


    private static List<(int y, int x)> FindAll(char[][] grid, char ch)
    {
        var list = new List<(int y, int x)>();

        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[0].Length; x++)
            {
                if(grid[y][x] == ch)
                    list.Add((y, x));
            }
        }

        return list;
    }
    
    public record Path((int y, int x) Start, (int y, int x) End, List<(int y, int x)>? Steps);
    
    private static List<List<string>> LoadGrids(string path)
    {
        var lines = File.ReadAllLines(path);

        var result = new List<List<string>>();

        var temp = new List<string>();
        
        foreach (var line in lines)
        {
            if (line == string.Empty)
            {
                result.Add(temp);
                temp = new List<string>();
                continue;
            }
            
            temp.Add(line);
        }
        
        result.Add(temp);

        return result;
    }
}