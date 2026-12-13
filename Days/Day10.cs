using AdventOfCode2026.Utils;

namespace AdventOfCode2026.Days;

public class Day10 : IDay
{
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
        var grids = LoadGrids(path).Select(s 
            => s.Select(l => l.ToCharArray()).ToArray()).ToList();
        
        long result = 1;
        
        foreach (var grid in grids)
        {
            var paths = HandleSyncMaze(grid).Where(p => p.Steps is not null).ToList();

            var groupedPaths = paths.GroupBy(p => p.Start);

            var totalSteps = groupedPaths.Sum(groupedPath 
                => groupedPath.Min(p => p.Steps!.Count) - 1);
            
            result *= totalSteps / paths.Count;
        }
        
        Console.WriteLine($"Minimum instruction required P2 product: {result}");
    }

    private static List<Path> HandleSyncMaze(char[][] grid)
    {
        var robots = Maze.FindAll(grid, '@');

        var (previous, directions, goal) = Maze.SyncBreadthFirstSearch(
            grid,
            robots,
            cells => cells.All(c => grid[c.y][c.x] == 'S'));

        if (goal is null)
            return [];

        var moves = Maze.RebuildPath(previous, Maze.StateKey(robots), goal)
            .Skip(1)
            .Select(key => Maze.Directions[directions[key]])
            .ToList();

        var results = new List<Path>();

        foreach (var robot in robots)
        {
            var steps = new List<(int y, int x)> { robot };

            foreach (var move in moves)
                steps.Add(Maze.MoveAll(grid, [steps[^1]], move)[0]);

            results.Add(new Path(robot, steps[^1], steps));
        }

        return results;
    }

    private static List<Path> HandleMaze(char[][] grid)
    {
        var robots = Maze.FindAll(grid, '@');
        var ends =  Maze.FindAll(grid, 'S');
        var results = new List<Path>();

        foreach (var robot in robots)
        {
            var previous = Maze.BreadthFirstSearch(grid, robot);

            foreach (var end in ends)
            {
                results.Add(new Path(
                    robot,
                    end,
                    previous.ContainsKey(end) 
                        ? Maze.RebuildPath(previous, robot, end)
                        : null));
            }
        }

        return results;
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