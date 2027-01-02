using GMM__3.Core;
using GMM__3.Events;
using GMM__3.MVVM.ViewModels;
using System.Windows;

namespace GMM__3
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        NavigationStore _navigationStore;
        BpmStore _bpmStore;
        MetroStopFlag _metroStopFlag;
        SoundStore _soundStore;
        SettingsStore _settingsStore;
        PresetStore _presetStore;
        BpmFinderStore _bpmFinderStore;

        AudioMaster _audioMaster;

        // TEMPORARY: Manual language switch for testing ("it" or "en").
        // This will be removed once the Localization helper and the Settings language selector are implemented.
        private const string TempLanguage = "it";

        public App()
        {
            _navigationStore = new NavigationStore();
            _bpmStore = new BpmStore();
            _metroStopFlag = new MetroStopFlag();
            _soundStore = new SoundStore();
            _settingsStore = new SettingsStore();
            _presetStore = new PresetStore();
            _bpmFinderStore = new BpmFinderStore();

            _audioMaster = new AudioMaster(_soundStore);
            _audioMaster.Volume = _settingsStore.MasterVolume;
            _audioMaster.AudioDeviceId = _settingsStore.AudioDeviceId;
            _soundStore.ChangeSound(_settingsStore.SelectedSoundName);
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            ApplyTemporaryLanguage(TempLanguage);

            _navigationStore.CurrentViewModel = new MetroClassicViewModel(_bpmStore, _metroStopFlag, _audioMaster, _presetStore, _navigationStore);
            _navigationStore.MetroTypeHeaderStr = "Menu_Classic";

            MainWindow = new MainWindow()
            {
                DataContext = new MainWindowViewModel(_navigationStore, _bpmStore, _metroStopFlag, _audioMaster, _soundStore, _settingsStore, _presetStore, _bpmFinderStore)
            };
            MainWindow.Show();

            base.OnStartup(e);
        }

        // TEMPORARY: Swaps the active localization ResourceDictionary at startup.
        private void ApplyTemporaryLanguage(string languageCode)
        {
            var dictionaries = Resources.MergedDictionaries;
            var existingLangDict = dictionaries.FirstOrDefault(d =>
                d.Source != null && d.Source.OriginalString.StartsWith("Localization/Strings.", StringComparison.OrdinalIgnoreCase));

            if (existingLangDict != null)
                dictionaries.Remove(existingLangDict);

            string uri = languageCode.Equals("en", StringComparison.OrdinalIgnoreCase)
                ? "Localization/Strings.en.xaml"
                : "Localization/Strings.it.xaml";

            dictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Relative) });
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _navigationStore.CurrentViewModel?.Dispose();
            _audioMaster.Dispose();

            base.OnExit(e);
        }
    }

}
