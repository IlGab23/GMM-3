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
using System.Windows.Media;

namespace GMM__3.MVVM.ViewModels
{
    class MetroClassicViewModel : ViewModelBase
    {

        public InputViewModelComponent InputComponentViewModel { get; set; }

        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;

        private MetroClassicModel _metroClassicModel;

        public int BpmValue { get; set; }

        private string _cronMinutes = "00";

        public string cronMinutes
        {
            get { return _cronMinutes; }
            set
            {
                _cronMinutes = value;
                OnPropertyChanged();
            }
        }

        private string _cronSeconds = "00";

        public string cronSeconds
        {
            get { return _cronSeconds; }
            set
            {
                _cronSeconds = value;
                OnPropertyChanged();
            }
        }

        private string _cronMilliseconds = "000";

        public string cronMilliseconds
        {
            get { return _cronMilliseconds; }
            set
            {
                _cronMilliseconds = value;
                OnPropertyChanged();
            }
        }


        public ICommand MetroStartCommand { get; set; }
        public ICommand MetroStopCommand { get; set; }



        public MetroClassicViewModel(BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster)
        {
            _metroStopFlag = metroStopFlag;

            _bpmStore = bpmStore;

            _metroClassicModel = new MetroClassicModel(_bpmStore, metroStopFlag, audioMaster);

            InputComponentViewModel = new InputViewModelComponent("BPM");
            InputComponentViewModel.OnInputChanged += InputChanged;

            MetroStartCommand = new MetroStartCommand(this, _metroStopFlag);
            MetroStopCommand = new MetroStopCommand(_metroStopFlag);
        }


        ~MetroClassicViewModel()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }


        private void InputChanged(string obj)
        {
            int.TryParse(obj, out int objConverted);

            BpmValue = objConverted < 40 ? 40 : objConverted;

        }

        public override void StartCommandFlag()
        {
            InputComponentViewModel.InputText = BpmValue < 40 ? 40.ToString() : BpmValue.ToString();
            _bpmStore.BPMChangedEventFlag(BpmValue);
        }

        public override void Dispose()
        {
            InputComponentViewModel.OnInputChanged -= InputChanged;

            InputComponentViewModel = null;
            _metroClassicModel.Dispose();
            _metroClassicModel = null;
            _metroStopFlag.ChangeMetroRunningState(false);

            var command = MetroStartCommand as MetroStartCommand;
            command?.Dispose();

            base.Dispose();
        }
    }
}
