namespace AdventOfCode2026.Helpers;

public static class Read
{
    public static string Day(uint day)
    {
        return File.ReadAllText($"Data/day{day:D2}.txt");
    }
}

public class ReadTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    public void Day(uint day)
    {
        Assert.NotNull(Read.Day(day));
    }

    [Fact]
    public void Day100Fails()
    {
        Assert.Throws<FileNotFoundException>(() => Read.Day(100));
    }
}