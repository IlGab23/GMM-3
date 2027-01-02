using GMM__3.Core;
using GMM__3.Events;

namespace GMM__3.Commands
{
    class NavigateCommand<TViewModel> : CommandBase
        where TViewModel : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        private readonly Func<TViewModel> _createNewViewModel;
        private readonly string? _metroType;

        public NavigateCommand(NavigationStore navigationStore, Func<TViewModel> createNewViewModel)
        {
            _navigationStore = navigationStore;
            _createNewViewModel = createNewViewModel;
        }

        public NavigateCommand(NavigationStore navigationStore, Func<TViewModel> createNewViewModel, string? metroType)
        {
            _navigationStore = navigationStore;
            _createNewViewModel = createNewViewModel;
            _metroType = metroType;
        }
        public override void Execute(object? parameter)
        {
            if (!string.IsNullOrEmpty(_metroType))
            {
                _navigationStore.MetroTypeHeaderStr = _metroType;
            }
            _navigationStore.CurrentViewModel = _createNewViewModel();
        }
    }
}
