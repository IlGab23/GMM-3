using GMM__3.Core;
using GMM__3.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    class MetroPlusStartCommand : CommandBase
    {
        private readonly MetroPlusViewModel _viewModel;
        public MetroPlusStartCommand(MetroPlusViewModel viewModel)
        {
            _viewModel = viewModel;
        }
        public override void Execute(object? parameter)
        {
            _viewModel.StartCommandFlag();
        }

    }
}
