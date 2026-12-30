using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Enums;
using GMM__3.records;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class RhythmPatternViewModelComponent : ViewModelBase
    {
        public const int MinDots = 1;
        public const int MaxDots = 12;
        private int _playingBeatIndex = -1;
        private int _playingSubIndex = -1;

        public ObservableCollection<RhythmDotViewModel> BeatDots { get; }
        public ObservableCollection<RhythmDotViewModel> SubdivisionDots { get; }

        private int _barsNumber = 4;
        public int BarsNumber
        {
            get { return _barsNumber; }
            set
            {
                if (_barsNumber == value) return;
                _barsNumber = value;
                OnPropertyChanged();
            }
        }

        private int _subdivisionsNumber = 1;
        public int SubdivisionsNumber
        {
            get { return _subdivisionsNumber; }
            set
            {
                if (_subdivisionsNumber == value) return;
                _subdivisionsNumber = value;
                OnPropertyChanged();
            }
        }

        private bool _isInteractive = true;

        public bool IsInteractive
        {
            get { return _isInteractive; }
            set 
            {
                if( _isInteractive == value) return;
                _isInteractive = value;
                OnPropertyChanged();
            }
        }

        private Visibility _rhythmPreviewVisibility = Visibility.Visible;
        public Visibility RhythmPreviewVisibility
        {
            get { return _rhythmPreviewVisibility; }
            set
            {
                if (_rhythmPreviewVisibility == value) return;
                _rhythmPreviewVisibility = value;
                OnPropertyChanged();
            }
        }


        public ICommand? IncreaseBarsCommand { get; }
        public ICommand? DecreaseBarsCommand { get; }
        public ICommand? IncreaseSubdivisionsCommand { get; }
        public ICommand? DecreaseSubdivisionsCommand { get; }
        public ICommand? ToggleBeatDotCommand { get; }
        public ICommand? ToggleSubdivisionDotCommand { get; }

        public RhythmPatternViewModelComponent(bool isInteractive, int? barsNumber = null, int? subNumber = null)
        {
            _isInteractive = isInteractive;

            BeatDots = new ObservableCollection<RhythmDotViewModel>();
            SubdivisionDots = new ObservableCollection<RhythmDotViewModel>();

            IncreaseBarsCommand = new IncreaseBarsCommand(this);
            DecreaseBarsCommand = new DecreaseBarsCommand(this);
            IncreaseSubdivisionsCommand = new IncreaseSubdivisionsCommand(this);
            DecreaseSubdivisionsCommand = new DecreaseSubdivisionsCommand(this);
            ToggleBeatDotCommand = new ToggleBeatDotCommand(this);
            ToggleSubdivisionDotCommand = new ToggleSubdivisionDotCommand(this);
            
            _barsNumber = barsNumber != null ? barsNumber.Value : _barsNumber;
            _subdivisionsNumber = subNumber != null ? subNumber.Value : _subdivisionsNumber;

            PopulateDotsLists();
        }

        public void IncreaseBars()
        {
            if (!IsInteractive || BarsNumber >= MaxDots) return;

            BeatDots[BarsNumber].IsActive = true;
            BarsNumber = BarsNumber + 1;
        }

        public void DecreaseBars()
        {
            if (!IsInteractive || BarsNumber <= MinDots) return;

            BarsNumber = BarsNumber - 1;
            BeatDots[BarsNumber].IsActive = false;

            if(BeatDots[BarsNumber].State != BeatSoundTypeEnum.Normal)
                BeatDots[BarsNumber].State = BeatSoundTypeEnum.Normal;
        }

        public void IncreaseSubdivisions()
        {
            if (!IsInteractive || SubdivisionsNumber >= MaxDots) return;

            SubdivisionDots[SubdivisionsNumber].IsActive = true;
            SubdivisionsNumber = SubdivisionsNumber + 1;
        }

        public void DecreaseSubdivisions()
        {
            if (!IsInteractive || SubdivisionsNumber <= MinDots) return;

            SubdivisionsNumber = SubdivisionsNumber - 1;
            SubdivisionDots[SubdivisionsNumber].IsActive = false;

            if (SubdivisionDots[SubdivisionsNumber].State != BeatSoundTypeEnum.Subdivision)
                SubdivisionDots[SubdivisionsNumber].State = BeatSoundTypeEnum.Subdivision;
        }

        public void ToggleBeatDot(RhythmDotViewModel dot)
        {
            if (!IsInteractive || dot == null || dot.IsAnchor || !dot.IsActive) return;

            if (dot.State == BeatSoundTypeEnum.Normal)
                dot.State = BeatSoundTypeEnum.Mute;
            else
                dot.State = BeatSoundTypeEnum.Normal;
        }

        public void ToggleSubdivisionDot(RhythmDotViewModel dot)
        {
            if (!IsInteractive || dot == null || dot.IsAnchor || !dot.IsActive) return;

            if (dot.State == BeatSoundTypeEnum.Subdivision)
                dot.State = BeatSoundTypeEnum.Mute;
            else
                dot.State = BeatSoundTypeEnum.Subdivision;
        }

        public void PopulateDotsLists(RhythmPatternRecord? rhythmPatternRecord = null)
        {
            if(BeatDots.Count > 0)
                BeatDots.Clear();

            if (SubdivisionDots.Count > 0)
                SubdivisionDots.Clear();

            if(rhythmPatternRecord == null)
            {
                rhythmPatternRecord = new RhythmPatternRecord(Array.Empty<BeatSoundTypeEnum>(), Array.Empty<BeatSoundTypeEnum>());
            }
            else
            {
                BarsNumber = rhythmPatternRecord.Beats.Length;
                SubdivisionsNumber = rhythmPatternRecord.Subdivisions.Length;
            }

            for (int i = 0; i < MaxDots; i++)
            {
                bool IsAnchor = (i == 0);

                BeatDots.Add(new RhythmDotViewModel(
                    index: i,
                    state: IsAnchor ? BeatSoundTypeEnum.Accent : rhythmPatternRecord.Beats.Length > i ? rhythmPatternRecord.Beats[i] : BeatSoundTypeEnum.Normal,
                    isActive: i < _barsNumber,
                    isAnchor: IsAnchor));

                SubdivisionDots.Add(new RhythmDotViewModel(
                    index: i,
                    state: rhythmPatternRecord.Subdivisions.Length > i ? rhythmPatternRecord.Subdivisions[i] : BeatSoundTypeEnum.Subdivision,
                    isActive: i < _subdivisionsNumber,
                    isAnchor: IsAnchor));
            }
        }

        public RhythmPatternRecord BuildPattern()
        {
            var beats = BeatDots.Where(d => d.IsActive)
                                .Select(d => d.State)
                                .ToArray();

            var subdivisions = SubdivisionDots.Where(d => d.IsActive)
                                              .Select(d => d.State)
                                              .ToArray() ;

            return new RhythmPatternRecord(beats, subdivisions);
        }

        public void SetPlayingDot(int beatIndex, int subIndex)
        {
            if (_playingBeatIndex >= 0 && _playingBeatIndex < BeatDots.Count && _playingBeatIndex != beatIndex)
                BeatDots[_playingBeatIndex].IsPlayingNow = false;

            if (_playingSubIndex >= 0 && _playingSubIndex < SubdivisionDots.Count && _playingSubIndex != subIndex)
                SubdivisionDots[_playingSubIndex].IsPlayingNow = false;

            if (beatIndex >= 0 && beatIndex < BeatDots.Count)
                BeatDots[beatIndex].IsPlayingNow = true;

            if (subIndex >= 0 && subIndex < SubdivisionDots.Count)
                SubdivisionDots[subIndex].IsPlayingNow = true;

            _playingBeatIndex = beatIndex;
            _playingSubIndex = subIndex;
        }

        public void ClearPlayingDots()
        {
            if (_playingBeatIndex >= 0 && _playingBeatIndex < BeatDots.Count)
                BeatDots[_playingBeatIndex].IsPlayingNow = false;

            if (_playingSubIndex >= 0 && _playingSubIndex < SubdivisionDots.Count)
                SubdivisionDots[_playingSubIndex].IsPlayingNow = false;

            _playingBeatIndex = -1;
            _playingSubIndex = -1;
        }
    }
}
