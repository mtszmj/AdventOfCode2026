namespace AdventOfCode2026.Helpers;

public static class StringExtensions
{
    /// <summary>
    /// Split to array by new line
    /// </summary>
    public static string[] SplitToLines(this string text)
    {
        return text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    /// <summary>
    /// Split to array by separator (default ' ')
    /// </summary>
    public static IEnumerable<string[]> SplitLinesBy(this string text,  char separator = ' ')
    {
        return text.SplitToLines()
            .Select(line => line.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}

public class StringExtensionsTests
{
    [Fact]
    public void SplitToLinesTest()
    {
        var text = """
                   test 1
                   test2 3
                   """;

        var result = text.SplitToLines();
        Assert.Equal(2, result.Length);
        Assert.Equal("test 1", result[0]);
        Assert.Equal("test2 3", result[1]);
    }
    
    [Fact]
    public void SplitLinesByTest()
    {
        var text = """
                   test 1
                   test2 3
                   """;

        var result = text.SplitLinesBy(' ').ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal(2, result[0].Length);
        Assert.Equal(2, result[1].Length);
        
        Assert.Equal("test", result[0][0]);
        Assert.Equal("1", result[0][1]);
        
        Assert.Equal("test2", result[1][0]);
        Assert.Equal("3", result[1][1]);
    }
}