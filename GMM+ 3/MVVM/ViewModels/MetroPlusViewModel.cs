using GMM__3.Commands;
using GMM__3.Core;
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

		public InputViewModelComponent BpmStartInputComponentViewModel { get; set; }
		public InputViewModelComponent BpmStopInputComponentViewModel { get; set; }

        public int StartBpmValue { get; set; }
        public int StopBpmValue { get; set; }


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

        public MetroPlusViewModel()
        {
			BpmStartInputComponentViewModel = new InputViewModelComponent("START BPM");
			BpmStopInputComponentViewModel = new InputViewModelComponent("STOP BPM");

            BpmStartInputComponentViewModel.OnInputChanged += StartInputChanged;
            BpmStopInputComponentViewModel.OnInputChanged += StopInputChanged;

			TimerOpacity = 0.3;
			TimerText = "TIMER";

			MetroStartCommand = new MetroStartCommand(this, StartCommandFlag);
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

		public void StartCommandFlag()
		{
			BpmStartInputComponentViewModel.InputText = StartBpmValue.ToString();
			BpmStopInputComponentViewModel.InputText= ((StartBpmValue) + 1).ToString();
		}


    }
}
