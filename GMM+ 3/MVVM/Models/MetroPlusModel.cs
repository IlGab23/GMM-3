using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.Models
{
    class MetroPlusModel
    {
        public event Action<int, int> OnSecondPassed;
        public event Action<int> OnBPMChanged;

        private AudioMaster _audioMaster;
        private readonly MetroStopFlag _metroStopFlag;

        private PeriodicTimer _displayTimer;
        private PeriodicTimer _incrementBPMTimer;
        private PeriodicTimer _soundTimer;

        private CancellationTokenSource _displayCts;
        private CancellationTokenSource _incrementBPMCts;
        private CancellationTokenSource _soundCts;

        private int _remainingMinutes, _remainingSeconds, _actualBPM;

        private int _startBPM;
        public int StartBPM
        {
            get { return _startBPM; }
            set { _startBPM = value; }
        }

        private int _stopBPM;
        public int StopBPM
        {
            get { return _stopBPM; }
            set { _stopBPM = value; }
        }

        private int _minutesInputValue;
        public int MinutesInputValue
        {
            get { return _minutesInputValue; }
            set { _minutesInputValue = value; }
        }

        private int _secondsInputValue;
        public int SecondsInputValue
        {
            get { return _secondsInputValue; }
            set { _secondsInputValue = value; }
        }

        private readonly BpmStore _bpmStore;

        public MetroPlusModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster)
        {
            _bpmStore = bpmStore;
            _metroStopFlag = metroStopFlag;
            _audioMaster = audioMaster;

            _bpmStore.StartStopBPMChanged += OnBpmListChanged;
            _metroStopFlag.stopFlag += OnStopCommandExecuted;
            _metroStopFlag.IsMetroStateChanged += OnMetroStart;
        }

        ~MetroPlusModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void OnMetroStart(bool isMetroRunning)
        {
            if (isMetroRunning)
            {
                _remainingMinutes = _minutesInputValue;
                _remainingSeconds = _secondsInputValue;
                _actualBPM = _startBPM;

                int timerInSeconds = (_remainingMinutes * 60) + _remainingSeconds;
                int incrementDelay = (timerInSeconds * 1000) / (_stopBPM - _startBPM);
                int delay = 60000 / _actualBPM;

                _displayTimer = new PeriodicTimer(TimeSpan.FromMilliseconds(1000));
                _incrementBPMTimer = new PeriodicTimer(TimeSpan.FromMilliseconds(incrementDelay));
                _soundTimer = new PeriodicTimer(TimeSpan.FromMilliseconds(delay));


                _displayCts = new CancellationTokenSource();
                _incrementBPMCts = new CancellationTokenSource();

                _soundCts = new CancellationTokenSource();

                ExecuteDisplayTimer(_displayCts.Token);
                ExecuteIncrementBPMTimer(_incrementBPMCts.Token);
                _audioMaster.InitializeMetroAudioMaster(true, 10, 1f);
                ExecuteSoundTimer(_soundCts.Token);
            }
        }

        private async Task ExecuteDisplayTimer(CancellationToken token)
        {
            try
            {
                while (await _displayTimer.WaitForNextTickAsync(token))
                {
                    await DisplayTimerTask();
                }
            }
            catch (OperationCanceledException) { }
        }

        private async Task ExecuteIncrementBPMTimer(CancellationToken token)
        {
            try
            {
                while (await _incrementBPMTimer.WaitForNextTickAsync(token))
                {
                    await IncrementBPMTask();
                }
            }
            catch (OperationCanceledException) { }
        }

        public async Task DisplayTimerTask()
        {
            if (_remainingSeconds == 0)
            {
                _remainingMinutes--;
                _remainingSeconds = 59;
            }
            else
            {
                _remainingSeconds--;
            }
            OnSecondPassed?.Invoke(_remainingMinutes, _remainingSeconds);

            if (_remainingMinutes == 0 && _remainingSeconds == 0)
            {
                _displayTimer?.Dispose();
                _displayCts?.Cancel();
            }
        }

        private async Task IncrementBPMTask()
        {
            if (_actualBPM < _stopBPM)
            {
                _actualBPM++;
                OnBPMChanged?.Invoke(_actualBPM);
            }
            else
            {
                _incrementBPMTimer.Dispose();
                _incrementBPMCts?.Cancel();
            }
        }

        private async Task ExecuteSoundTimer(CancellationToken token)
        {
            try
            {
                do
                {
                    double delay = 60000 / _actualBPM;
                    await _audioMaster.PlayAudioMasterSound();
                    _soundTimer.Period = TimeSpan.FromMilliseconds(delay);
                }
                while (await _soundTimer.WaitForNextTickAsync(_soundCts.Token));

            }
            catch (OperationCanceledException e)
            {
                Debug.WriteLine(e.Message);
            }
        }

        private void OnStopCommandExecuted()
        {
            _displayCts?.Cancel();
            _incrementBPMCts?.Cancel();
            _soundCts?.Cancel();
            _displayTimer?.Dispose();
            _incrementBPMTimer?.Dispose();
            _soundTimer?.Dispose();
        }

        private void OnBpmListChanged(List<int> list)
        {
            _startBPM = list[0];
            _stopBPM = list[1];
        }

        public void Dispose()
        {
            _displayCts?.Cancel();
            _incrementBPMCts?.Cancel();
            _soundCts?.Cancel();
            _displayTimer?.Dispose();
            _incrementBPMTimer?.Dispose();
            _soundTimer?.Dispose();

            _bpmStore.StartStopBPMChanged -= OnBpmListChanged;
            _metroStopFlag.stopFlag -= OnStopCommandExecuted;
            _metroStopFlag.IsMetroStateChanged -= OnMetroStart;

            _audioMaster = null;
            OnSecondPassed = null;
            OnBPMChanged = null;
        }
        
    }
}
