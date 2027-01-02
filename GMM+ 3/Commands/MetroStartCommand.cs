using GMM__3.Core;
using GMM__3.Events;

namespace GMM__3.Commands
{
    class MetroStartCommand : CommandBase
    {
        private ViewModelBase _viewModel;
        private readonly MetroStopFlag _metroStopFlag;
        private Func<bool>? _validation;
        public MetroStartCommand(ViewModelBase viewModel, MetroStopFlag metroStopFlag, Func<bool>? validation = null)
        {
            _viewModel = viewModel;
            _metroStopFlag = metroStopFlag;
            _validation = validation;

            _metroStopFlag.IsMetroStateChanged += OnMetroStateChanged;
        }

        ~MetroStartCommand()
        {

        }

        public override bool CanExecute(object? parameter)
        {
            return !(_metroStopFlag.GetMetroRunningState()) && (_validation?.Invoke() ?? true) && base.CanExecute(parameter);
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
        public void RaiseCanExecuteChanged()
        {
            OnCanExecuteChanged();
        }

        public void Dispose()
        {
            _metroStopFlag.IsMetroStateChanged -= OnMetroStateChanged;
        }

    }
}
