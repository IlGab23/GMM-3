using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using GMM__3.MVVM.Models;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using System;
using System.Collections.Generic;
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
        public InputViewModelComponent BpmStartInputComponentViewModel { get; set; }
        public InputViewModelComponent BpmStopInputComponentViewModel { get; set; }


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


        private string _timerText;

        public string TimerText
        {
            get { return _timerText; }
            set
            {
                _timerText = value;
                OnPropertyChanged();
            }
        }

        private double _timerOpacity;

        public double TimerOpacity
        {
            get { return _timerOpacity; }
            set
            {
                _timerOpacity = value;
                OnPropertyChanged();
            }
        }

        public ICommand MetroStartCommand { get; }

        public MetroPlusViewModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster)
        {
            _metroStopFlag = metroStopFlag;
            _bpmStore = bpmStore;
            _metroPlusModel = new MetroPlusModel(_bpmStore, metroStopFlag, audioMaster);

            BpmStartInputComponentViewModel = new InputViewModelComponent("START BPM");
            BpmStopInputComponentViewModel = new InputViewModelComponent("STOP BPM");

            BpmStartInputComponentViewModel.OnInputChanged += StartInputChanged;
            BpmStopInputComponentViewModel.OnInputChanged += StopInputChanged;

            TimerOpacity = 0.3;
            TimerText = "TIMER";

            MetroStartCommand = new MetroStartCommand(this, _metroStopFlag);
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

        public override void StartCommandFlag()
        {
            BpmStartInputComponentViewModel.InputText = StartBpmValue.ToString();
            BpmStopInputComponentViewModel.InputText = StopBpmValue.ToString();

            _bpmStore.StartStopBPMChangedEventFlag(StartBpmValue, StopBpmValue);
        }

        public override void Dispose()
        {
            BpmStartInputComponentViewModel.OnInputChanged -= StartInputChanged;
            BpmStopInputComponentViewModel.OnInputChanged -= StopInputChanged;

            _metroPlusModel = null;

            BpmStartInputComponentViewModel = null;
            BpmStopInputComponentViewModel = null;

            base.Dispose();
        }


    }
}
