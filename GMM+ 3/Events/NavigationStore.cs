
using GMM__3.Core;

namespace GMM__3.Events
{
    public class NavigationStore : ViewModelBase
    {
		public event Action CurrentViewModelChanged;

        private ViewModelBase _currentViewModel;

		public ViewModelBase CurrentViewModel
		{
			get => _currentViewModel;
			set
			{
				_currentViewModel?.Dispose();

                _currentViewModel = value;
				CurrentViewModelChanged?.Invoke();
			}
		}

		public string MetroTypeHeaderStr { get; set; }
	}
}
