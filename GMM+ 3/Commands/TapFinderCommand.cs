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
    internal class TapFinderCommand : CommandBase
    {
        private readonly MetroBpmFinderViewModel _viewModel;
        private readonly BpmFinderStore _store;

        public TapFinderCommand(MetroBpmFinderViewModel viewModel, BpmFinderStore store)
        {
            _viewModel = viewModel;
            _store = store;
        }

        public override bool CanExecute(object? parameter)
        {
            return base.CanExecute(parameter);
        }

        public override void Execute(object? parameter)
        {
            _store.NewTap();
        }
    }
}
