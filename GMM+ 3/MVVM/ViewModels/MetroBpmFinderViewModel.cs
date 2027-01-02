using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Enums;
using GMM__3.Events;
using GMM__3.MVVM.Models;
using GMM__3.records;
using System.Windows;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MetroBpmFinderViewModel : ViewModelBase
    {
        private Action<PresetBaseRecord> _onReturnToClassic;
        private Action<PresetBaseRecord> _onReturnToPlus;

        private readonly AudioMaster _audioMaster;
        private readonly BpmFinderStore _bpmFinderStore;
        private readonly NavigationStore _navigationStore;
        private MetroBpmFinderModel _metroBpmFinderModel;

        public double? BpmValue { get; set; }

        private string _bpmValueText = "--";
        public string BpmValueText
        {
            get { return _bpmValueText; }
            set
            {
                _bpmValueText = value;
                BpmLabelVisibility = int.TryParse(_bpmValueText, out _) ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BpmValue));
            }
        }

        private Visibility _bpmLabelVisibility = Visibility.Collapsed;
        public Visibility BpmLabelVisibility
        {
            get { return _bpmLabelVisibility; }
            set
            {
                _bpmLabelVisibility = value;
                OnPropertyChanged();
            }
        }

        private string _stabilityText = string.Empty;
        public string StabilityText
        {
            get { return _stabilityText; }
            set
            {
                _stabilityText = value;
                OnPropertyChanged();
            }
        }

        private string _regularityText = string.Empty;
        public string RegularityText
        {
            get { return _regularityText; }
            set
            {
                _regularityText = value;
                OnPropertyChanged();
            }
        }

        private bool _isPlaying;
        public bool IsPlaying
        {
            get { return _isPlaying; }
            set
            {
                _isPlaying = value;
                OnPropertyChanged();
            }
        }

        public ICommand TapFinderCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand PlayCommand { get; }
        public ICommand ApplyToClassicCommand { get; }
        public ICommand ApplyToPlusCommand { get; }

        public MetroBpmFinderViewModel(AudioMaster audioMaster, BpmFinderStore bpmFinderStore, NavigationStore navigationStore, Action<PresetBaseRecord> onReturnToClassic, Action<PresetBaseRecord> onReturnToPlus)
        {
            _audioMaster = audioMaster;
            _bpmFinderStore = bpmFinderStore;
            _navigationStore = navigationStore;

            _metroBpmFinderModel = new MetroBpmFinderModel(_bpmFinderStore);
            _bpmFinderStore.NewBpm += OnNewBpm;

            TapFinderCommand = new TapFinderCommand(this, _bpmFinderStore);
            ResetCommand = new ResetFinderCommand(this);
            PlayCommand = new PlayFinderCommand(this);
            ApplyToClassicCommand = new ApplyToClassicFinderCommand(this);
            ApplyToPlusCommand = new ApplyToPlusFinderCommand(this);
            _onReturnToClassic = onReturnToClassic;
            _onReturnToPlus = onReturnToPlus;
        }

        private void OnNewBpm(BpmFinderRecord result)
        {
            BpmValue = result.bpm;
            BpmValueText = result.bpm?.ToString() ?? "--";

            string stabilityStr = result.Stability switch
            {
                BpmStabilityEnum.Waiting => Loc.Get("BpmFinder_Stability_Waiting"),
                BpmStabilityEnum.Stabilizing => Loc.Get("BpmFinder_Stability_Stabilizing"),
                BpmStabilityEnum.Stable => Loc.Get("BpmFinder_Stability_Stable"),
                BpmStabilityEnum.Fluctuating => Loc.Get("BpmFinder_Stability_Fluctuating"),
                BpmStabilityEnum.Unstable => Loc.Get("BpmFinder_Stability_Unstable"),
                _ => string.Empty
            };
            string stabilityDetail = result.StabilityDecimal.HasValue
                    ? $" ({result.StabilityDecimal.Value * 100:F1}%)"
                    : string.Empty;
            StabilityText = Loc.Format("BpmFinder_StabilityFormat", result.WindowSize, stabilityStr, stabilityDetail);

            string regularityStr = result.Regularity switch
            {
                BpmRegularityEnum.InsuficientData => Loc.Get("BpmFinder_Regularity_InsufficientData"),
                BpmRegularityEnum.Regular => Loc.Get("BpmFinder_Regularity_Regular"),
                BpmRegularityEnum.SlightlyIrregular => Loc.Get("BpmFinder_Regularity_SlightlyIrregular"),
                BpmRegularityEnum.Irregular => Loc.Get("BpmFinder_Regularity_Irregular"),
                _ => string.Empty
            };

            string regularityDetail = result.RegularityDecimal.HasValue
                ? $" (±{result.RegularityDecimal.Value * 100:F1}%)"
                : string.Empty;

            RegularityText = Loc.Format("BpmFinder_RegularityFormat", result.TapCount, regularityStr, regularityDetail);
        }

        public void Reset()
        {
            _metroBpmFinderModel.Reset();
            if (IsPlaying)
                StopBPM();
        }

        public void StartBPM()
        {
            if (BpmValue == null) return;

            IsPlaying = true;
            _audioMaster.Start(BpmValue.Value);
        }

        public void StopBPM()
        {
            IsPlaying = false;
            _audioMaster.Stop();
        }

        public void ApplyToClassic()
        {
            var classicRecord = new PresetClassicRecord("", 0, null, (int)BpmValue!);

            _onReturnToClassic(classicRecord);
        }

        public void ApplyToPlus()
        {
            var plusRecord = new PresetPlusRecord("", 0, null, (int)BpmValue!, 0, 0, 0);

            _onReturnToPlus(plusRecord);
        }

        public override void Dispose()
        {
            _bpmFinderStore.NewBpm -= OnNewBpm;
            _metroBpmFinderModel.Dispose();
            _audioMaster.Stop();
            base.Dispose();
        }
    }
}
