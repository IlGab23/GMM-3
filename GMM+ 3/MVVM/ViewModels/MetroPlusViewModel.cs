using GMM__3.Commands;
using GMM__3.Core;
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
			TimerOpacity = 0.3;
			TimerText = "TIMER";

			MetroStartCommand = new MetroStartCommand();
        }


    }
}
