using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using GMM__3.MVVM.Models;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using GMM__3.records;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MetroPlusActiveViewModel : ViewModelBase
    {
        public event Action? PauseStateChanged;

        private int _bpmValue;
        private readonly MetroStopFlag _metroStopFlag;
        private MetroPlusModel _metroPlusModel;
        private readonly NavigationStore _navigationStore;
        private readonly SettingsStore _settingsStore;
        private readonly PresetStore _presetStore;
        private readonly BpmStore _bpmStore;
        private readonly AudioMaster _audioMaster;

        private readonly int _startBPM;
        private readonly int _stopBPM;
        private readonly int _startMinutes;
        private readonly int _startSeconds;
        public InputTimerViewModelComponent InputTimerViewModelComponent { get; set; }
        public RhythmPatternViewModelComponent RhythmPatternComponentViewModel { get; set; }
        public CronViewModelComponent CronComponentViewModel { get; set; }

        public int BpmValue
        {
            get { return _bpmValue; }
            set
            {
                _bpmValue = value;
                OnPropertyChanged();
            }
        }


        private string _timerText = string.Empty;

        public string TimerText
        {
            get { return _timerText; }
            set
            {
                _timerText = value;
                OnPropertyChanged();
            }
        }

        private double _timerOpacity;

        public double TimerOpacity
        {
            get { return _timerOpacity; }
            set
            {
                _timerOpacity = value;
                OnPropertyChanged();
            }
        }

        private bool _isPaused = false;

        public bool IsPaused
        {
            get { return _isPaused; }
            private set
            {
                _isPaused = value;
                PauseStateChanged?.Invoke();
            }
        }

        private bool _isRhythmHidden = false;
        public bool IsRhythmHidden
        {
            get { return _isRhythmHidden; }
            set
            {
                _isRhythmHidden = value;
                OnPropertyChanged();
            }
        }

        private Visibility _timerVisibility = Visibility.Visible;
        public Visibility TimerVisibility
        {
            get { return _timerVisibility; }
            set
            {
                _timerVisibility = value;
                OnPropertyChanged();
            }
        }


        public ICommand MetroResumeCommand { get; }
        public ICommand MetroPauseCommand { get; }
        public ICommand MetroStopCommand { get; }
        public ICommand ToggleRhythmVisibilityCommand { get; }

        public MetroPlusActiveViewModel(MetroStopFlag metroStopFlag, MetroPlusModel metroPlusModel, NavigationStore navigationStore, BpmStore bpmStore, AudioMaster audioMaster, SettingsStore settingsStore, PresetStore presetStore, RhythmPatternViewModelComponent rhythmPatternComponentViewModel)
        {
            _metroStopFlag = metroStopFlag;
            _metroPlusModel = metroPlusModel;
            _navigationStore = navigationStore;
            _bpmStore = bpmStore;
            _audioMaster = audioMaster;
            _settingsStore = settingsStore;
            _presetStore = presetStore;

            _startBPM = _metroPlusModel.StartBPM;
            _stopBPM = _metroPlusModel.StopBPM;
            _startMinutes = _metroPlusModel.MinutesInputValue;
            _startSeconds = _metroPlusModel.SecondsInputValue;

            BpmValue = _startBPM;

            RhythmPatternComponentViewModel = rhythmPatternComponentViewModel;

            InputTimerViewModelComponent = new InputTimerViewModelComponent(false, _startMinutes.ToString(), _startSeconds.ToString());
            CronComponentViewModel = new CronViewModelComponent();

            TimerVisibility = (_startMinutes == 0 && _startSeconds == 0) ? Visibility.Collapsed : Visibility.Visible;

            MetroResumeCommand = new MetroResumeCommand(this);
            MetroPauseCommand = new MetroPauseCommand(this);
            MetroStopCommand = new MetroStopCommand(_metroStopFlag);
            ToggleRhythmVisibilityCommand = new ToggleRhythmVisibilityCommand(ToggleRhythm);

            _metroPlusModel.OnSecondPassed += OnSecondPassed;
            _metroPlusModel.OnBPMChanged += OnBPMChanged;
            _metroStopFlag.stopFlag += OnStopCommandExecuted;
            _audioMaster.TickPlayed += OnAudioTickPlayed;

            RhythmPatternComponentViewModel.IsInteractive = false;
            CronComponentViewModel.Start();
        }

        ~MetroPlusActiveViewModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void OnStopCommandExecuted()
        {
            if (_settingsStore.PlusStopBehavior == Enums.PlusStopBehaviorEnum.KeepValues)
            {
                PresetPlusRecord plusPreset = new PresetPlusRecord("", 0, RhythmPatternComponentViewModel.BuildPattern(), _startBPM, _stopBPM, _startMinutes, _startSeconds);
                new NavigateCommand<MetroPlusViewModel>(_navigationStore, () => new MetroPlusViewModel(_bpmStore, _metroStopFlag, _audioMaster, _navigationStore, _settingsStore, _presetStore, RhythmPatternComponentViewModel, plusPreset)).Execute(null);
            }
            else
            {
                new NavigateCommand<MetroPlusViewModel>(_navigationStore, () => new MetroPlusViewModel(_bpmStore, _metroStopFlag, _audioMaster, _navigationStore, _settingsStore, _presetStore, null)).Execute(null);
            }
        }

        private void OnSecondPassed(int minutes, int seconds)
        {
            InputTimerViewModelComponent.InputMinutesText = minutes.ToString();
            InputTimerViewModelComponent.InputSecondsText = seconds.ToString();

            if (minutes == 0 && seconds == 0)
            {
                TimerVisibility = Visibility.Collapsed;
            }
        }

        private void OnAudioTickPlayed(int beatIndex, int subIndex)
        {
            Application.Current?.Dispatcher.BeginInvoke(() =>
            {
                if (_metroStopFlag.GetMetroRunningState())
                    RhythmPatternComponentViewModel.SetPlayingDot(beatIndex, subIndex);
            });
        }

        private void OnBPMChanged(int bpm)
        {
            BpmValue = bpm;
        }

        public void Pause()
        {
            _metroPlusModel.Pause();
            CronComponentViewModel.Stop();
            IsPaused = true;
        }

        public void Resume()
        {
            _metroPlusModel.Resume();
            CronComponentViewModel.Start();
            IsPaused = false;
        }

        public void ToggleRhythm()
        {
            IsRhythmHidden = !IsRhythmHidden;
            RhythmPatternComponentViewModel.RhythmPreviewVisibility = IsRhythmHidden ? Visibility.Hidden : Visibility.Visible;
        }

        public override void Dispose()
        {
            _metroPlusModel.OnSecondPassed -= OnSecondPassed;
            _metroPlusModel.OnBPMChanged -= OnBPMChanged;
            _metroStopFlag.stopFlag -= OnStopCommandExecuted;
            _audioMaster.TickPlayed -= OnAudioTickPlayed;

            (MetroPauseCommand as MetroPauseCommand)?.Dispose();
            (MetroResumeCommand as MetroResumeCommand)?.Dispose();

            _metroPlusModel.Dispose();
            _metroStopFlag.ChangeMetroRunningState(false);
            CronComponentViewModel?.Dispose();
            RhythmPatternComponentViewModel.RhythmPreviewVisibility = Visibility.Visible;
            RhythmPatternComponentViewModel.ClearPlayingDots();

            base.Dispose();

        }


    }
}
