using AdventOfCode2026.Helpers;

namespace AdventOfCode2026;

public class Day03
{
    private const char Tree = '#';
    public long Part1(string input)
    {
        return Solve(input, false);
    }

    public long Part2(string input)
    {
        return Solve(input, true);
    }

    private static long Solve(string input, bool isPartTwo)
    {
        var array = input.SplitToLines().Select(x => x.Select(c => c).ToArray()).ToArray();
        var length = array.GetLength(0);
        if (length != array[0].Length)
        {
            throw new ArgumentException("Verify parsing or input");
        }

        long counter = 0;
        for (var row = 0; row < length; row++)
        {
            for (var col = 0; col < length; col++)
            {
                if (array[row][col] == Tree)
                {
                    counter += VerifySquares(array, length, row, col);

                    if (isPartTwo)
                    {
                        counter += VerifyRotatedSquares(array, length, row, col);
                    }
                    
                }
                
            }            
        }
        
        return counter;
    }

    private static long VerifySquares(char[][] array, int length, int row, int col)
    {
        var counterForRow = 0;
        for (var r = row + 1; r < length; r++)
        {
            if (array[r][col] == Tree)
            {
                var distance = r - row;
                if (col + distance < length && array[row][col + distance] == Tree && array[row + distance][col + distance] == Tree)
                {
                    counterForRow++;
                }
            }
        }

        return counterForRow;
    }

    private static long VerifyRotatedSquares(char[][] array, int length, int row, int col)
    {
        //  . . . . . x . . . . .
        //  . . . . . . . . . . .
        //  . . . . . . . . x . . [r+2, c+3] foundPoint
        //  . . . x . . . . . . . [r+3, c-2] checkedPoint1
        //  . . . . . . . . . . . [r+5, c+1] checkedPoint2
        //  . . . . . . x . . . .
        //  . . . . . . . . . . .
        //  . . . . . . . . . . .
        
        var counter = 0;
        for (var r = row + 1; r < length; r++)
        {
            for (var c = col + 1; c < length; c++)
            {
                if (array[r][c] == Tree)
                {
                    var rDist = r - row;
                    var cDist = c - col;

                    var cpRow1 = row + cDist;
                    var cpCol1 = col - rDist;
                    var cpRow2 = cpRow1 + rDist;
                    var cpCol2 = cpCol1 + cDist;
                    if (cpRow1 >= length || cpCol1 >= length || cpRow2 >= length || cpCol2 >= length
                        || cpRow1 < 0 || cpCol1 < 0 || cpRow2 < 0 || cpCol2 < 0)
                    {
                        continue;
                    }

                    var checkedPoint1 = array[cpRow1][cpCol1];
                    var checkedPoint2 = array[cpRow2][cpCol2];
                    if (checkedPoint1 == Tree && checkedPoint2 == Tree)
                    {
                        counter++;
                    }
                }
            }
        }

        return counter;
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

    public const string Example2_1b = @".#...
....#
.....
#....
...#.";

    public const string Example2_1c = @"..#..
.....
#...#
.....
..#..";

    public const string Example2_1d = @"....#..
.......
#......
.......
......#
.......
..#....";

    public const string Example2_6a = @"#..#..#
.......
.......
#..#..#
.......
.......
#..#..#";

    public const string Example2_6b = @"..#....
....#..
.#....#
...#...
#....#.
..#....
....#..";

    public const string Example2_5 = @"#.###
.##.#
##.##
.#.#.
.##.#";

    public const string Example2_196 = @"#######
#######
#######
#######
#######
#######
#######";
    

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

    [Theory]
    [InlineData(nameof(Example1a), Example1a, 1)]
    [InlineData(nameof(Example2_1b), Example2_1b, 1)]
    [InlineData(nameof(Example2_1c), Example2_1c, 1)]
    [InlineData(nameof(Example2_1d), Example2_1d, 1)]
    [InlineData(nameof(Example2_6a), Example2_6a, 6)]
    [InlineData(nameof(Example2_6b), Example2_6b, 6)]
    [InlineData(nameof(Example2_5), Example2_5, 5)]
    [InlineData(nameof(Example2_196), Example2_196, 196)]
    public void Part2Example(string name, string input, long expected)
    {
        var result = new Day03().Part2(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Part2()
    {
        var result = new Day03().Part2(Read.Day(03));

        Assert.Equal(1115, result);
    }
}