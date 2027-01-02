using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Enums;
using GMM__3.Events;
using GMM__3.MVVM.Models;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using GMM__3.records;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MetroPlusViewModel : ViewModelBase
    {
        private readonly BpmStore _bpmStore;
        private MetroPlusModel _metroPlusModel;
        private readonly MetroStopFlag _metroStopFlag;
        private readonly NavigationStore _navigationStore;
        private readonly SettingsStore _settingsStore;
        private readonly PresetStore _presetStore;
        private readonly AudioMaster _audioMaster;
        public InputViewModelComponent BpmStartInputComponentViewModel { get; set; }
        public InputViewModelComponent BpmStopInputComponentViewModel { get; set; }
        public InputTimerViewModelComponent InputTimerViewModelComponent { get; set; }
        public PresetsViewModelComponent PresetsViewModelComponent { get; set; }
        public RhythmPatternViewModelComponent RhythmPatternComponentViewModel { get; set; }


        private int _startBpmValue;

        public int StartBpmValue
        {
            get { return _startBpmValue; }
            set
            {
                _startBpmValue = value;
                UpdatePresetValidation();
            }
        }

        private int _stopBpmValue;

        public int StopBpmValue
        {
            get { return _stopBpmValue; }
            set
            {
                _stopBpmValue = value;
                UpdatePresetValidation();
            }
        }

        private int _minutesInputValue;
        public int MinutesInputValue
        {
            get { return _minutesInputValue; }
            set
            {
                _minutesInputValue = value;
                UpdatePresetValidation();
            }
        }

        private int _secondsInputValue;
        public int SecondsInputValue
        {
            get { return _secondsInputValue; }
            set
            {
                _secondsInputValue = value;
                UpdatePresetValidation();
            }
        }




        public ICommand MetroStartCommand { get; }

        public MetroPlusViewModel(BpmStore bpmStore, MetroStopFlag metroStopFlag,
            AudioMaster audioMaster, NavigationStore navigationStore, SettingsStore settingsStore, PresetStore presetStore,
            RhythmPatternViewModelComponent? rhythmComponent,
            PresetPlusRecord? plusPreset = null)
        {
            _metroStopFlag = metroStopFlag;
            _bpmStore = bpmStore;
            _audioMaster = audioMaster;
            _metroPlusModel = new MetroPlusModel(_bpmStore, metroStopFlag, _audioMaster);
            _navigationStore = navigationStore;
            _settingsStore = settingsStore;
            _presetStore = presetStore;

            BpmStartInputComponentViewModel = new InputViewModelComponent("START BPM");
            BpmStopInputComponentViewModel = new InputViewModelComponent("STOP BPM");
            InputTimerViewModelComponent = new InputTimerViewModelComponent(true, null, null);
            PresetsViewModelComponent = new PresetsViewModelComponent(presetStore);

            if (rhythmComponent == null)
            {
                RhythmPatternComponentViewModel = new RhythmPatternViewModelComponent(true);
            }
            else
            {
                RhythmPatternComponentViewModel = rhythmComponent;
            }

            BpmStartInputComponentViewModel.OnInputChanged += StartInputChanged;
            BpmStopInputComponentViewModel.OnInputChanged += StopInputChanged;

            InputTimerViewModelComponent.OnInputMinutesChanged += MinutesInputChanged;
            InputTimerViewModelComponent.OnInputSecondsChanged += SecondsInputChanged;

            PresetsViewModelComponent.LoadPresetCall += OnPresetLoad;
            PresetsViewModelComponent.SavePresetCall += OnPresetSaved;

            if (plusPreset != null)
            {
                BpmStartInputComponentViewModel.InputText = plusPreset.StartBpm < 40 ? "" : plusPreset.StartBpm.ToString();
                BpmStopInputComponentViewModel.InputText = plusPreset.StopBpm <= 40 ? "" : plusPreset.StopBpm.ToString();
                InputTimerViewModelComponent.InputMinutesText = plusPreset.Minutes <= 0 ? "" : plusPreset.Minutes.ToString();
                InputTimerViewModelComponent.InputSecondsText = plusPreset.Seconds <= 0 ? "" : plusPreset.Seconds.ToString();

                if (plusPreset.RhythmPatternRecord != null)
                {
                    RhythmPatternComponentViewModel.PopulateDotsLists(plusPreset.RhythmPatternRecord);
                }
            }


            MetroStartCommand = new MetroStartCommand(this, _metroStopFlag, CanStartPlus);

            RhythmPatternComponentViewModel.IsInteractive = true;
            RhythmPatternComponentViewModel.RhythmPreviewVisibility = Visibility.Visible;
        }

        private void OnPresetLoad()
        {
            var navigateToPresets = new NavigateCommand<MetroPresetsViewModel>(
                _navigationStore,
                () => new MetroPresetsViewModel(PresetMetroTypeEnum.Plus, _presetStore, ReturnFromPresets),
                "Header_PresetsPlus");

            navigateToPresets.Execute(null);
        }

        private void ReturnFromPresets(PresetBaseRecord? selectedPreset)
        {
            var plusRecord = selectedPreset as PresetPlusRecord;

            if (plusRecord == null)
                plusRecord = new PresetPlusRecord("", 0, null, StartBpmValue, StopBpmValue, MinutesInputValue, SecondsInputValue);

            var navigateBack = new NavigateCommand<MetroPlusViewModel>(
                _navigationStore,
                () => new MetroPlusViewModel(
                    _bpmStore,
                    _metroStopFlag,
                    _audioMaster,
                    _navigationStore,
                    _settingsStore,
                    _presetStore,
                    RhythmPatternComponentViewModel,
                    plusRecord),
                "Menu_Plus");
            navigateBack.Execute(null);
        }

        private void OnPresetSaved()
        {
            var presetRecord = new PresetPlusRecord(PresetsViewModelComponent.InputText, 0, RhythmPatternComponentViewModel.BuildPattern(), StartBpmValue, StopBpmValue, MinutesInputValue, SecondsInputValue);
            _presetStore.AddPreset(PresetMetroTypeEnum.Plus, presetRecord);
            PresetsViewModelComponent.InputText = string.Empty;
        }

        private void UpdatePresetValidation()
        {
            if (PresetsViewModelComponent == null) return;

            bool validBpms = _startBpmValue >= 40 && _startBpmValue <= 240 && _stopBpmValue > _startBpmValue && _stopBpmValue <= 240;
            bool validTimer = (_minutesInputValue * 60 + _secondsInputValue) > 0;

            PresetsViewModelComponent.IsMetroDataValid = validBpms && validTimer;

            (MetroStartCommand as MetroStartCommand)?.RaiseCanExecuteChanged();
        }

        ~MetroPlusViewModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void StartInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            StartBpmValue = objConverted;
        }
        private void StopInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            StopBpmValue = objConverted;
        }
        private void MinutesInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            MinutesInputValue = objConverted;
        }
        private void SecondsInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            SecondsInputValue = objConverted;
        }

        public override void StartCommandFlag()
        {

            int validStart = Math.Clamp(StartBpmValue, 40, 239);
            int validStop = StopBpmValue <= validStart ? validStart + 1 : Math.Min(240, StopBpmValue);

            BpmStartInputComponentViewModel.InputText = validStart.ToString();
            BpmStopInputComponentViewModel.InputText = validStop.ToString();

            _bpmStore.StartStopBPMChangedEventFlag(StartBpmValue, StopBpmValue, RhythmPatternComponentViewModel.BuildPattern());
            _metroPlusModel.MinutesInputValue = MinutesInputValue;
            _metroPlusModel.SecondsInputValue = SecondsInputValue;

            new NavigateCommand<MetroPlusActiveViewModel>(_navigationStore, () => new MetroPlusActiveViewModel(_metroStopFlag, _metroPlusModel, _navigationStore, _bpmStore, _audioMaster, _settingsStore, _presetStore, RhythmPatternComponentViewModel)).Execute(null);
        }

        private bool CanStartPlus()
        {
            return !string.IsNullOrWhiteSpace(BpmStartInputComponentViewModel.InputText) &&
                !string.IsNullOrWhiteSpace(BpmStopInputComponentViewModel.InputText) &&
                (_minutesInputValue * 60 + _secondsInputValue) > 0;
        }

        public override void Dispose()
        {
            BpmStartInputComponentViewModel.OnInputChanged -= StartInputChanged;
            BpmStopInputComponentViewModel.OnInputChanged -= StopInputChanged;
            InputTimerViewModelComponent.OnInputMinutesChanged -= MinutesInputChanged;
            InputTimerViewModelComponent.OnInputSecondsChanged -= SecondsInputChanged;
            PresetsViewModelComponent.LoadPresetCall -= OnPresetLoad;
            PresetsViewModelComponent.SavePresetCall -= OnPresetSaved;

            if (_navigationStore.CurrentViewModel is not MetroPlusActiveViewModel)
            {
                _metroPlusModel.Dispose();
            }

            var command = MetroStartCommand as MetroStartCommand;
            command?.Dispose();

            base.Dispose();
        }


    }
}
