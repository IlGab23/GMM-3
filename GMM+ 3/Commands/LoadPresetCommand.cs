using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class LoadPresetCommand : CommandBase
    {
        private readonly PresetsViewModelComponent _viewModel;

        public LoadPresetCommand(PresetsViewModelComponent presetsViewModelComponent)
        {
            _viewModel = presetsViewModelComponent;
        }
        public override void Execute(object? parameter)
        {
            _viewModel.LoadPreset();
        }
    }
}
