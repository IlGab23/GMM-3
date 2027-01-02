using GMM__3.Core;
using GMM__3.MVVM.ViewModels;

namespace GMM__3.Commands
{
    class MetroResumeCommand : CommandBase
    {
        private readonly MetroPlusActiveViewModel _viewModel;

        public MetroResumeCommand(MetroPlusActiveViewModel viewModel)
        {
            _viewModel = viewModel;
            _viewModel.PauseStateChanged += OnPauseStateChanged;
        }

        public override bool CanExecute(object? parameter)
        {
            return _viewModel.IsPaused && base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _viewModel.Resume();
        }
        private void OnPauseStateChanged()
        {
            OnCanExecuteChanged();
        }

        public void Dispose()
        {
            _viewModel.PauseStateChanged -= OnPauseStateChanged;
        }
    }
}
