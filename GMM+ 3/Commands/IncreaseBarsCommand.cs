using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;

namespace GMM__3.Commands
{
    internal class IncreaseBarsCommand : CommandBase
    {
        private readonly RhythmPatternViewModelComponent _viewModel;

        public IncreaseBarsCommand(RhythmPatternViewModelComponent viewModel)
        {
            _viewModel = viewModel;
            _viewModel.PropertyChanged += _viewModel_PropertyChanged;
        }

        private void _viewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.BarsNumber))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return _viewModel.BarsNumber < 12 && base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _viewModel.IncreaseBars();
        }
    }
}
