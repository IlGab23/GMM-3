using GMM__3.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class InputViewModelComponent : ViewModelBase
    {
		private string _placeHolder;

		public string PlaceHolder
		{
			get { return _placeHolder; }
			set 
			{
				_placeHolder = value;
				OnPropertyChanged();
			}
		}

		private string _inputText;

		public string InputText
		{
			get { return _inputText; }
			set 
			{
				_inputText = int.TryParse(value, out int convertedValue) ? value : "";
				PlaceHolderVisibility = String.IsNullOrEmpty(_inputText) ? Visibility.Visible : Visibility.Hidden;
			}
		}

		private System.Windows.Visibility _placeHolderVisibility;

		public System.Windows.Visibility PlaceHolderVisibility
		{
			get { return _placeHolderVisibility; }
			set 
			{
				_placeHolderVisibility = value;
				OnPropertyChanged();
			}
		}


		public InputViewModelComponent(string placeHolder)
        {
            PlaceHolder = placeHolder;
        }
    }
}
