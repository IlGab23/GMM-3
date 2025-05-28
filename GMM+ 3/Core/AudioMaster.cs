using GMM__3.Events;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Core
{
    class AudioMaster
    {

        public WaveFileReader waveFileReader;
        public IWavePlayer wavePlayer;
        MemoryStream AudioFile;

        private readonly SoundStore _soundStore;

        public AudioMaster(SoundStore soundStore) 
        {
            // Initialize audio system or any audio-related components here
            // This could include setting up audio devices, loading sound files, etc.

            _soundStore = soundStore;

            _soundStore.SoundChanged += onSoundChanged;

        }

        public void onSoundChanged(byte[] soundResource)
        {
            if (AudioFile != null)
            {
                AudioFile.Dispose();
                Debug.WriteLine("AudioFile disposed");
            }
            if (wavePlayer != null)
            {
                wavePlayer.Dispose();
                Debug.WriteLine("wavePlayer disposed");
            }
            if (waveFileReader != null)
            {
                waveFileReader.Dispose();
                Debug.WriteLine("waveFileReader disposed");
            }
            AudioFile = new MemoryStream(soundResource);
            waveFileReader = new WaveFileReader(AudioFile);
            wavePlayer = new WaveOutEvent()
            {
                DesiredLatency = 40
            };
            wavePlayer.Init(waveFileReader);
            wavePlayer.Volume = 1f;
        }

    }
}
