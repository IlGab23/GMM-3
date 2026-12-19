using GMM__3.Events;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System.Diagnostics;
using System.Media;
using System.IO;
using System.Windows.Media;

namespace GMM__3.Core
{
    class AudioMaster
    {

        private WaveFileReader waveFileReader;
        private IWavePlayer? wavePlayer;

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
        }

        public void InitializeMetroAudioMaster(bool useEventSync, int? latencyBuffer, float volume)
        {
            if (latencyBuffer == null)
            {
                wavePlayer = new WasapiOut();
            }
            else
            {
                wavePlayer = new WasapiOut(AudioClientShareMode.Shared, useEventSync, (int)latencyBuffer); 
            }
            wavePlayer.Init(waveFileReader);
            wavePlayer.Volume = volume;
        }

        public void DestroyMetroBuffer()
        {
            if (wavePlayer != null)
            {
                wavePlayer.Dispose();
                wavePlayer = null;
            }
            Debug.WriteLine(wavePlayer == null ? "wavePlayer is null" : "wavePlayer is not null");
            waveFileReader.Position = 0; // Reset the position of the wave file reader to the beginning
        }

        public async Task PlayAudioMasterSound()
        {
            try
            {
                if (wavePlayer != null)
                {
                    wavePlayer?.Stop(); // Stop the player if it's currently playing
                    waveFileReader.Position = 0; // Reset the position of the wave file reader to the beginning
                    wavePlayer?.Play(); // Start playing the audio file
                }
            }
            catch(NullReferenceException)
            {
                Debug.WriteLine("[PlayAudioMasterSound]: Operation Cancelled");
            }
        }



    }
}
