using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using NAudio.Gui;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class PresetsViewModelComponent : ViewModelBase
    {

        public event Action? SavePresetCall;
        public event Action? LoadPresetCall;

        private readonly PresetStore _presetStore;

        private string _inputText = string.Empty;
        public string InputText
        {
            get { return _inputText; }
            set
            {
                if (_inputText == value) return;
                _inputText = value;
                PlaceHolderVisibility = string.IsNullOrEmpty(_inputText) ? Visibility.Visible : Visibility.Hidden;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSave));
            }
        }

        private Visibility _placeHolderVisibility = Visibility.Visible;
        public Visibility PlaceHolderVisibility
        {
            get { return _placeHolderVisibility; }
            set
            {
                if (_placeHolderVisibility == value) return;
                _placeHolderVisibility = value;
                OnPropertyChanged();
            }
        }

        private bool _isMetroDataValid;
        public bool IsMetroDataValid
        {
            get => _isMetroDataValid;
            set
            {
                if (_isMetroDataValid == value) return;
                _isMetroDataValid = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanSave));
            }
        }

        public bool CanSave => IsMetroDataValid && !string.IsNullOrWhiteSpace(InputText);

        public ICommand? SavePresetCommand { get; set; }
        public ICommand? LoadPresetCommand { get; set; }

        public PresetsViewModelComponent(PresetStore presetStore)
        {
            _presetStore = presetStore;

            SavePresetCommand = new SavePresetCommand(this);
            LoadPresetCommand = new LoadPresetCommand(this);
        }

        public void SaveNewPreset()
        {
            SavePresetCall?.Invoke();
        }
        public void LoadPreset() 
        {
            LoadPresetCall?.Invoke();
        }
    }
}
