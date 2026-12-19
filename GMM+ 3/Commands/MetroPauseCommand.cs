using GMM__3.Core;
using GMM__3.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    class MetroPauseCommand : CommandBase
    {
        private readonly MetroPlusActiveViewModel _viewModel;
        public MetroPauseCommand(MetroPlusActiveViewModel viewModel)
                {
            _viewModel = viewModel;
            _viewModel.PauseStateChanged += OnPauseStateChanged;
                }

        public override bool CanExecute(object? parameter)
        {
            return !_viewModel.IsPaused && base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _viewModel.Pause();    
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
