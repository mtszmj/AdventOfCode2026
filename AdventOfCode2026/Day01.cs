using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day01
{
    public long Part1(string input)
    {
        return Solve(input, false);
    }

    public long Part2(string input)
    {
        return Solve(input, true);
    }

    private static long Solve(string input, bool ascending)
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

        var queryable = counter.AsEnumerable();
        queryable = ascending ? queryable.OrderBy(x => x.Value) : queryable.OrderByDescending(x => x.Value);
        var result = queryable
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
    
    [Fact]
    public void Part2Example()
    {
        var result = new Day01().Part2(Example);
        
        Assert.Equal(193050, result);
    }
    
    [Fact]
    public void Part2()
    {
        var result = new Day01().Part2(Read.Day(1));
        
        Assert.Equal(104035328L, result);
    }
}