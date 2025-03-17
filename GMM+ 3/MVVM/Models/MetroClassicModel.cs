using GMM__3.Events;
using NAudio.Wave;
using System.Diagnostics;
using System.IO;

namespace GMM__3.MVVM.Models
{
    class MetroClassicModel
    {
        private int _bpm;
        private int _delay;
        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;
        private WaveFileReader _waveFileReader;
        private IWavePlayer _wavePlayer;

        private int _ticks;
        private PeriodicTimer _timer;
        private Stopwatch _stopwatch;

        public MetroClassicModel(BpmStore bpmStore, MetroStopFlag metroStopFlag)
        {
            //_audioFileReader = new AudioFileReader("Sounds/bep2.wav");
            MemoryStream AudioFile = new MemoryStream(Properties.Resources.bep2);
            _waveFileReader = new WaveFileReader(AudioFile);
            _wavePlayer = new WaveOutEvent()
            {
                DesiredLatency = 40
            };
            _wavePlayer.Init(_waveFileReader);
            _wavePlayer.Volume = 1f;
            _metroStopFlag = metroStopFlag;

            _bpmStore = bpmStore;


            _bpmStore.StartBPMChanged += OnStartBpmChanged;
            _metroStopFlag.stopFlag += OnStopCommandExecuted;
        }

        ~MetroClassicModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void OnStartBpmChanged(int obj)
        {
            _stopwatch = new Stopwatch();
            _bpm = obj;
            _delay = 60000 / _bpm;
            _timer = new PeriodicTimer(TimeSpan.FromMilliseconds(_delay));
            _stopwatch.Start();
            ExecuteTask();
            
            Debug.WriteLine($"Delay: {_delay}");
        }

        private async Task ExecuteTask()
        {
            while (await _timer.WaitForNextTickAsync())
            {
                await TickTask();
            }
        }

        private async Task TickTask()
        {
            _stopwatch.Stop();
            _wavePlayer.Stop();
            _waveFileReader.Position = 0;
            _wavePlayer.Play();
            Debug.WriteLine($"SP: {_stopwatch.ElapsedMilliseconds}");
            Debug.WriteLine(DateTime.Now.ToString("O"));
            _stopwatch.Restart();
        }

        private void OnStopCommandExecuted()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _stopwatch.Stop();
                _wavePlayer.Stop();
            }
        }

        public void Dispose()
        {
            _waveFileReader.Dispose();
            _wavePlayer.Dispose();
            _bpmStore.StartBPMChanged -= OnStartBpmChanged;
            _metroStopFlag.stopFlag -= OnStopCommandExecuted;
        }
    }
}
