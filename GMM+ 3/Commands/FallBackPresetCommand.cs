using GMM__3.Core;
using GMM__3.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class FallBackPresetCommand : CommandBase
    {
        private readonly MetroPresetsViewModel _viewModel;

        public FallBackPresetCommand(MetroPresetsViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object? parameter)
        {
            _viewModel.FallBackToMetro();
        }
    }
}
