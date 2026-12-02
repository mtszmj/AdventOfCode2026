using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day02
{
    private char StartingPosition = 'r';
    private Dictionary<char, int> Indexes = new()
    {
        ['r'] = 0, ['o'] = 1, ['y'] = 2, ['g'] = 3, ['b'] = 4, ['v'] = 5
    };
    
    public long Part1(string input)
    {
        var count = Indexes.Count;
        long distance = 0;
        var previousIndex = Indexes[StartingPosition];
        foreach (var position in input)
        {
            var index = Indexes[position];
            if (index == previousIndex)
            {
                distance += count;
            }
            else if (index > previousIndex)
            {
                distance += index - previousIndex;
            }
            else
            {
                distance += count - previousIndex + index;
            }

            previousIndex = index;
        }
        return distance;
    }

    public long Part2(string input)
    {
        return 0;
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

        Assert.Equal(-1, result);
    }

    [Theory]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Part2Example(string program, long expectedDistance)
    {
        var result = new Day02().Part2(program);

        Assert.Equal(expectedDistance, result);
    }

    [Fact]
    public void Part2()
    {
        var result = new Day02().Part2(Read.Day(02));

        Assert.Equal(-1, result);
    }
}