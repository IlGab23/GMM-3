using GMM__3.Core;
using GMM__3.Events;
using GMM__3.MVVM.ViewModels;
using GMM__3.MVVM.Views;
using System.Configuration;
using System.Data;
using System.Diagnostics;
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
            _navigationStore.CurrentViewModel = new MetroClassicViewModel(_bpmStore, _metroStopFlag, _audioMaster, _presetStore, _navigationStore);
            _navigationStore.MetroTypeHeaderStr = "Classico";

            MainWindow = new MainWindow()
            {
                DataContext = new MainWindowViewModel(_navigationStore, _bpmStore, _metroStopFlag, _audioMaster, _soundStore, _settingsStore, _presetStore, _bpmFinderStore)
            };
            MainWindow.Show();

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _navigationStore.CurrentViewModel?.Dispose();
            _audioMaster.Dispose();

            base.OnExit(e);
        }
    }

}
