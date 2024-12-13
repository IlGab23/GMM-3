using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
