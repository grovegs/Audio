namespace GroveGames.Audio.Tests;

public sealed class AudioRandomTests
{
    [Fact]
    public void Next_SameSeed_ReturnsTheSameSequence()
    {
        var first = new AudioRandom(5);
        var second = new AudioRandom(5);

        for (var i = 0; i < 50; i++)
        {
            Assert.Equal(first.Next(100), second.Next(100));
        }
    }

    [Fact]
    public void Next_SmallCount_ReturnsEveryIndexBelowIt()
    {
        var random = new AudioRandom(1);
        var seen = new HashSet<int>();

        for (var i = 0; i < 200; i++)
        {
            seen.Add(random.Next(3));
        }

        Assert.Equal([0, 1, 2], seen.Order());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Next_CountNotPositive_ThrowsArgumentOutOfRangeException(int count)
    {
        var random = new AudioRandom();

        Assert.Throws<ArgumentOutOfRangeException>(() => random.Next(count));
    }
}
