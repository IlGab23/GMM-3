using GMM__3.Core;
using GMM__3.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GMM__3.Commands
{
    class ToggleMenuCommand : CommandBase
    {
        private readonly MainWindowViewModel _viewModel;

        public ToggleMenuCommand(MainWindowViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.MenuWidth = _viewModel.MenuWidth == 0 ? 200 : 0;
            _viewModel.MenuBtnVisibility = _viewModel.MenuWidth == 0 ? Visibility.Visible : Visibility.Collapsed;
            _viewModel.BackgroundAngleMargin = _viewModel.MenuWidth == 200 ? -175 : 0;
            _viewModel.ActiveMenuBtnVisibility = _viewModel.MenuWidth == 200 ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
