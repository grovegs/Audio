namespace GroveGames.Audio;

public sealed class AudioRandom : IAudioRandom
{
    private readonly Random _random;

    public AudioRandom()
    {
        _random = new Random();
    }

    public AudioRandom(int seed)
    {
        _random = new Random(seed);
    }

    public int Next(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        return _random.Next(count);
    }
}
