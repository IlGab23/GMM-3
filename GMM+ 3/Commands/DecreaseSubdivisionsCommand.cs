using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;

namespace GMM__3.Commands
{
    internal class DecreaseSubdivisionsCommand : CommandBase
    {
        private readonly RhythmPatternViewModelComponent _viewModel;

        public DecreaseSubdivisionsCommand(RhythmPatternViewModelComponent viewModel)
        {
            _viewModel = viewModel;
            _viewModel.PropertyChanged += _viewModel_PropertyChanged;
        }

        private void _viewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.SubdivisionsNumber))
            {
                OnCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter)
        {
            return _viewModel.SubdivisionsNumber > 1 && base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _viewModel.DecreaseSubdivisions();
        }
    }
}
