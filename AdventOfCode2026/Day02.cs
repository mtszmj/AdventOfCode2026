using System.Diagnostics;
using System.Text;
using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day02
{
    private char StartingPosition = 'r';
    private Dictionary<char, int> Indexes = new()
    {
        ['r'] = 0, ['o'] = 1, ['y'] = 2, ['g'] = 3, ['b'] = 4, ['v'] = 5
    };

    private int IndexesCount => Indexes.Count;
    
    public long Part1(string input)
    {
        return Solve(input);
    }

    public long Part2(string input)
    {
        var program = Rearrange(input);
        return Solve(program);
    }

    private long Solve(string input)
    {
        long distance = 0;
        var previousIndex = Indexes[StartingPosition];
        foreach (var position in input)
        {
            var index = Indexes[position];
            if (index == previousIndex)
            {
                distance += IndexesCount;
            }
            else if (index > previousIndex)
            {
                distance += index - previousIndex;
            }
            else
            {
                distance += IndexesCount - previousIndex + index;
            }

            previousIndex = index;
        }
        return distance;
    }

    private string Rearrange(string input)
    {
        var programElements = input
            .GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        var program = new StringBuilder();
        // first 'r'
        if(programElements.TryGetValue(StartingPosition, out var count))
        {
            program.Append(StartingPosition, count);
        }

        foreach (var position in Indexes
                     .Where(x => x.Key != StartingPosition)
                     .OrderByDescending(x => x.Value)
                     .Select(x => x.Key))
        {
            if(programElements.TryGetValue(position, out count))
            {
                program.Append(position, count);
            }
        }

        var line = program.ToString();
        Debug.Assert(line.Length == input.Length);

        return line;
    }
}

public class Day02Tests
{
    public string Example01 = @"";

    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Part1Example(string program, long expectedDistance)
    {
        var result = new Day02().Part1(program);

        Assert.Equal(expectedDistance, result);
    }

    [Fact]
    public void Part1()
    {
        var result = new Day02().Part1(Read.Day(02));

        Assert.Equal(3505, result);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Part2Example(string program, long expectedDistance)
    {
        var result = new Day02().Part2(program);

        Assert.Equal(expectedDistance, result);
    }

    [Fact]
    public void Part2()
    {
        var result = new Day02().Part2(Read.Day(02));

        Assert.Equal(5869, result);
    }
}