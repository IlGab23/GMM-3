
using GMM__3.Core;

namespace GMM__3.Events
{
    public class NavigationStore : ViewModelBase
    {
        public event Action? CurrentViewModelChanged;

        private ViewModelBase _currentViewModel = null!;

        private ViewModelBase? _oldViewModel;

        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _oldViewModel = _currentViewModel;
                _currentViewModel = value;

                _oldViewModel?.Dispose();
                _oldViewModel = null;

                CurrentViewModelChanged?.Invoke();
            }
        }

        public string MetroTypeHeaderStr { get; set; } = string.Empty;
    }
}
