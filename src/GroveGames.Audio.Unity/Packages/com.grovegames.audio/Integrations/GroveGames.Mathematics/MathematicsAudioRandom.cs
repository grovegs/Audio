using GroveGames.Mathematics;

namespace GroveGames.Audio.Unity
{
    public sealed class MathematicsAudioRandom : IAudioRandom
    {
        private readonly IRandomNumberGenerator _random;

        public MathematicsAudioRandom(IRandomNumberGenerator random)
        {
            _random = random;
        }

        public int Next(int count)
        {
            return _random.NextInt(count - 1);
        }
    }
}
