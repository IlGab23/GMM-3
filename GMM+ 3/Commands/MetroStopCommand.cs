using GMM__3.Core;
using GMM__3.Events;

namespace GMM__3.Commands
{
    class MetroStopCommand : CommandBase
    {
        private readonly MetroStopFlag _metroStopFlag;

        public MetroStopCommand(MetroStopFlag metroStopFlag)
        {
            _metroStopFlag = metroStopFlag;
        }

        public override void Execute(object? parameter)
        {
            _metroStopFlag.StopRunningTimer();
            _metroStopFlag.ChangeMetroRunningState(false);
        }
    }
}
