using NAudio.Wave;

namespace GMM__3.Core
{
    internal class OneShotSampleProvider : ISampleProvider
    {
        private readonly float[] _samples;
        private int _position = 0;

        public WaveFormat WaveFormat { get; }

        public OneShotSampleProvider(float[] samples, WaveFormat waveFormat)
        {
            _samples = samples;
            WaveFormat = waveFormat;
        }

        public int Read(float[] buffer, int offset, int count)
        {
            int available = _samples.Length - _position;
            int toCopy = Math.Min(available, count);

            if (toCopy > 0)
            {
                for (int i = 0; i < toCopy; i++)
                {
                    buffer[offset + i] = _samples[_position + i];
                }
                _position += toCopy;
            }

            return toCopy;
        }
    }
}
