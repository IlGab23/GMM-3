using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;

namespace GMM__3.Commands
{
    internal class SavePresetCommand : CommandBase
    {
        private readonly PresetsViewModelComponent _viewModel;

        public SavePresetCommand(PresetsViewModelComponent presetsViewModelComponent)
        {
            _viewModel = presetsViewModelComponent;

            _viewModel.PropertyChanged += _viewModel_PropertyChanged;
        }

        private void _viewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.CanSave))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return _viewModel.CanSave && base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _viewModel.SaveNewPreset();
        }
    }
}
