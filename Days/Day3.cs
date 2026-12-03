namespace AdventOfCode2026.Days;

public class Day3 : IDay
{
    public void Part1(string path)
    {
        var forest =  LoadForest(path);
        var totalSquares = 0;

        for (var y = 0; y < forest.Length; y++)
        {
            for (var x = 0; x < forest[0].Length; x++)
            {
                if (forest[y][x] != '#') 
                    continue;
                
                var squares = CheckSquares(y, x);
                totalSquares += squares;
            }
        }

        Console.WriteLine("Total squares: {0}", totalSquares);
        Console.Write(Environment.NewLine);
        
        return;
        
        int CheckSquares(int y, int x)
        {
            var squares = 0;
            var i = 1;
        
            while (true)
            {
                var vert = GetTree(y, x+i);
                var hor = GetTree(y+i, x);

                if (vert is null || hor is null)
                    break;

                if (vert == '#' && hor == '#')
                {
                    var corner = forest[y+i][x + i];

                    if (corner == '#')
                    {
                        squares++;
                    }
                }

                i++;
            }
        
            return squares;
        }
        
        char? GetTree(int y, int x)
        {
            if(y >= forest.Length || x >= forest[0].Length)
                return null;
        
            return forest[y][x]; 
        }
    }

    public void Part2(string path)
    {
        var forest =  LoadForest(path);
        var trees = new List<(int y, int x)>();

        for (var y = 0; y < forest.Length; y++)
        {
            for (var x = 0; x < forest[0].Length; x++)
            {
                if (forest[y][x] == '#')
                    trees.Add((y, x));
            }
        }

        var totalSquares = 0;

        for (var i = 0; i < trees.Count; i++)
        {
            var (firstCornerY, firstCornerX) = trees[i];

            for (var j = 0; j < trees.Count; j++)
            {
                if(i == j)
                    continue;
                
                var (secondCornerY, secondCornerX) = trees[j];

                var distanceY = secondCornerY - firstCornerY;
                var distanceX = secondCornerX - firstCornerX;

                var rotateY = distanceX;
                var rotateX = -distanceY;
                
                if(IsTree(secondCornerY+rotateY, secondCornerX+rotateX) 
                   && IsTree(firstCornerY+rotateY, firstCornerX+rotateX))
                    totalSquares++;

            }
        }

        Console.WriteLine("Total squares: {0}", totalSquares / 4);
        Console.Write(Environment.NewLine);
        
        return;
        
        bool IsTree(int y, int x)
        {
            return y >= 0 && y < forest.Length
                          && x >= 0 && x < forest[0].Length
                          && forest[y][x] == '#';
        }
    }

    private static char[][] LoadForest(string path)
        => File.ReadAllLines(path).Select(l => l.ToCharArray()).ToArray();
}
