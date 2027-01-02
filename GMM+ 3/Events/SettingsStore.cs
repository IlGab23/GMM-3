using GMM__3.Core;
using GMM__3.Enums;
using Newtonsoft.Json;
using System.IO;

namespace GMM__3.Events
{
    internal class SettingsStore
    {

        public event Action<bool>? ChangesMade;
        public event Action<bool>? ChangesSaved;

        private readonly string _settingsFilePath;

        private bool _isLoading;

        [JsonIgnore]
        public bool IsLoaded { get; private set; }

        private string _selectedSoundName = "bep";
        public string SelectedSoundName
        {
            get => _selectedSoundName;
            set => SetAndSave(ref _selectedSoundName, value);
        }

        private int _masterVolume = 100;
        public int MasterVolume
        {
            get => _masterVolume;
            set => SetAndSave(ref _masterVolume, Math.Clamp(value, 0, 100));
        }

        private string? _audioDeviceId = null;
        public string? AudioDeviceId
        {
            get => _audioDeviceId;
            set => SetAndSave(ref _audioDeviceId, value);
        }

        private PlusStopBehaviorEnum _plusStopBehavior = PlusStopBehaviorEnum.ResetFields;
        public PlusStopBehaviorEnum PlusStopBehavior
        {
            get => _plusStopBehavior;
            set => SetAndSave(ref _plusStopBehavior, value);
        }

        private string _language = "en";
        public string Language
        {
            get => _language;
            set => SetAndSave(ref _language, value);
        }

        private void SetAndSave<T>(ref T field, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;
            ChangesMade?.Invoke(true);

            field = value;

            if (!_isLoading)
            {
                bool saved = JsonProvider.Save(_settingsFilePath, this);
                ChangesSaved?.Invoke(saved);
            }

        }

        public SettingsStore()
        {
            string appDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GMM+ 3");

            Directory.CreateDirectory(appDir);
            _settingsFilePath = Path.Combine(appDir, "settings.json");

            _isLoading = true;
            try
            {
                IsLoaded = JsonProvider.Load(_settingsFilePath, this);
            }
            finally { _isLoading = false; }
        }

    }
}
