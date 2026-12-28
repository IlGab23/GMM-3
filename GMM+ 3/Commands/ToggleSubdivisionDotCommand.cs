using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;

namespace GMM__3.Commands
{
    internal class ToggleSubdivisionDotCommand : CommandBase
    {
        private readonly RhythmPatternViewModelComponent _viewModel;

        public ToggleSubdivisionDotCommand(RhythmPatternViewModelComponent viewModel)
        {
            _viewModel = viewModel;
        }

        public override bool CanExecute(object? parameter)
        {
            return base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            if (parameter is RhythmDotViewModel dot)
            {
                _viewModel.ToggleSubdivisionDot(dot);
            }
        }
    }
}
