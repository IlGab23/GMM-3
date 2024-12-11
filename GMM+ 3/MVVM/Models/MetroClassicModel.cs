using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.Models
{
    class MetroClassicModel
    {
        private int _bpm;
        private readonly BpmStore _bpmStore;

        public MetroClassicModel(BpmStore bpmStore)
        {
            _bpmStore = bpmStore;

            _bpmStore.StartBPMChanged += OnStartBpmChanged;

        }

        private void OnStartBpmChanged(int obj)
        {
            _bpm = obj;
        }
    }
}
