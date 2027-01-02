using GMM__3.Core;
using GMM__3.Events;
using GMM__3.records;
using System.Collections.ObjectModel;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class SettingMetroAudioAndVolumeViewModelComponent : ViewModelBase
    {
        private readonly AudioMaster _audioMaster;
        private readonly SettingsStore _settingsStore;

        private int _volumePercentage;

        public int VolumePercentage
        {
            get { return _volumePercentage; }
            set
            {
                if (_volumePercentage == value) return;
                _volumePercentage = value;
                OnPropertyChanged();

                _audioMaster.Volume = value;
                _settingsStore.MasterVolume = value;
            }
        }

        public ObservableCollection<AudioDeviceItemRecord> AvailableDevices { get; }

        private AudioDeviceItemRecord? _selectedDevice;

        public AudioDeviceItemRecord? SelectedDevice
        {
            get { return _selectedDevice; }
            set
            {
                if (_selectedDevice == value || value == null) return;
                _selectedDevice = value;
                OnPropertyChanged();

                _audioMaster.AudioDeviceId = value.Id;
                _settingsStore.AudioDeviceId = value.Id;

            }
        }


        public SettingMetroAudioAndVolumeViewModelComponent(AudioMaster audioMaster, SettingsStore settingsStore)
        {
            _audioMaster = audioMaster;
            _settingsStore = settingsStore;

            _volumePercentage = _settingsStore.MasterVolume;

            AvailableDevices = new ObservableCollection<AudioDeviceItemRecord>(_audioMaster.GetOutputDevices());

            _selectedDevice = AvailableDevices.FirstOrDefault(d => d.Id == _settingsStore.AudioDeviceId) ?? AvailableDevices.FirstOrDefault();

            Loc.LanguageChanged += OnLanguageChanged;
        }

        private void OnLanguageChanged()
        {
            if (AvailableDevices.Count == 0 || AvailableDevices[0].Id != null) return;

            bool isDefaultSelected = _selectedDevice?.Id == null;
            var updatedDefault = new AudioDeviceItemRecord(null, Loc.Get("Settings_Audio_WindowsDefault"));
            AvailableDevices[0] = updatedDefault;

            if (isDefaultSelected)
            {
                _selectedDevice = updatedDefault;
                OnPropertyChanged(nameof(SelectedDevice));
            }
        }

        public override void Dispose()
        {
            Loc.LanguageChanged -= OnLanguageChanged;
            base.Dispose();
        }
    }
}
