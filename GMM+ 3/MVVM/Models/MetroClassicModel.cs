using GMM__3.Core;
using GMM__3.Events;
using System.Diagnostics;

namespace GMM__3.MVVM.Models
{
    class MetroClassicModel
    {
        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;
        private AudioMaster _audioMaster;

        public MetroClassicModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster)
        {
            _metroStopFlag = metroStopFlag;

            _bpmStore = bpmStore;

            _audioMaster = audioMaster;


            _bpmStore.StartBPMChanged += OnStartBpmChanged;
            _metroStopFlag.stopFlag += OnStopCommandExecuted;
        }

        ~MetroClassicModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void OnStartBpmChanged(int obj)
        {
            _audioMaster.Start(obj, _bpmStore.CurrentPattern);
        }

        private void OnStopCommandExecuted()
        {
            _audioMaster?.Stop();
        }

        public void Dispose()
        {
            _bpmStore.StartBPMChanged -= OnStartBpmChanged;
            _metroStopFlag.stopFlag -= OnStopCommandExecuted;
            _audioMaster?.Stop();
            _audioMaster = null;
        }
    }
}
