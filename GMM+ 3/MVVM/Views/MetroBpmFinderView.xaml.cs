using GMM__3.MVVM.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GMM__3.MVVM.Views
{
    /// <summary>
    /// Logica di interazione per MetroBpmFinderView.xaml
    /// </summary>
    public partial class MetroBpmFinderView : UserControl
    {
        private Window? _parentWindow;

        public MetroBpmFinderView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _parentWindow = Window.GetWindow(this);
            if (_parentWindow != null)
            {
                _parentWindow.PreviewKeyDown += OnWindowPreviewKeyDown;
            }
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (_parentWindow != null)
            {
                _parentWindow.PreviewKeyDown -= OnWindowPreviewKeyDown;
            }
        }

        private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && !e.IsRepeat)
            {
                if (DataContext is MetroBpmFinderViewModel vm && vm.TapFinderCommand.CanExecute(null))
                {
                    vm.TapFinderCommand.Execute(null);
                    e.Handled = true;
                }
            }
        }
    }
}
