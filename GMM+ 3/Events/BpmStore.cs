using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Events
{
    class BpmStore
    {

        public event Action<int> StartBPMChanged;

        public event Action<List<int>> StartStopBPMChanged;

        public int StartBPM { get; set; }
        public int StopBPM { get; set; }

        public List<int> StartStopBPMValues { get; set; }

        public BpmStore() 
        {
            StartStopBPMValues = new List<int>();
        }

        public void BPMChangedEventFlag(int value)
        {
            StartBPM = value;
            StartBPMChanged?.Invoke(StartBPM);
        }
        public void StartStopBPMChangedEventFlag(int bpmStartValue, int bpmStopValue)
        {
            StartBPM = bpmStartValue;
            StopBPM = bpmStopValue;

            StartStopBPMValues.Clear();
            StartStopBPMValues.Add(StartBPM);
            StartStopBPMValues.Add(StopBPM);

            StartStopBPMChanged?.Invoke(StartStopBPMValues);
        }

    }
}
