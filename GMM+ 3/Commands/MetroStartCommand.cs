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
        private readonly ViewModelBase _viewModel;
        private readonly Action _startCommandFlag;
        private readonly MetroStopFlag _metroStopFlag;
        public MetroStartCommand(ViewModelBase viewModel, Action startCommandFlag, MetroStopFlag metroStopFlag)
        {
            _viewModel = viewModel;
            _startCommandFlag = startCommandFlag;
            _metroStopFlag = metroStopFlag;

            _metroStopFlag.IsMetroStateChanged += OnMetroStateChanged;
        }

        public override bool CanExecute(object? parameter)
        {
            return !(_metroStopFlag.GetMetroRunningState()) && base.CanExecute(parameter);
        }
        public override void Execute(object? parameter)
        {
            _startCommandFlag();
            _metroStopFlag.ChangeMetroRunningState(true);
        }
        private void OnMetroStateChanged(bool obj)
        {
            OnCanExecuteChanged();
        }

    }
}
