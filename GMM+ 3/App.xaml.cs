using GMM__3.Events;
using GMM__3.MVVM.ViewModels;
using GMM__3.MVVM.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace GMM__3
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        NavigationStore _navigationStore;
        BpmStore _bpmStore;
        MetroStopFlag _metroStopFlag;

        public App()
        {
            _navigationStore = new NavigationStore();
            _bpmStore = new BpmStore();
            _metroStopFlag = new MetroStopFlag();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            _navigationStore.CurrentViewModel = new MetroClassicViewModel(_bpmStore, _metroStopFlag);
            _navigationStore.MetroTypeHeaderStr = "Classico";

            MainWindow = new MainWindow()
            {
                DataContext = new MainWindowViewModel(_navigationStore, _bpmStore, _metroStopFlag)
            };
            MainWindow.Show();

            base.OnStartup(e);
        }
    }

}
