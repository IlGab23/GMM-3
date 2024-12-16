using GMM__3.Events;
using NAudio.Wave;
using System.Diagnostics;

namespace GMM__3.MVVM.Models
{
    class MetroClassicModel
    {
        private int _bpm;
        private int _delay;
        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;
        private AudioFileReader _audioFileReader;
        private IWavePlayer _wavePlayer;
        private int _ticks;
        private Timer _timer;
        private Stopwatch _stopwatch;

        public MetroClassicModel(BpmStore bpmStore, MetroStopFlag metroStopFlag)
        {
            _audioFileReader = new AudioFileReader("Sounds/bep2.mp3");
            _wavePlayer = new WaveOutEvent();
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
            _wavePlayer.Init(_audioFileReader);
            _stopwatch = new Stopwatch();
            _bpm = obj;
            _delay = 60000 / _bpm;
            _stopwatch.Start();
            _timer = new Timer(Tick, null, 0, _delay);
            Debug.WriteLine($"Delay: {_delay}");
        }

        private void OnStopCommandExecuted()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _stopwatch.Stop();
            }
        }

        private void Tick(object state)
        {
            _stopwatch.Stop();
            _audioFileReader.Position = 0;
            _wavePlayer.Play();
            Debug.WriteLine($"SP: {_stopwatch.ElapsedMilliseconds}");
            _stopwatch.Restart();
        }

        public void Dispose()
        {
            _audioFileReader.Dispose();
            _wavePlayer.Dispose();
            _bpmStore.StartBPMChanged -= OnStartBpmChanged;
            _metroStopFlag.stopFlag -= OnStopCommandExecuted;
        }
    }
}
