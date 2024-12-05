using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GMM__3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void closeBtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Close();
        }

        private void minimizeBtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void menuBtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            menu.Width = new GridLength(250);
            menuBtn.Visibility = Visibility.Collapsed;
        }

        private void activeMenuBtn_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            menu.Width = new GridLength(0);
            menuBtn.Visibility = Visibility.Visible;
        }
    }
}