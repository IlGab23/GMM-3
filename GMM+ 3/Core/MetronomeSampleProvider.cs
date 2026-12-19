using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Core
{
    using NAudio.Wave;

    namespace GMM__3.Core
    {
        internal class MetronomeSampleProvider : ISampleProvider
        {
            private readonly float[] _clickSamples;
            private double _bpm;
            private double _framesUntilNextBeat;
            private int _clickSampleIndex = -1;

            public WaveFormat WaveFormat { get; }

            public MetronomeSampleProvider(float[] clickSamples, WaveFormat waveFormat, double initialBpm)
            {
                _clickSamples = clickSamples;
                WaveFormat = waveFormat;
                _bpm = Math.Max(1, initialBpm);
                _framesUntilNextBeat = 0.0; // Il primo battito parte subito!
            }

            public void SetBpm(double bpm)
            {
                Volatile.Write(ref _bpm, Math.Max(1, bpm));
            }

            public int Read(float[] buffer, int offset, int count)
            {
                int channels = WaveFormat.Channels;
                double currentBpm = Volatile.Read(ref _bpm);
                double framesPerBeat = (WaveFormat.SampleRate * 60.0) / currentBpm;

                for (int n = 0; n + channels <= count; n += channels)
                {
                    if (_framesUntilNextBeat <= 0.0)
                    {
                        _clickSampleIndex = 0;
                        _framesUntilNextBeat += framesPerBeat;
                    }

                    if (_clickSampleIndex >= 0 && _clickSampleIndex + channels <= _clickSamples.Length)
                    {
                        for (int ch = 0; ch < channels; ch++)
                        {
                            buffer[offset + n + ch] = _clickSamples[_clickSampleIndex + ch];
                        }
                        _clickSampleIndex += channels;
                    }
                    else
                    {
                        _clickSampleIndex = -1;
                        for (int ch = 0; ch < channels; ch++)
                        {
                            buffer[offset + n + ch] = 0.0f;
                        }
                    }

                    _framesUntilNextBeat -= 1.0;
                }

                return count;
            }
        }
    }
}
