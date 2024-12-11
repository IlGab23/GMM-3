using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.Models
{
    class MetroPlusModel
    {

        private int _startBPM;
        private int _stopBPM;


        private readonly BpmStore _bpmStore;

        public MetroPlusModel(BpmStore bpmStore)
        {
            _bpmStore = bpmStore;

            _bpmStore.StartStopBPMChanged += OnBpmListChanged;

        }

        private void OnBpmListChanged(List<int> list)
        {
            _startBPM = list[0];
            _stopBPM = list[1];
        }
    }
}
