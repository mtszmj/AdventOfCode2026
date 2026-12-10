using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day03
{
    private const char Tree = '#';
    public long Part1(string input)
    {
        var array = input.SplitToLines().Select(x => x.Select(c => c).ToArray()).ToArray();
        var length = array.GetLength(0);
        if (length != array[0].Length)
        {
            throw new ArgumentException("Verify parsing or input");
        }

        var output = new char[length, length];
        for (var i = 0; i < length; i++)
        {
            for (var j = 0; j < length; j++)
            {
                output[i, j] = '.';
            }
        }

        long counter = 0;
        for (var row = 0; row < length; row++)
        {
            for (var col = 0; col < length; col++)
            {
                if (array[row][col] == Tree)
                {
                    for (var r = row + 1; r < length; r++)
                    {
                        if (array[r][col] == Tree)
                        {
                            var distance = r - row;
                            if (col + distance < length && array[row][col + distance] == Tree && array[row + distance][col + distance] == Tree)
                            {
                                counter++;
                                output[row, col] = Tree;
                                output[row + distance,col] = Tree;
                                output[row,col+distance] = Tree;
                                output[row + distance,col + distance] = Tree;
                            }
                        }
                    }
                }
            }            
        }

        for (var i = 0; i < length; i++)
        {
            for (var j = 0; j < length; j++)
            {
                Console.Write(output[i, j]);
            }
            Console.WriteLine();
        }
        
        return counter;
    }

    public long Part2(string input)
    {
        return 0;
    }
}

public class Day03Tests
{
    public const string Example1a = @"#...#
.....
.....
.....
#...#";
    
    public const string Example1b = @".#..#
.....
.....
.#..#
.....";
    
    public const string Example1c = @".....
.....
.##..
.##..
.....";
    
    public const string Example1d = @"#.###
.##.#
##.##
.#.#.
.##.#";
    
    public const string Example2a = @"#...#
.....
..#.#
.....
#.#.#";


    public const string Example2b = @"#...#
.....
..#.#
.....
#.#.#";

    public const string Example2c = @"#...#..
.......
..#...#
.......
#...#..
.......
..#...#";
    
    public const string Example2d = @".##..
.##.#
.....
#.##.
..##.";
    
    public const string Example5 = @"#.#.#
.....
#.#.#
.....
#.#.#";
    
    public const string Example30 = @"#####
#####
#####
#####
#####";

    [Theory]
    [InlineData(nameof(Example1a), Example1a, 1)]
    [InlineData(nameof(Example1b), Example1b, 1)]
    [InlineData(nameof(Example1c), Example1c, 1)]
    [InlineData(nameof(Example1d), Example1d, 1)]
    [InlineData(nameof(Example2a), Example2a, 2)]
    [InlineData(nameof(Example2b), Example2b, 2)]
    [InlineData(nameof(Example2c), Example2c, 2)]
    [InlineData(nameof(Example2d), Example2d, 2)]
    [InlineData(nameof(Example5), Example5, 5)]
    [InlineData(nameof(Example30), Example30, 30)]
    public void Part1Example(string name, string input, long expected)
    {
        var result = new Day03().Part1(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Part1()
    {
        var result = new Day03().Part1(Read.Day(03));

        Assert.Equal(290, result);
    }

    [Fact]
    public void Part2Example()
    {
        var result = new Day03().Part2(Example1a);

        Assert.Equal(-1, result);
    }

    [Fact]
    public void Part2()
    {
        var result = new Day03().Part2(Read.Day(03));

        Assert.Equal(-1, result);
    }
}