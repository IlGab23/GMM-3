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
using System.Windows.Media;

namespace GMM__3.MVVM.ViewModels
{
    class MetroClassicViewModel : ViewModelBase
    {

        public InputViewModelComponent InputComponentViewModel { get; }

        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;

        private MetroClassicModel _metroClassicModel;

        

        public int BpmValue { get; set; }

        private string _cronText;

        public string CronText
        {
            get { return _cronText; }
            set 
            {
                _cronText = value;
                OnPropertyChanged();
            }
        }

        private double _cronOpacity;

        public double CronOpacity
        {
            get { return _cronOpacity; }
            set 
            {
                _cronOpacity = value;
                OnPropertyChanged();
            }
        }

        public ICommand MetroStartCommand { get; }
        public ICommand MetroStopCommand { get; }



        public MetroClassicViewModel(BpmStore bpmStore, MetroStopFlag metroStopFlag)
        {
            _metroStopFlag = metroStopFlag;

            _bpmStore = bpmStore;

            _metroClassicModel = new MetroClassicModel(_bpmStore, metroStopFlag);

            InputComponentViewModel = new InputViewModelComponent("BPM");
            InputComponentViewModel.OnInputChanged += InputChanged;
            CronOpacity = 0.3;
            CronText = "CRON";

            MetroStartCommand = new MetroStartCommand(this, StartCommandFlag, _metroStopFlag);
            MetroStopCommand = new MetroStopCommand(_metroStopFlag);
        }


        private void InputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);

            BpmValue = objConverted < 40 ? 40 : objConverted;

        }

        public void StartCommandFlag()
        {
            InputComponentViewModel.InputText = BpmValue < 40 ? 40.ToString() : BpmValue.ToString();
            _bpmStore.BPMChangedEventFlag(BpmValue);
        }
    }
}
