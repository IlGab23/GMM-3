using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Events
{
    class MetroStopFlag
    {
        public event Action stopFlag;

        public void StopRunningTimer()
        {
            stopFlag?.Invoke();
        }
    }
}
