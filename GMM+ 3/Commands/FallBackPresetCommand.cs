using GMM__3.Core;
using GMM__3.MVVM.ViewModels;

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
