using GMM__3.MVVM.ViewModels.ViewModelComponents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GMM__3.MVVM.Views.ViewComponents
{
    /// <summary>
    /// Logica di interazione per InputViewComponent.xaml
    /// </summary>
    public partial class InputViewComponent : UserControl
    {
        private string _placeHolder;

        public string PlaceHolder
        {
            get { return _placeHolder; }
            set 
            {
                _placeHolder = value;
                DataContext = new InputViewModelComponent(value);
            }
        }

        public InputViewComponent()
        {
            InitializeComponent();
        }
    }
}
