using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MetroPlusActiveViewModel : ViewModelBase
    {

		private int _bpmValue;
		private readonly MetroStopFlag _metroStopFlag;

		public int BpmValue
		{
			get { return _bpmValue; }
			set 
			{
				_bpmValue = value;
				OnPropertyChanged();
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

		public ICommand MetroResumeCommand { get; }
		public ICommand MetroPauseCommand { get; }
		public ICommand MetroStopCommand { get; }

        public MetroPlusActiveViewModel(MetroStopFlag metroStopFlag)
        {
            _metroStopFlag = metroStopFlag;
            TimerOpacity = 0.3;
            TimerText = "TIMER";

            MetroResumeCommand = new MetroResumeCommand();
            MetroPauseCommand = new MetroPauseCommand();
            MetroStopCommand = new MetroStopCommand(_metroStopFlag);
        }


    }
}
