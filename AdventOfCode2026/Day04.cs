using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day04
{
    public long Part1(string input)
    {
        return 0;
    }

    public long CountInstructions(string input)
    {
        for (var size = 1; size <= input.Length; size++)
        {
            var instruction = input[0..size];
            if (CheckInstruction(input, instruction))
            {
                return size;
            }
        }

        return -1;
    }

    private bool CheckInstruction(string input, string instruction)
    {
        foreach(var chunk in input.Chunk(instruction.Length))
        {
            if (chunk.Length == instruction.Length && !chunk.SequenceEqual(instruction))
            {
                return false;
            }
            else if (chunk.Length != instruction.Length) // last chunk
            {
                var instructionPart = instruction[0..chunk.Length];
                var correct = chunk.SequenceEqual(instructionPart);
                return correct;
            }
            // continue to next chunk
        }

        return true;
    }

    public long Part2(string input)
    {
        return 0;
    }
}

public class Day04Tests
{
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("vrv", 2)]
    [InlineData("ovyvoovy", 5)]
    [InlineData("bvbgbvbg", 4)]
    [InlineData("bbbbbbbb", 1)]
    [InlineData("rrr", 1)]
    public void Part1InstructionExample(string input, int expected)
    {
        var result = new Day04().CountInstructions(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Part1()
    {
        var result = new Day04().Part1(Read.Day(04));

        Assert.Equal(-1, result);
    }

    // [Fact]
    // public void Part2Example()
    // {
    //     var result = new Day04().Part2(Example);
    //
    //     Assert.Equal(-1, result);
    // }

    [Fact]
    public void Part2()
    {
        var result = new Day04().Part2(Read.Day(04));

        Assert.Equal(-1, result);
    }
}