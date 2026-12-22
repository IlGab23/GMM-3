using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using GMM__3.MVVM.Models;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MetroPlusViewModel : ViewModelBase
    {
        private readonly BpmStore _bpmStore;
        private MetroPlusModel _metroPlusModel;
        private readonly MetroStopFlag _metroStopFlag;
        private readonly NavigationStore _navigationStore;
        private readonly SettingsStore _settingsStore;
        private AudioMaster _audioMaster;
        public InputViewModelComponent BpmStartInputComponentViewModel { get; set; }
        public InputViewModelComponent BpmStopInputComponentViewModel { get; set; }
        public InputTimerViewModelComponent InputTimerViewModelComponent { get; set; }


        private int _startBpmValue;

        public int StartBpmValue
        {
            get { return _startBpmValue; }
            set
            {
                _startBpmValue = value;
            }
        }

        private int _stopBpmValue;

        public int StopBpmValue
        {
            get { return _stopBpmValue; }
            set
            {
                _stopBpmValue = _startBpmValue >= value ? (_startBpmValue + 1) : value;
            }
        }

        private int _minutesInputValue;
        public int MinutesInputValue
        {
            get { return _minutesInputValue; }
            set
            {
                _minutesInputValue = value;
            }
        }

        private int _secondsInputValue;
        public int SecondsInputValue
        {
            get { return _secondsInputValue; }
            set
            {
                _secondsInputValue = value;
            }
        }




        public ICommand MetroStartCommand { get; }

        public MetroPlusViewModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, 
            AudioMaster audioMaster, NavigationStore navigationStore, SettingsStore settingsStore,
            int? initStartBpm = null, int? initStopBpm = null, int? initMinutes = null, int? initSeconds = null)
        {
            _metroStopFlag = metroStopFlag;
            _bpmStore = bpmStore;
            _audioMaster = audioMaster;
            _metroPlusModel = new MetroPlusModel(_bpmStore, metroStopFlag, _audioMaster);
            _navigationStore = navigationStore;
            _settingsStore = settingsStore;

            BpmStartInputComponentViewModel = new InputViewModelComponent("START BPM");
            BpmStopInputComponentViewModel = new InputViewModelComponent("STOP BPM");
            InputTimerViewModelComponent = new InputTimerViewModelComponent(true, null, null);

            BpmStartInputComponentViewModel.OnInputChanged += StartInputChanged;
            BpmStopInputComponentViewModel.OnInputChanged += StopInputChanged;

            InputTimerViewModelComponent.OnInputMinutesChanged += MinutesInputChanged;
            InputTimerViewModelComponent.OnInputSecondsChanged += SecondsInputChanged;

            if (initStartBpm.HasValue)
                BpmStartInputComponentViewModel.InputText = initStartBpm.Value.ToString();
            if (initStopBpm.HasValue)
                BpmStopInputComponentViewModel.InputText = initStopBpm.Value.ToString();
            if (initMinutes.HasValue)
                InputTimerViewModelComponent.InputMinutesText = initMinutes.Value.ToString();
            if (initSeconds.HasValue)
                InputTimerViewModelComponent.InputSecondsText = initSeconds.Value.ToString();


            MetroStartCommand = new MetroStartCommand(this, _metroStopFlag);
        }
        ~MetroPlusViewModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }

        private void StartInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            StartBpmValue = objConverted < 40 ? 40 : objConverted;
        }
        private void StopInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            StopBpmValue = objConverted < 40 ? 40 : objConverted;
        }
        private void MinutesInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            MinutesInputValue = objConverted;
        }
        private void SecondsInputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);
            SecondsInputValue = objConverted;
        }

        public override void StartCommandFlag()
        {

            BpmStartInputComponentViewModel.InputText = StartBpmValue < 40 ? 40.ToString() : StartBpmValue.ToString();
            BpmStopInputComponentViewModel.InputText = StopBpmValue < 40 ? 40.ToString() : StopBpmValue.ToString();

            _bpmStore.StartStopBPMChangedEventFlag(StartBpmValue, StopBpmValue);
            _metroPlusModel.MinutesInputValue = MinutesInputValue;
            _metroPlusModel.SecondsInputValue = SecondsInputValue;

            new NavigateCommand<MetroPlusActiveViewModel>(_navigationStore, () => new MetroPlusActiveViewModel(_metroStopFlag, _metroPlusModel, _navigationStore, _bpmStore, _audioMaster, _settingsStore)).Execute(null);
        }

        public override void Dispose()
        {
            BpmStartInputComponentViewModel.OnInputChanged -= StartInputChanged;
            BpmStopInputComponentViewModel.OnInputChanged -= StopInputChanged;
            InputTimerViewModelComponent.OnInputMinutesChanged -= MinutesInputChanged;
            InputTimerViewModelComponent.OnInputSecondsChanged -= SecondsInputChanged;

            if (_navigationStore.CurrentViewModel is not MetroPlusActiveViewModel)
            {
                _metroPlusModel.Dispose();
            }

            _metroPlusModel = null;
            _audioMaster = null;

            BpmStartInputComponentViewModel = null;
            BpmStopInputComponentViewModel = null;
            InputTimerViewModelComponent = null;

            var command = MetroStartCommand as MetroStartCommand;
            command?.Dispose();

            base.Dispose();
        }


    }
}
