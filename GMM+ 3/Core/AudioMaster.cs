using GMM__3.Enums;
using GMM__3.Events;
using GMM__3.records;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System.Diagnostics;
using System.IO;

namespace GMM__3.Core
{
    class AudioMaster : IDisposable
    {
        public event Action<int, int>? TickPlayed;

        private readonly SoundStore _soundStore;
        private float[]? _clickSamples;
        private float[]? _accentSamples;
        private float[]? _subdivisionSamples;
        private WaveFormat? _waveFormat;
        private IWavePlayer? _wavePlayer;
        private MMDevice? _activeDevice;
        private VolumeSampleProvider? _volumeProvider;
        private MetronomeSampleProvider? _metronomeProvider;
        private OneShotSampleProvider? _oneShotProvider;

        public string? AudioDeviceId { get; set; }

        private float _volume = 1f;

        public float Volume
        {
            get { return _volume; }
            set
            {
                _volume = Math.Clamp(value / 100f, 0f, 1f);
                if (_volumeProvider != null)
                    _volumeProvider.Volume = _volume;
            }
        }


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

            int channels = _waveFormat.Channels;
            _accentSamples = PitchShift(_clickSamples, channels, pitchRatio: 1.45f, gain: 1.0f);
            _subdivisionSamples = PitchShift(_clickSamples, channels, pitchRatio: 0.75f, gain: 0.65f);
        }

        private static float[]? PitchShift(float[] source, int channels, float pitchRatio, float gain)
        {
            int sourceFrames = source.Length / channels;
            int newFrames = Math.Max(1, (int)(sourceFrames / pitchRatio));

            float[] result = new float[newFrames * channels];

            for (int f = 0; f < newFrames; f++)
            {
                double srcPos = f * pitchRatio;
                int idx0 = (int)srcPos;
                int idx1 = Math.Min(idx0 + 1, sourceFrames - 1);

                float frac = (float)(srcPos - idx0);

                for (int ch = 0; ch < channels; ch++)
                {
                    float s0 = source[idx0 * channels + ch];
                    float s1 = source[idx1 * channels + ch];

                    result[f * channels + ch] = (s0 + (s1 - s0) * frac) * gain;
                }
            }

            return result;
        }

        public void Start(double bpm, RhythmPatternRecord? pattern = null)
        {
            if (_clickSamples == null || _accentSamples == null || _subdivisionSamples == null || _waveFormat == null)
                return;

            Stop();

            pattern ??= new RhythmPatternRecord(
                new[] { BeatSoundTypeEnum.Normal },
                new[] { BeatSoundTypeEnum.Subdivision }
            );

            try
            {
                _metronomeProvider = new MetronomeSampleProvider(_clickSamples, _accentSamples, _subdivisionSamples, _waveFormat, bpm, pattern);
                _metronomeProvider.TickPlayed += OnMetronomeTickPlayed;
                _volumeProvider = new VolumeSampleProvider(_metronomeProvider) { Volume = _volume };
                _wavePlayer = CreateWavePlayer();
                _wavePlayer.Init(_volumeProvider);
                _wavePlayer.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AudioMaster] Errore avvio metronomo: {ex.Message}");
                Stop();
            }
        }

        private void OnMetronomeTickPlayed(int beatIndex, int subIndex)
        {
            TickPlayed?.Invoke(beatIndex, subIndex);
        }

        public void SetBpm(double bpm)
        {
            _metronomeProvider?.SetBpm(bpm);
        }

        public void PlayOneShot()
        {
            if (_clickSamples == null || _waveFormat == null)
                return;

            Stop();

            try
            {
                _oneShotProvider = new OneShotSampleProvider(_clickSamples, _waveFormat);
                _volumeProvider = new VolumeSampleProvider(_oneShotProvider) { Volume = _volume };
                var player = CreateWavePlayer();
                _wavePlayer = player;

                player.PlaybackStopped += (s, e) =>
                {
                    if (ReferenceEquals(_wavePlayer, player))
                    {
                        Stop();
                    }
                };

                player.Init(_volumeProvider);
                player.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AudioMaster] Errore PlayOneShot: {ex.Message}");
                Stop();
            }
        }

        public List<AudioDeviceItemRecord> GetOutputDevices()
        {
            var devices = new List<AudioDeviceItemRecord>
            {
                new AudioDeviceItemRecord(null, Loc.Get("Settings_Audio_WindowsDefault"))
            };

            using var enumerator = new MMDeviceEnumerator();
            foreach (var device in enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
            {
                devices.Add(new AudioDeviceItemRecord(device.ID, device.FriendlyName));
                device.Dispose();
            }

            return devices;
        }

        private WasapiOut CreateWavePlayer()
        {
            if (!string.IsNullOrWhiteSpace(AudioDeviceId))
            {
                try
                {
                    using var enumerator = new MMDeviceEnumerator();
                    var device = enumerator.GetDevice(AudioDeviceId);

                    if (device.State == DeviceState.Active)
                    {
                        try
                        {
                            var player = new WasapiOut(device, AudioClientShareMode.Shared, false, 50);
                            _activeDevice = device;
                            return player;
                        }
                        catch
                        {
                            device.Dispose();
                            throw;
                        }
                    }

                    device.Dispose();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[AudioMaster] Device non disponibile, fallback su Windows default: {ex.Message}");
                }
            }

            return new WasapiOut(AudioClientShareMode.Shared, false, 50);
        }

        public void Stop()
        {
            var player = _wavePlayer;
            _wavePlayer = null;

            var device = _activeDevice;
            _activeDevice = null;

            if (_metronomeProvider != null)
                _metronomeProvider.TickPlayed -= OnMetronomeTickPlayed;

            _metronomeProvider = null;
            _oneShotProvider = null;
            _volumeProvider = null;

            if (player != null)
            {
                try { player.Stop(); } catch (Exception ex) { Debug.WriteLine($"[AudioMaster] Stop error: {ex.Message}"); }
                try { player.Dispose(); } catch (Exception ex) { Debug.WriteLine($"[AudioMaster] Dispose player error: {ex.Message}"); }
            }

            if (device != null)
            {
                try { device.Dispose(); } catch (Exception ex) { Debug.WriteLine($"[AudioMaster] Dispose device error: {ex.Message}"); }
            }
        }

        public void Dispose()
        {
            _soundStore.SoundChanged -= OnSoundChanged;
            Stop();
        }
    }
}