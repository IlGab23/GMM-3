using GMM__3.Core;
using GMM__3.Events;
using NAudio.Wave;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace GMM__3.MVVM.Models
{
    class MetroClassicModel
    {
        private int _bpm;
        private long _delay;
        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;
        private AudioMaster _audioMaster;

        private int _ticks;
        private PeriodicTimer _timer;
        private Stopwatch _stopwatch;
        private CancellationTokenSource _cts;

        public MetroClassicModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster)
        {
            _metroStopFlag = metroStopFlag;

            _bpmStore = bpmStore;

            _audioMaster = audioMaster;


            _bpmStore.StartBPMChanged += OnStartBpmChanged;
            _metroStopFlag.stopFlag += OnStopCommandExecuted;
        }

        ~MetroClassicModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void OnStartBpmChanged(int obj)
        {
            _cts?.Cancel(); // Cancella eventuali timer precedenti
            _cts = new CancellationTokenSource();

            _stopwatch = new Stopwatch();
            _bpm = obj;
            _delay = 60000 / _bpm;
            _timer = new PeriodicTimer(TimeSpan.FromMilliseconds(_delay));

            Debug.WriteLine($"[OnStartBpmChanged] Thread: {Thread.CurrentThread.ManagedThreadId}");
            _audioMaster.InitializeMetroAudioMaster(true, 10, 1f); //CONTROLLARE IL FUNZIONAMENTO!!!!!!!!
            Task.Run(() => ExecuteTask(_cts.Token)); // task in background
            Debug.WriteLine($"Tick Delay: {_delay}");
        }

        private async Task ExecuteTask(CancellationToken token)
        {
            int y = _bpm * 10;
            _stopwatch.Start();
            try
            {
                while (await _timer.WaitForNextTickAsync(token))
                {
                    Debug.WriteLine($"yyy: {y}");
                    Debug.WriteLine($"[ExecuteTask] Thread: {Thread.CurrentThread.ManagedThreadId}");
                    if (!_cts.IsCancellationRequested)
                    {
                        await _audioMaster.PlayAudioMasterSound(); // Esegui il task qui    
                    }
                    y--;
                    if (y == 0)
                    {
                        _cts?.Cancel();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Debug.WriteLine("Timer cancelled.");
            }
            _stopwatch.Stop();
            Debug.WriteLine($"[ExecuteTask] Elapsed Time: {_stopwatch.ElapsedMilliseconds} ms; {_stopwatch.ElapsedMilliseconds / 1000} s; {(_stopwatch.ElapsedMilliseconds / 1000) / 60 } m");
        }

        //private async Task TickTask()
        //{
        //    _stopwatch.Stop();
        //    _audioMaster.wavePlayer.Stop();
        //    _audioMaster.waveFileReader.Position = 0;
        //    _audioMaster.wavePlayer.Play();

        //    Debug.WriteLine($"SP: {_stopwatch.ElapsedMilliseconds}");
        //    Debug.WriteLine(DateTime.Now.ToString("O"));
        //    _stopwatch.Restart();
        //}

        private void OnStopCommandExecuted()
        {
            _cts?.Cancel();
            _timer?.Dispose();
            _stopwatch?.Stop();
            _audioMaster.DestroyMetroBuffer();
        }

        public void Dispose()
        {
            _bpmStore.StartBPMChanged -= OnStartBpmChanged;
            _metroStopFlag.stopFlag -= OnStopCommandExecuted;
            _cts?.Cancel();
            _timer?.Dispose();
            _stopwatch?.Stop();
            _audioMaster.DestroyMetroBuffer();
            _audioMaster = null;
        }
    }
}
