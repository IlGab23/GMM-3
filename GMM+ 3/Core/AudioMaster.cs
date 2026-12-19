using GMM__3.Core.GMM__3.Core;
using GMM__3.Events;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System.IO;

namespace GMM__3.Core
{
    class AudioMaster
    {
        private readonly SoundStore _soundStore;
        private float[]? _clickSamples;
        private WaveFormat? _waveFormat;
        private IWavePlayer? _wavePlayer;
        private MetronomeSampleProvider? _metronomeProvider;

        public AudioMaster(SoundStore soundStore)
        {
            _soundStore = soundStore;
            _soundStore.SoundChanged += OnSoundChanged;
        }

        private void OnSoundChanged(byte[] soundResource)
        {
            Stop();

            using var audioStream = new MemoryStream(soundResource);
            using var reader = new WaveFileReader(audioStream);
            ISampleProvider sampleProvider = reader.ToSampleProvider();

            _waveFormat = sampleProvider.WaveFormat;

            var samples = new List<float>();
            float[] readBuffer = new float[sampleProvider.WaveFormat.SampleRate * sampleProvider.WaveFormat.Channels];
            int samplesRead;
            while ((samplesRead = sampleProvider.Read(readBuffer, 0, readBuffer.Length)) > 0)
            {
                for (int i = 0; i < samplesRead; i++)
                {
                    samples.Add(readBuffer[i]);
                }
            }

            _clickSamples = samples.ToArray();
        }

        public void Start(double bpm, float volume = 1f)
        {
            if (_clickSamples == null || _waveFormat == null)
                return;

            Stop();

            _metronomeProvider = new MetronomeSampleProvider(_clickSamples, _waveFormat, bpm);
            _wavePlayer = new WasapiOut(AudioClientShareMode.Shared, false, 50);
            _wavePlayer.Init(_metronomeProvider);
            _wavePlayer.Volume = volume;
            _wavePlayer.Play();
        }

        public void SetBpm(double bpm)
        {
            _metronomeProvider?.SetBpm(bpm);
        }

        public void Stop()
        {
            if (_wavePlayer != null)
            {
                _wavePlayer.Stop();
                _wavePlayer.Dispose();
                _wavePlayer = null;
            }
            _metronomeProvider = null;
        }
    }
}