using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        public ViewModelBase currentViewModel => _navigationStore.CurrentViewModel;

        private string _metroType;

        public string MetroType
        {
            get { return _metroType; }
            set 
            {
                _metroType = value;
                OnPropertyChanged();
            }
        }

        public ICommand SwitchToClassicCommand { get; }
        public ICommand SwitchToPlusCommand { get; }
        public ICommand SwitchToFAQCommand { get; }


        public MainWindowViewModel(NavigationStore navigationStore)
        {
            _navigationStore = navigationStore;
            MetroType = navigationStore.MetroTypeHeaderStr;
            _navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;

            SwitchToClassicCommand = new NavigateCommand<MetroClassicViewModel>(navigationStore, () => new MetroClassicViewModel());
            SwitchToPlusCommand = new NavigateCommand<MetroPlusViewModel>(navigationStore, () => new MetroPlusViewModel());
            SwitchToFAQCommand = new NavigateCommand<MetroFAQViewModel>(navigationStore, () => new MetroFAQViewModel());

        }

        private void OnCurrentViewModelChanged()
        {
            OnPropertyChanged(nameof(currentViewModel));
            MetroType = _navigationStore.MetroTypeHeaderStr;
        }
    }
}
