using GMM__3.Core;
using GMM__3.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class InputViewModelComponent : ViewModelBase
    {

        public event Action<string>? OnInputChanged;

        private string _placeHolder = string.Empty;

        public string PlaceHolder
        {
            get { return _placeHolder; }
            set
            {
                _placeHolder = value;
                OnPropertyChanged();
            }
        }

        private string _inputText = string.Empty;

        public string InputText
        {
            get { return _inputText; }
            set
            {
                if (int.TryParse(value, out int convertedValue))
                {
                    if (PlaceHolder == "BPM" || PlaceHolder == "START BPM" || PlaceHolder == "STOP BPM")
                    {
                        if (convertedValue <= 240)
                        {
                            _inputText = value;
                        }
                        else { _inputText = "240"; }
                    } else { _inputText = value; }

                }
                else { _inputText = ""; }
                PlaceHolderVisibility = String.IsNullOrEmpty(_inputText) ? Visibility.Visible : Visibility.Hidden;
                OnInputChanged?.Invoke(_inputText);
                OnPropertyChanged();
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

        ~InputViewModelComponent()
        {
            Debug.WriteLine($"DISPOSED: {this}");
        }
    }
}
