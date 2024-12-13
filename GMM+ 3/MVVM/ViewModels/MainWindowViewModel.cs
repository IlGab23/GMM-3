using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;

namespace GMM__3.MVVM.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;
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

        private int _menuWidth = 0;

        public int MenuWidth
        {
            get { return _menuWidth; }
            set 
            {
                _menuWidth = value;
                OnPropertyChanged();
            }
        }

        private System.Windows.Visibility _menuBtnVisibility;

        public System.Windows.Visibility MenuBtnVisibility
        {
            get { return _menuBtnVisibility; }
            set 
            {
                _menuBtnVisibility = value;
                OnPropertyChanged();
            }
        }
        
        private System.Windows.Visibility _activeMenuBtnVisibility;

        public System.Windows.Visibility ActiveMenuBtnVisibility
        {
            get { return _activeMenuBtnVisibility; }
            set 
            {
                _activeMenuBtnVisibility = value;
                OnPropertyChanged();
            }
        }

        private System.Windows.Visibility _backgroundAngleVisibility = System.Windows.Visibility.Visible;

        public System.Windows.Visibility BackgroundAngleVisibility
        {
            get { return _backgroundAngleVisibility; }
            set 
            {
                _backgroundAngleVisibility = value;
                OnPropertyChanged();
            }
        }


        private int _backgroundAngleMargin;

        public int BackgroundAngleMargin
        {
            get { return _backgroundAngleMargin; }
            set 
            { 
                _backgroundAngleMargin = value;
                OnPropertyChanged();
            }
        }




        public ICommand SwitchToClassicCommand { get; }
        public ICommand SwitchToPlusCommand { get; }
        public ICommand SwitchToFAQCommand { get; }
        public ICommand ToggleMenuCommand { get; }


        public MainWindowViewModel(NavigationStore navigationStore, BpmStore bpmStore, MetroStopFlag metroStopFlag)
        {
            _metroStopFlag = metroStopFlag;
            _bpmStore = bpmStore;
            _navigationStore = navigationStore;
            MetroType = navigationStore.MetroTypeHeaderStr;
            _navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;

            SwitchToClassicCommand = new NavigateCommand<MetroClassicViewModel>(navigationStore, () => new MetroClassicViewModel(_bpmStore, _metroStopFlag), "Classico");
            //SwitchToPlusCommand = new NavigateCommand<MetroPlusViewModel>(navigationStore, () => new MetroPlusViewModel(_bpmStore, _metroStopFlag), "PLUS");
            //SwitchToFAQCommand = new NavigateCommand<MetroFAQViewModel>(navigationStore, () => new MetroFAQViewModel(), "FAQ");
            SwitchToPlusCommand = new NavigateCommand<MetroWIPViewModel>(navigationStore, () => new MetroWIPViewModel(), "WIP");
            SwitchToFAQCommand = new NavigateCommand<MetroWIPViewModel>(navigationStore, () => new MetroWIPViewModel(), "WIP");
            ToggleMenuCommand = new ToggleMenuCommand(this);
        }

        private void OnCurrentViewModelChanged()
        {
            OnPropertyChanged(nameof(currentViewModel));
            MetroType = _navigationStore.MetroTypeHeaderStr;
            BackgroundAngleVisibility = currentViewModel is MetroFAQViewModel ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        }
    }
}
