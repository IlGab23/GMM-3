using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class SettingMetroSoundViewModelComponent : ViewModelBase
    {
        private readonly SoundStore _soundStore;
        private readonly AudioMaster _audioMaster;
        private readonly SettingsStore _settingsStore;

        public ObservableCollection<string> AvailableSounds { get; } = new();

        private string _selectedSound;

        public string SelectedSound
        {
            get => _selectedSound;
            set {
                if (_selectedSound == value || string.IsNullOrEmpty(value)) return;
                _selectedSound = value;
                OnPropertyChanged();

                _soundStore.ChangeSound(value);
                _settingsStore.SelectedSoundName = value;
            }
        }



        public ICommand PlaySampleSoundCommand { get; set; }
        public ICommand BrowseSoundCommand { get; set; }

        public SettingMetroSoundViewModelComponent(SoundStore soundStore, AudioMaster audioMaster, SettingsStore settingsStore)
        {
            _soundStore = soundStore;
            _audioMaster = audioMaster;
            _settingsStore = settingsStore;

            AvailableSounds = new ObservableCollection<string>(_soundStore.GetSoundResourcesNames());
            SelectedSound = _settingsStore.SelectedSoundName;

            PlaySampleSoundCommand = new MetroSettingsPlaySampleSoundCommand(this, _audioMaster);
        }
    }
}
