using GMM__3.Core;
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
        public MetroStartCommand(ViewModelBase viewModel, Action startCommandFlag)
        {
            _viewModel = viewModel;
            _startCommandFlag = startCommandFlag;
        }
        public override void Execute(object? parameter)
        {
            _startCommandFlag();
        }

    }
}
