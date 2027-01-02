using GMM__3.Core;
using GMM__3.MVVM.ViewModels;

namespace GMM__3.Commands
{
    internal class ResetFinderCommand : CommandBase
    {
        private readonly MetroBpmFinderViewModel _viewModel;

        public ResetFinderCommand(MetroBpmFinderViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override bool CanExecute(object? parameter)
        {
            return base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _viewModel.Reset();
        }
    }
}
