using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Enums;
using GMM__3.Events;
using GMM__3.MVVM.Models;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using GMM__3.records;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
                _stopBpmValue = _startBpmValue >= value ? (_startBpmValue + 1) : value;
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
            int? initStartBpm = null, int? initStopBpm = null, int? initMinutes = null, int? initSeconds = null)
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

            if(rhythmComponent == null)
            {
                RhythmPatternComponentViewModel = new RhythmPatternViewModelComponent();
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


            if (initStartBpm.HasValue)
                BpmStartInputComponentViewModel.InputText = initStartBpm.Value.ToString();
            if (initStopBpm.HasValue)
                BpmStopInputComponentViewModel.InputText = initStopBpm.Value.ToString();
            if (initMinutes.HasValue)
                InputTimerViewModelComponent.InputMinutesText = initMinutes.Value.ToString();
            if (initSeconds.HasValue)
                InputTimerViewModelComponent.InputSecondsText = initSeconds.Value.ToString();


            MetroStartCommand = new MetroStartCommand(this, _metroStopFlag);

            RhythmPatternComponentViewModel.IsInteractive = true;
        }

        private void OnPresetLoad()
        {
            var navigateToPresets = new NavigateCommand<MetroPresetsViewModel>(
                _navigationStore,
                () => new MetroPresetsViewModel(PresetMetroTypeEnum.Plus, _presetStore, ReturnFromPresets),
                "Presets PLUS");

            navigateToPresets.Execute(null);
        }

        private void ReturnFromPresets(PresetBaseRecord? selectedPreset)
        {
            int? initStartBpm = null;
            int? initStopBpm = null;
            int? initMinutes = null;
            int? initSeconds = null;

            if (selectedPreset is PresetPlusRecord plusRecord)
            {
                initStartBpm = plusRecord.StartBpm;
                initStopBpm = plusRecord.StopBpm;
                initMinutes = plusRecord.Minutes;
                initSeconds = plusRecord.Seconds;
            }

            if(selectedPreset == null)
            {
                initStartBpm = StartBpmValue > 0 ? StartBpmValue : null;
                initStopBpm = StopBpmValue > 0 ? StopBpmValue : null;
                initMinutes = MinutesInputValue > 0 ? MinutesInputValue : null;
                initSeconds = SecondsInputValue > 0 ? SecondsInputValue : null;
            }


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
                    initStartBpm, initStopBpm,
                    initMinutes, initSeconds),
                "PLUS");
            navigateBack.Execute(null);
        }

        private void OnPresetSaved()
        {
            var presetRecord = new PresetPlusRecord(PresetsViewModelComponent.InputText, 0, StartBpmValue, StopBpmValue, MinutesInputValue, SecondsInputValue);
            _presetStore.AddPreset(PresetMetroTypeEnum.Plus, presetRecord);
            PresetsViewModelComponent.InputText = string.Empty;
        }

        private void UpdatePresetValidation()
        {
            if (PresetsViewModelComponent == null) return;

            bool validBpms = _startBpmValue >= 40 && _startBpmValue <= 240 && _stopBpmValue > _startBpmValue && _stopBpmValue <= 240;
            bool validTimer = (_minutesInputValue * 60 + _secondsInputValue) > 0;

            PresetsViewModelComponent.IsMetroDataValid = validBpms && validTimer;
        }

        ~MetroPlusViewModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void StartInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            StartBpmValue = objConverted < 40 ? 40 : objConverted;
        }
        private void StopInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            StopBpmValue = objConverted < 40 ? 40 : objConverted;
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

            BpmStartInputComponentViewModel.InputText = StartBpmValue < 40 ? 40.ToString() : StartBpmValue.ToString();
            BpmStopInputComponentViewModel.InputText = StopBpmValue < 40 ? 40.ToString() : StopBpmValue.ToString();

            _bpmStore.StartStopBPMChangedEventFlag(StartBpmValue, StopBpmValue, RhythmPatternComponentViewModel.BuildPattern());
            _metroPlusModel.MinutesInputValue = MinutesInputValue;
            _metroPlusModel.SecondsInputValue = SecondsInputValue;

            new NavigateCommand<MetroPlusActiveViewModel>(_navigationStore, () => new MetroPlusActiveViewModel(_metroStopFlag, _metroPlusModel, _navigationStore, _bpmStore, _audioMaster, _settingsStore, _presetStore, RhythmPatternComponentViewModel)).Execute(null);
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

            _metroPlusModel = null;

            BpmStartInputComponentViewModel = null;
            BpmStopInputComponentViewModel = null;
            InputTimerViewModelComponent = null;

            var command = MetroStartCommand as MetroStartCommand;
            command?.Dispose();

            base.Dispose();
        }


    }
}
