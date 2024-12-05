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

        public App()
        {
            _navigationStore = new NavigationStore();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            _navigationStore.CurrentViewModel = new MetroClassicViewModel();
            _navigationStore.MetroTypeHeaderStr = "Classico";

            MainWindow = new MainWindow()
            {
                DataContext = new MainWindowViewModel(_navigationStore)
            };
            MainWindow.Show();

            base.OnStartup(e);
        }
    }

}
