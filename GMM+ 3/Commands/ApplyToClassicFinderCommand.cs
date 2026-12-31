using GMM__3.Core;
using GMM__3.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class ApplyToClassicFinderCommand : CommandBase
    {
        private readonly MetroBpmFinderViewModel _viewModel;

        public ApplyToClassicFinderCommand(MetroBpmFinderViewModel viewModel)
        {
            _viewModel = viewModel;
            _viewModel.PropertyChanged += _viewModel_PropertyChanged;
        }

        private void _viewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.BpmValue))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return _viewModel.BpmValue.HasValue && base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _viewModel.ApplyToClassic();
        }
    }
}
