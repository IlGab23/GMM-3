using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Events
{
    class MetroStopFlag
    {
        public event Action? stopFlag;
        public event Action<bool>? IsMetroStateChanged;
        private bool _isMetroRunning = false;

        public void StopRunningTimer()
        {
            stopFlag?.Invoke();
        }

        public void ChangeMetroRunningState(bool isMetroRunning)
        {
            _isMetroRunning = isMetroRunning;
            IsMetroStateChanged?.Invoke(isMetroRunning);
        }

        public bool GetMetroRunningState()
        {
            return _isMetroRunning;
        }


    }
}
