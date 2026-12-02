using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day01
{
    public long Part1(string input)
    {
        var counter = new Dictionary<long, long>();
        foreach (var value in input.SplitToLines().Select(long.Parse))
        {
            if(counter.TryGetValue(value, out _))
            {
                counter[value]++;
            }
            else counter[value] = 1L;
        }

        var result = counter
            .OrderByDescending(v => v.Value)
            .Take(3)
            .Select(v => v.Key)
            .Aggregate(1L, (a, b) => a * b);
        return result;
    }
}

public class Day01Tests
{
    public string Example = @"57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76";
    
    [Fact]
    public void Part1Example()
    {
        var result = new Day01().Part1(Example);
        
        Assert.Equal(186276, result);
    }
    
    [Fact]
    public void Part1()
    {
        var result = new Day01().Part1(Read.Day(1));
        
        Assert.Equal(485695285L, result);
    }
}