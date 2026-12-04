namespace AdventOfCode2026.Days;

public class Day4 : IDay
{
    public void Part1(string path)
    {
        var barcodes = File.ReadAllLines(path);

        var shortestPaths = barcodes.Select(ShortestPattern).ToList();

        Console.WriteLine($"Total instructions required: {shortestPaths.Select(sp => sp.Length).Sum()}");
    }

    public void Part2(string path)
    {
        var barcode = File.ReadAllText(path).Replace(Environment.NewLine, "");
        
        var shortestPath = ShortestPattern(barcode);

        Console.WriteLine($"Shortest instruction for long ass barcode: {shortestPath.Length}");
    }
    
    string ShortestPattern(string barcode)
    {
        for (var i = 1; i < barcode.Length; i++)
        {
            var patterns = new string[i];

            var letters = barcode.ToCharArray();

            var patternNumber = 0;
                
            foreach (var letter in letters)
            {
                patterns[patternNumber] += letter;
                patternNumber++;
                    
                if(patternNumber == patterns.Length)
                    patternNumber = 0;
            }

            var allPatternsMatched = true;
            var shortestPattern = "";

            foreach (var pattern in patterns)
            {
                var distinctLetters = pattern.Replace("?", "").ToCharArray().Distinct().ToList();

                if (distinctLetters.Count > 1)
                    allPatternsMatched = false;

                if (distinctLetters.Count == 0)
                {
                    shortestPattern += "?";
                }
                else
                {
                    shortestPattern += distinctLetters.First();
                }
            }

            if(!string.IsNullOrEmpty(shortestPattern) && allPatternsMatched)
                return shortestPattern;
        }

        return barcode;
    }
}
