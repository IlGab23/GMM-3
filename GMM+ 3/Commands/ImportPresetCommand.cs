using GMM__3.Core;
using GMM__3.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class ImportPresetCommand : CommandBase
    {
        MetroPresetsViewModel _viewModel;

        public ImportPresetCommand(MetroPresetsViewModel viewModel)
        {
            _viewModel = viewModel;
            _viewModel.PropertyChanged += _viewModel_PropertyChanged;
        }

        private void _viewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if(e.PropertyName == nameof(_viewModel.SelectedPreset))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return _viewModel.SelectedPreset != null && base.CanExecute(parameter);
        }
        public override void Execute(object? parameter)
        {
            _viewModel.FallBackWithPreset();
        }
    }
}
