using GMM__3.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    class InputTimerViewModelComponent : ViewModelBase
    {
        public event Action<string>? OnInputMinutesChanged;
        public event Action<string>? OnInputSecondsChanged;

        private System.Windows.Visibility _placeHolderMinutesVisibility;
        public System.Windows.Visibility PlaceHolderMinutesVisibility
        {
            get { return _placeHolderMinutesVisibility; }
            set { _placeHolderMinutesVisibility = value; OnPropertyChanged(); }
        }

        private System.Windows.Visibility _placeHolderSecondsVisibility;
        public System.Windows.Visibility PlaceHolderSecondsVisibility
        {
            get { return _placeHolderSecondsVisibility; }
            set { _placeHolderSecondsVisibility = value; OnPropertyChanged(); }
        }

        private string _inputMinutesText = string.Empty;
        public string InputMinutesText
        {
            get { return _inputMinutesText; }
            set
            {
                if (int.TryParse(value, out int convertedValue))
                {
                    if (convertedValue >= 0 && convertedValue <= 59)
                    {
                        _inputMinutesText = value;
                    }
                    else
                    {
                        _inputMinutesText = "";
                    }
                }
                else
                {
                    _inputMinutesText = "";
                }
                PlaceHolderMinutesVisibility = String.IsNullOrEmpty(_inputMinutesText) ? System.Windows.Visibility.Visible : System.Windows.Visibility.Hidden;
                OnInputMinutesChanged?.Invoke(_inputMinutesText);
                OnPropertyChanged();
            }
        }

        private string _inputSecondsText = string.Empty;
        public string InputSecondsText 
        {
            get { return _inputSecondsText; }
            set
            {
                if (int.TryParse(value, out int convertedValue))
                {
                    if (convertedValue >= 0 && convertedValue <= 59)
                    {
                        _inputSecondsText = value;
                    }
                    else
                    {
                        _inputSecondsText = "";
                    }
                }
                else
                {
                    _inputSecondsText = "";
                }
                PlaceHolderSecondsVisibility = String.IsNullOrEmpty(_inputSecondsText) ? System.Windows.Visibility.Visible : System.Windows.Visibility.Hidden;
                OnInputSecondsChanged?.Invoke(_inputSecondsText);
                OnPropertyChanged();
            }
        }

        private bool _isInput = false;
        public bool IsInput
        {
            get { return _isInput; }
            set
            {
                _isInput = value;
                OnPropertyChanged();
            }
        }

        public InputTimerViewModelComponent(bool isInput, string? minutes, string? seconds)
        {
            IsInput = isInput;
            if (!string.IsNullOrEmpty(minutes) && !string.IsNullOrEmpty(seconds))
            {
                InputMinutesText = minutes;
                InputSecondsText = seconds;
            }
        }
    }
}
