using System.Collections;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day04
{
    private readonly char[] _colors = ['r', 'o', 'y', 'g', 'b', 'v'];
    private readonly char _blank = '?';
    
    public long Part1(string input)
    {
        var lines = input.SplitToLines();
        return lines.Select(SolveOne).Sum();
    }

    private long SolveOne(string input)
    {
        List<string> possibleInputs = new List<string>();
        if (!input.Contains(_blank))
        {
            possibleInputs.Add(input);
        }
        else
        {
            var queue = new Queue<string>();
            for (var index = 0; index < input.Length; index++)
            {
                if (index == 0)
                {
                    var first = input[index];
                    if (first != _blank)
                    {
                        queue.Enqueue(first.ToString());
                    }
                    else
                    {
                        foreach (var c in _colors)
                        {
                            queue.Enqueue(c.ToString());
                        }
                    }
                }
                else
                {
                    var newQueue = new Queue<string>();
                    while (queue.TryDequeue(out var element))
                    {
                        if (element.Length != index)
                        {
                            throw new InvalidOperationException("Check");
                        }

                        if (input[index] != _blank)
                        {
                            newQueue.Enqueue($"{element}{input[index]}");
                        }
                        else
                        {
                            foreach (var c in _colors)
                            {
                                newQueue.Enqueue($"{element}{c.ToString()}");
                            }
                        }
                    }

                    queue = newQueue;
                }
            }
            
            possibleInputs.AddRange(queue);
        }

        var result = possibleInputs.Select(CountInstructions).Min();
        return result;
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
        var code = CombineCode(input);

        // var instruction = new StringBuilder();
        for (var index = 0; index < code.Length; index++)
        {
            var instruction = new StringBuilder(code[0..(index + 1)]);
            var instructionRegex = $"^{instruction.ToString().Replace('?', '.')}$";

            var isInstructionCorrect = true;
            foreach (var chunk in code.Chunk(instruction.Length))
            {
                // fill instruction from chunk
                for (var i = 0; i < chunk.Length; i++)
                {
                    var c = chunk[i];
                    if (c != _blank && instruction[i] == _blank)
                    {
                        instruction[i] = c;
                        instructionRegex = $"^{instruction.ToString().Replace('?', '.')}$";
                    }
                    else if (c != _blank && c != instruction[i])
                    {
                        isInstructionCorrect = false;
                        break;
                    }
                }

                if (!isInstructionCorrect)
                {
                    break;
                }
                
                // fill chunk from instruction
                for (var i = 0; i < instruction.Length && i < chunk.Length; i++)
                {
                    if (chunk[i] == _blank && instruction[i] != _blank)
                    {
                        chunk[i] = instruction[i];
                    }
                }

                if(chunk.Length == instruction.Length)
                {
                    var text = string.Join("", chunk);
                    var match = Regex.IsMatch(text, instructionRegex);
                    if (!match)
                    {
                        isInstructionCorrect = false;
                        break;
                    }
                }
                if (chunk.Length < instruction.Length)
                {
                    var text = string.Join("", chunk);
                    var instructionPart = $"^{instruction.ToString()[0..chunk.Length].Replace("?", ".")}$";
                    isInstructionCorrect = Regex.IsMatch(text, instructionPart);
                    break;
                }
            }

            if (isInstructionCorrect)
            {
                return index + 1;
            }
        }
        
        return -1;
    }

    public string CombineCode(string input)
    {
        var singleCode = string.Join("", input.SplitToLines());
        return singleCode;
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
    
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    public void Part1Example(string input, int expected)
    {
        var result = new Day04().Part1(input);

        Assert.Equal(expected, result);
    }

    [Fact(Skip="Brute Force takes long time")]
    public void Part1()
    {
        var result = new Day04().Part1(Read.Day(04));

        Assert.Equal(8157, result);
    }
    
    public const string Example2 = @"rro??
?g
?g???
??r?????
??g?
??
yy?v?o
???v
b?g??
?y??v?or
????r?o
??
?????
?r??v?r";

    [Fact]
    public void Part2Combine()
    {
        var result = new Day04().CombineCode(Example2);
    
        Assert.Equal("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", result);
    }
    
    [Fact]
    public void Part2Example()
    {
        var result = new Day04().Part2(Example2);
    
        Assert.Equal(16, result);
    }

    [Fact]
    public void Part2()
    {
        var result = new Day04().Part2(Read.Day(04));

        Assert.Equal(1675, result);
    }
}