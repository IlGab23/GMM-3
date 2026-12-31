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
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace GMM__3.MVVM.ViewModels
{
    class MetroClassicViewModel : ViewModelBase
    {

        public InputViewModelComponent InputComponentViewModel { get; set; }
        public PresetsViewModelComponent PresetsViewModel { get; set; }
        public RhythmPatternViewModelComponent RhythmPatternComponentViewModel { get; set; }

        private readonly BpmStore _bpmStore;
        private readonly PresetStore _presetStore;
        private readonly MetroStopFlag _metroStopFlag;
        private readonly NavigationStore _navigationStore;
        private readonly AudioMaster _audioMaster;

        private MetroClassicModel _metroClassicModel;

        public int BpmValue
        {
            get => bpmValue;
            set
            {
                bpmValue = value;
                PresetsViewModel.IsMetroDataValid = value >= 40 && value <= 240;
            }
        }

        private string _cronMinutes = "00";

        public string cronMinutes
        {
            get { return _cronMinutes; }
            set
            {
                _cronMinutes = value;
                OnPropertyChanged();
            }
        }

        private string _cronSeconds = "00";

        public string cronSeconds
        {
            get { return _cronSeconds; }
            set
            {
                _cronSeconds = value;
                OnPropertyChanged();
            }
        }

        private string _cronMilliseconds = "000";
        private int bpmValue;

        public string cronMilliseconds
        {
            get { return _cronMilliseconds; }
            set
            {
                _cronMilliseconds = value;
                OnPropertyChanged();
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

        private bool _canHide = false;

        public bool CanHide
        {
            get { return _canHide; }
            set 
            {
                _canHide = value;
                OnPropertyChanged();
            }
        }

        private Visibility _hideShowBtnVisibility = Visibility.Hidden;

        public Visibility HideShowBtnVisibility
        {
            get { return _hideShowBtnVisibility; }
            set 
            {
                _hideShowBtnVisibility = value;
                OnPropertyChanged();
            }

        }




        public ICommand MetroStartCommand { get; set; }
        public ICommand MetroStopCommand { get; set; }
        public ICommand ToggleRhythmVisibilityCommand { get; set; }



        public MetroClassicViewModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster, PresetStore presetStore, NavigationStore navigationStore, PresetClassicRecord? presetRecord)
        {
            _metroStopFlag = metroStopFlag;

            _bpmStore = bpmStore;
            _presetStore = presetStore;
            _navigationStore = navigationStore;
            _audioMaster = audioMaster;

            _metroClassicModel = new MetroClassicModel(_bpmStore, metroStopFlag, audioMaster);

            InputComponentViewModel = new InputViewModelComponent("BPM");
            InputComponentViewModel.OnInputChanged += InputChanged;

            PresetsViewModel = new PresetsViewModelComponent(presetStore);
            RhythmPatternComponentViewModel = new RhythmPatternViewModelComponent(true);

            MetroStartCommand = new MetroStartCommand(this, _metroStopFlag);
            MetroStopCommand = new MetroStopCommand(_metroStopFlag);
            ToggleRhythmVisibilityCommand = new ToggleRhythmVisibilityCommand(ToggleRhythm);

            if (presetRecord != null)
            {
                InputComponentViewModel.InputText = presetRecord.Bpm < 40 ? "" : presetRecord.Bpm.ToString();
                if(presetRecord.RhythmPatternRecord != null)
                {
                    RhythmPatternComponentViewModel.PopulateDotsLists(presetRecord.RhythmPatternRecord);
                }
            }

            PresetsViewModel.SavePresetCall += OnPresetSaved;
            PresetsViewModel.LoadPresetCall += OnPresetLoad;

            _audioMaster.TickPlayed += OnAudioTickPlayed;

            _metroStopFlag.IsMetroStateChanged += OnBpmStateChanged;
        }
        public MetroClassicViewModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster, PresetStore presetStore, NavigationStore navigationStore) : this(bpmStore, metroStopFlag, audioMaster, presetStore, navigationStore, null)
        {

        }

        private void OnAudioTickPlayed(int beatIndex, int subIndex)
        {
            Application.Current?.Dispatcher.BeginInvoke(() =>
            {
                if (_metroStopFlag.GetMetroRunningState())
                    RhythmPatternComponentViewModel.SetPlayingDot(beatIndex, subIndex);
            });
        }

        private void OnBpmStateChanged(bool isRunning)
        {
            RhythmPatternComponentViewModel.IsInteractive = !isRunning;
            CanHide = isRunning;
            HideShowBtnVisibility = CanHide ? Visibility.Visible : Visibility.Hidden;
            if (!isRunning)
            {
                IsRhythmHidden = false;
                RhythmPatternComponentViewModel.RhythmPreviewVisibility = Visibility.Visible;
                RhythmPatternComponentViewModel.ClearPlayingDots();
            }
        }


        private void OnPresetLoad()
        {
            var navigateToPresets = new NavigateCommand<MetroPresetsViewModel>(
                _navigationStore,
                () => new MetroPresetsViewModel(PresetMetroTypeEnum.Classic, _presetStore, ReturnFromPresets),
                "Presets Classic");

            navigateToPresets.Execute(null);
        }

        private void ReturnFromPresets(PresetBaseRecord? selectedPreset)
        {
            var selectedClassicRecord = selectedPreset as PresetClassicRecord;

            if(selectedClassicRecord == null)
                selectedClassicRecord = new PresetClassicRecord("", 0, RhythmPatternComponentViewModel.BuildPattern(), BpmValue);

            var navigateBack = new NavigateCommand<MetroClassicViewModel>(
                _navigationStore,
                () => new MetroClassicViewModel(
                    _bpmStore,
                    _metroStopFlag,
                    _audioMaster,
                    _presetStore,
                    _navigationStore,
                    selectedClassicRecord),
                "Classico");

            navigateBack.Execute(null);
        }

        private void OnPresetSaved()
        {
            var presetRecord = new PresetClassicRecord(PresetsViewModel.InputText, 0, RhythmPatternComponentViewModel.BuildPattern(), BpmValue);
            _presetStore.AddPreset(PresetMetroTypeEnum.Classic, presetRecord);
            PresetsViewModel.InputText = string.Empty;
        }



        ~MetroClassicViewModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }


        private void InputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);

            BpmValue = objConverted;

        }

        public override void StartCommandFlag()
        {
            InputComponentViewModel.InputText = BpmValue < 40 ? 40.ToString() : BpmValue.ToString();
            _bpmStore.BPMChangedEventFlag(BpmValue, RhythmPatternComponentViewModel.BuildPattern());
        }

        public void ToggleRhythm()
        {
            if (!CanHide) return;

            IsRhythmHidden = !IsRhythmHidden;

            RhythmPatternComponentViewModel.RhythmPreviewVisibility = IsRhythmHidden ? Visibility.Hidden : Visibility.Visible;
        }

        public override void Dispose()
        {
            InputComponentViewModel.OnInputChanged -= InputChanged;
            PresetsViewModel.SavePresetCall -= OnPresetSaved;
            PresetsViewModel.LoadPresetCall -= OnPresetLoad;
            _audioMaster.TickPlayed -= OnAudioTickPlayed;
            _metroStopFlag.IsMetroStateChanged -= OnBpmStateChanged;

            InputComponentViewModel = null;
            _metroClassicModel.Dispose();
            _metroClassicModel = null;
            _metroStopFlag.ChangeMetroRunningState(false);

            var command = MetroStartCommand as MetroStartCommand;
            command?.Dispose();

            base.Dispose();
        }
    }
}
