using GMM__3.Core;
using GMM__3.Events;
using GMM__3.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    class MetroStartCommand : CommandBase
    {
        private ViewModelBase _viewModel;
        private readonly MetroStopFlag _metroStopFlag;
        public MetroStartCommand(ViewModelBase viewModel, MetroStopFlag metroStopFlag)
        {
            _viewModel = viewModel;
            _metroStopFlag = metroStopFlag;

            _metroStopFlag.IsMetroStateChanged += OnMetroStateChanged;
        }

        ~MetroStartCommand()
        {

        }

        public override bool CanExecute(object? parameter)
        {
            return !(_metroStopFlag.GetMetroRunningState()) && base.CanExecute(parameter);
        }
        public override void Execute(object? parameter)
        {
            _viewModel.StartCommandFlag();
            _metroStopFlag.ChangeMetroRunningState(true);
        }
        private void OnMetroStateChanged(bool obj)
        {
            OnCanExecuteChanged();
        }

        public void Dispose()
        {
            _metroStopFlag.IsMetroStateChanged -= OnMetroStateChanged;
            _viewModel = null;
        }

    }
}
