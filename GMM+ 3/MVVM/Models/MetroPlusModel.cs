using GMM__3.Core;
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

        private readonly AudioMaster _audioMaster;
        private readonly MetroStopFlag _metroStopFlag;

        private int _startBPM;
        private int _stopBPM;


        private readonly BpmStore _bpmStore;

        public MetroPlusModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster)
        {
            _bpmStore = bpmStore;
            _metroStopFlag = metroStopFlag;
            _audioMaster = audioMaster;

            _bpmStore.StartStopBPMChanged += OnBpmListChanged;
            _metroStopFlag.stopFlag += OnStopCommandExecuted;

        }

        private void OnStopCommandExecuted()
        {
            // This method is called when the metro stop flag is triggered. [WIP]
        }

        private void OnBpmListChanged(List<int> list)
        {
            _startBPM = list[0];
            _stopBPM = list[1];
        }
    }
}
