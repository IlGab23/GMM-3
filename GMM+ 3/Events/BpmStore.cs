using GMM__3.records;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Events
{
    class BpmStore
    {

        public event Action<int>? StartBPMChanged;

        public event Action<List<int>>? StartStopBPMChanged;

        public RhythmPatternRecord? CurrentPattern { get; set; }

        public int StartBPM { get; set; }
        public int StopBPM { get; set; }

        public List<int> StartStopBPMValues { get; set; }

        public BpmStore() 
        {
            StartStopBPMValues = new List<int>();
        }

        public void BPMChangedEventFlag(int value, RhythmPatternRecord? pattern = null)
        {
            StartBPM = value;
            CurrentPattern = pattern;
            StartBPMChanged?.Invoke(StartBPM);
        }
        public void StartStopBPMChangedEventFlag(int bpmStartValue, int bpmStopValue, RhythmPatternRecord? pattern = null)
        {
            StartBPM = bpmStartValue;
            StopBPM = bpmStopValue;
            CurrentPattern = pattern;

            StartStopBPMValues.Clear();
            StartStopBPMValues.Add(StartBPM);
            StartStopBPMValues.Add(StopBPM);

            StartStopBPMChanged?.Invoke(StartStopBPMValues);
        }

    }
}
