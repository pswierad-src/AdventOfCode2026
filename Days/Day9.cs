using System.Text;

namespace AdventOfCode2026.Days;

public class Day9 : IDay
{
    private Dictionary<char, int> _baseCost = new()
    {
        {'.', 0},
        {'#', 0},
        {'|', 2},
        {'-', 3},
        {'F', 5},
        {'7', 7},
        {'L', 11},
        {'J', 13},
    };
    
    public void Part1(string path)
    {
        var lines = File.ReadAllLines(path);
        
        var grid = lines.Select(l => l.ToCharArray()).ToArray();

        var inProgress = true;

        while (inProgress)
        {
            inProgress = false;

            for (var y = 0; y < grid.Length; y++)
            {
                for (var x = 0; x < grid[0].Length; x++)
                {
                    if (grid[y][x] != '.') 
                        continue;
                    
                    var up = ParseValue(ConnectionUp(grid, y, x));
                    var down = ParseValue(ConnectionDown(grid, y, x));
                    var left = ParseValue(ConnectionLeft(grid, y, x));
                    var right = ParseValue(ConnectionRight(grid, y, x));
                    
                    if(up + down == "TT" || left + right == "FF")
                        grid[y][x] = '|';
                    if(left + right == "TT" || up + down == "FF")
                        grid[y][x] = '-';
                    if(right + down == "TT" || up + left == "FF")
                        grid[y][x] = 'F';
                    if(left + down == "TT" || right + up == "FF")
                        grid[y][x] = '7';
                    if(right + up == "TT" || down + left == "FF")
                        grid[y][x] = 'L';
                    if(left + up == "TT" || down + right == "FF")
                        grid[y][x] = 'J';
                        
                    if (grid[y][x] != '.')
                        inProgress = true;
                }
            }
        }

        long cost = 0;

        for (var y = 0; y < grid.Length; y++)
        {
            for (var x = 0; x < grid[0].Length; x++)
            {
                cost += _baseCost[grid[y][x]] * (1 + y + 1000 * x);
            }
        }

        Console.WriteLine("Grid:");
        PrintGrid(grid);
        Console.WriteLine();
        Console.WriteLine($"Total cost: {cost}");
        
    }

    public void Part2(string path)
    {
        
    }

    private static void PrintGrid(char[][] grid)
    {
        foreach (var row in grid)
        {
            Console.WriteLine(string.Join("",row));
        }
    }

    private static string ParseValue(bool? value)
    {
        return value switch
        {
            true => "T",
            false => "F",
            null => "?"
        };
    }

    private static bool? ConnectionUp(char[][] grid, int y, int x)
    {
        try
        {
            var up = grid[y - 1][x];

            if ("#-LJ".Contains(up))
                return false;
            if ("|F7".Contains(up))
                return true;
            
            return null;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static bool? ConnectionDown(char[][] grid, int y, int x)
    {
        try
        {
            var down = grid[y + 1][x];

            if ("#-F7".Contains(down))
                return false;
            
            if ("|LJ".Contains(down))
                return true;
            
            return null;
        }
        catch (Exception)
        {
            return false;
        }
    }
    
    private static bool? ConnectionLeft(char[][] grid, int y, int x)
    {
        try
        {
            var left = grid[y][x - 1];

            if ("#|7J".Contains(left))
                return false;
            
            if ("-FL".Contains(left))
                return true;
            
            return null;
        }
        catch (Exception)
        {
            return false;
        }
    }
    
    private static bool? ConnectionRight(char[][] grid, int y, int x)
    {
        try
        {
            var right = grid[y][x + 1];

            if ("#|FL".Contains(right))
                return false;
            
            if ("-7J".Contains(right))
                return true;
            
            return null;
        }
        catch (Exception)
        {
            return false;
        }
    }
}