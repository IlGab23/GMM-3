using GMM__3.Enums;
using GMM__3.records;
using NAudio.Wave;

namespace GMM__3.Core
{
    internal class MetronomeSampleProvider : ISampleProvider
    {
        public event Action<int, int>? TickPlayed;

        private readonly float[] _normalSamples;
        private readonly float[] _accentSamples;
        private readonly float[] _subdivisionSamples;

        private float[]? _currentSamples;
        private RhythmPatternRecord _pattern;

        private double _bpm;
        private double _framesUntilNextTick;
        private int _clickSampleIndex = -1;

        private int _beatIndex = 0;
        private int _subIndex = 0;

        public WaveFormat WaveFormat { get; }

        public MetronomeSampleProvider(float[] normalSamples, float[] accentSamples, float[] subdivisionSamples, WaveFormat waveFormat, double initialBpm, RhythmPatternRecord pattern)
        {
            _normalSamples = normalSamples;
            _accentSamples = accentSamples;
            _subdivisionSamples = subdivisionSamples;
            WaveFormat = waveFormat;
            _bpm = Math.Max(1, initialBpm);
            _pattern = pattern;
            _framesUntilNextTick = 0.0; // Il primo battito parte subito!
        }

        public void SetBpm(double bpm)
        {
            Volatile.Write(ref _bpm, Math.Max(1, bpm));
        }

        public void SetPattern(RhythmPatternRecord pattern)
        {
            Volatile.Write(ref _pattern, pattern);
        }

        public int Read(float[] buffer, int offset, int count)
        {
            int channels = WaveFormat.Channels;
            double currentBpm = Volatile.Read(ref _bpm);
            RhythmPatternRecord pattern = Volatile.Read(ref _pattern);

            int beatCount = Math.Max(1, pattern.Beats.Length);
            int subCount = Math.Max(1, pattern.Subdivisions.Length);

            double framesPerBeat = (WaveFormat.SampleRate * 60.0) / currentBpm;
            double framesPerTick = framesPerBeat / subCount;

            for (int n = 0; n + channels <= count; n += channels)
            {
                if (_framesUntilNextTick <= 0.0)
                {
                    if (_beatIndex >= beatCount) _beatIndex = 0;
                    if (_subIndex >= subCount) _subIndex = 0;

                    BeatSoundTypeEnum soundType = (_subIndex == 0)
                        ? (beatCount == 1 ? BeatSoundTypeEnum.Normal : pattern.Beats[_beatIndex])
                        : pattern.Subdivisions[_subIndex];

                    _currentSamples = soundType switch
                    {
                        BeatSoundTypeEnum.Accent => _accentSamples,
                        BeatSoundTypeEnum.Normal => _normalSamples,
                        BeatSoundTypeEnum.Subdivision => _subdivisionSamples,
                        _ => null
                    };

                    _clickSampleIndex = _currentSamples != null ? 0 : -1;

                    TickPlayed?.Invoke(_beatIndex, _subIndex);

                    _subIndex++;
                    if (_subIndex >= subCount)
                    {
                        _subIndex = 0;
                        _beatIndex = (_beatIndex + 1) % beatCount;
                    }

                    _framesUntilNextTick += framesPerTick;
                }

                if (_currentSamples != null && _clickSampleIndex >= 0 && _clickSampleIndex + channels <= _currentSamples.Length)
                {
                    for (int ch = 0; ch < channels; ch++)
                    {
                        buffer[offset + n + ch] = _currentSamples[_clickSampleIndex + ch];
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

                _framesUntilNextTick -= 1.0;
            }

            return count;
        }
    }
}
