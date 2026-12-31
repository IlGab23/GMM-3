using GMM__3.Core;
using GMM__3.Enums;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class RhythmDotViewModel : ViewModelBase
    {
        public int Index { get; }
        public bool IsAnchor { get; }

        private BeatSoundTypeEnum _state;
        public BeatSoundTypeEnum State
        {
            get { return _state; }
            set
            {
                if (_state == value) return;
                _state = value;
                OnPropertyChanged();
            }
        }

        private bool _isActive;
        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                if (_isActive == value) return;
                _isActive = value;
                OnPropertyChanged();
            }
        }

        private bool _isPlayingNow;
        public bool IsPlayingNow
        {
            get { return _isPlayingNow; }
            set
            {
                if (_isPlayingNow == value) return;
                _isPlayingNow = value;
                OnPropertyChanged();
            }
        }

        public RhythmDotViewModel(int index, BeatSoundTypeEnum state, bool isActive, bool isAnchor = false)
        {
            Index = index;
            _state = state;
            _isActive = isActive;
            IsAnchor = isAnchor;
        }
    }
}
