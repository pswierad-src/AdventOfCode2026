namespace AdventOfCode2026.Utils;

public static class Maze
{
    public static (int dy, int dx)[] Directions =
    [
        (-1, 0), (1, 0), (0, -1), (0, 1)
    ];
    
    public static (Dictionary<string, string> prev, Dictionary<string, int> directions, string? goal)
        SyncBreadthFirstSearch(char[][] grid, List<(int y, int x)> start, Func<(int y, int x)[], bool> isGoal)
    {
        var startCells = start.Distinct().ToArray();
        var startKey = StateKey(startCells);
        var prev = new Dictionary<string, string> { [startKey] = startKey };
        var directions = new Dictionary<string, int>();
        var queue = new Queue<(int y, int x)[]>();
        queue.Enqueue(startCells);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            var currentKey = StateKey(current);

            if (isGoal(current))
                return (prev, directions, currentKey);

            for (var d = 0; d < Directions.Length; d++)
            {
                var next = MoveAll(grid, current, Directions[d]);
                var nextKey = StateKey(next);

                if (!prev.TryAdd(nextKey, currentKey))
                    continue;

                directions[nextKey] = d;
                queue.Enqueue(next);
            }
        }
        return (prev, directions, null);
    }
    
    public static (int y, int x)[] MoveAll(char[][] grid, IEnumerable<(int y, int x)> cells, (int dy, int dx) direction) =>
        cells.Select(c =>
                IsWall(grid, c.y + direction.dy, c.x + direction.dx)
                    ? c
                    : (c.y + direction.dy, c.x + direction.dx))
            .Distinct()
            .ToArray();
    
    public static string StateKey(IEnumerable<(int y, int x)> cells) =>
        string.Join(";", cells.Distinct().OrderBy(c => c.y).ThenBy(c => c.x).Select(c => $"{c.y},{c.x}"));
    
    public static bool IsWall(char[][] grid, int y, int x) =>
        y < 0 || y >= grid.Length || x < 0 || x >= grid[y].Length || grid[y][x] == '#';
    
    public static List<T> RebuildPath<T>(Dictionary<T, T> prev, T start, T end) where T : notnull
    {
        var path = new List<T>();
        var comparer = EqualityComparer<T>.Default;

        for (var step = end; !comparer.Equals(step, start); step = prev[step])
        {
            path.Add(step);
        }
        
        path.Add(start);
        path.Reverse();
        
        return path;
    }
    
    public static Dictionary<(int y, int x), (int y, int x)> BreadthFirstSearch(char[][] grid, (int y, int x) start)
    {
        var prev = new Dictionary<(int y, int x), (int y, int x)> { [start] = start };
        var queue = new Queue<(int y, int x)>();
        queue.Enqueue(start);
        
        while (queue.Count > 0)
        {
            var currentStep = queue.Dequeue();
            foreach (var (dy, dx) in Directions)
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
    
    public static List<(int y, int x)> FindAll(char[][] grid, char ch)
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
    
    public static List<(int y, int x)> RebuildPath(Dictionary<(int y, int x), (int y, int x)> prev,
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
}