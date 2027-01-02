using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Events;
using GMM__3.records;
using System.Windows;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MainWindowViewModel : ViewModelBase
    {

        private CancellationTokenSource? _savedFadeCts;
        private CancellationTokenSource? _loadedFadeCts;
        private CancellationTokenSource? _importSoundFadeCts;
        private CancellationTokenSource? _savePresetFadeCts;

        private readonly NavigationStore _navigationStore;
        private readonly BpmStore _bpmStore;
        private readonly MetroStopFlag _metroStopFlag;
        private readonly SoundStore _soundStore;
        private readonly SettingsStore _settingsStore;
        private readonly AudioMaster _audioMaster;
        private readonly PresetStore _presetStore;
        public ViewModelBase currentViewModel => _navigationStore.CurrentViewModel;

        public bool IsClassicSelected => currentViewModel is MetroClassicViewModel;
        public bool IsPlusSelected => currentViewModel is MetroPlusViewModel || currentViewModel is MetroPlusActiveViewModel;
        public bool IsBpmFinderSelected => currentViewModel is MetroBpmFinderViewModel;
        public bool IsSettingsSelected => currentViewModel is MetroSettingsViewModel;
        public bool IsFAQSelected => currentViewModel is MetroFAQViewModel;

        private string _metroType = string.Empty;

        public string MetroType
        {
            get { return _metroType; }
            set
            {
                _metroType = value;
                OnPropertyChanged();
            }
        }

        private int _menuWidth = 0;

        public int MenuWidth
        {
            get { return _menuWidth; }
            set
            {
                _menuWidth = value;
                OnPropertyChanged();
            }
        }

        private System.Windows.Visibility _menuBtnVisibility;

        public System.Windows.Visibility MenuBtnVisibility
        {
            get { return _menuBtnVisibility; }
            set
            {
                _menuBtnVisibility = value;
                OnPropertyChanged();
            }
        }

        private System.Windows.Visibility _activeMenuBtnVisibility;

        public System.Windows.Visibility ActiveMenuBtnVisibility
        {
            get { return _activeMenuBtnVisibility; }
            set
            {
                _activeMenuBtnVisibility = value;
                OnPropertyChanged();
            }
        }

        private System.Windows.Visibility _backgroundAngleVisibility = System.Windows.Visibility.Visible;

        public System.Windows.Visibility BackgroundAngleVisibility
        {
            get { return _backgroundAngleVisibility; }
            set
            {
                _backgroundAngleVisibility = value;
                OnPropertyChanged();
            }
        }


        private int _backgroundAngleMargin;

        public int BackgroundAngleMargin
        {
            get { return _backgroundAngleMargin; }
            set
            {
                _backgroundAngleMargin = value;
                OnPropertyChanged();
            }
        }

        private Visibility _savedVisibility = Visibility.Collapsed;

        public Visibility SavedVisibility
        {
            get { return _savedVisibility; }
            set
            {
                _savedVisibility = value;
                OnPropertyChanged();
            }
        }

        private double _savedOpacity;

        public double SavedOpacity
        {
            get { return _savedOpacity; }
            set
            {
                _savedOpacity = value;
                OnPropertyChanged();
            }
        }

        private string _savedText = string.Empty;

        public string SavedText
        {
            get { return _savedText; }
            set
            {
                _savedText = value;
                OnPropertyChanged();
            }
        }

        private string _savedForeground = "#fff";

        public string SavedForeground
        {
            get { return _savedForeground; }
            set
            {
                _savedForeground = value;
                OnPropertyChanged();
            }
        }



        private Visibility _loadedVisibility = Visibility.Collapsed;

        public Visibility LoadedVisibility
        {
            get { return _loadedVisibility; }
            set
            {
                _loadedVisibility = value;
                OnPropertyChanged();
            }
        }

        private double _loadedOpacity;

        public double LoadedOpacity
        {
            get { return _loadedOpacity; }
            set
            {
                _loadedOpacity = value;
                OnPropertyChanged();
            }
        }

        private string _loadedText = string.Empty;

        public string LoadedText
        {
            get { return _loadedText; }
            set
            {
                _loadedText = value;
                OnPropertyChanged();
            }
        }

        private string _loadedForeground = "#fff";

        public string LoadedForeground
        {
            get { return _loadedForeground; }
            set
            {
                _loadedForeground = value;
                OnPropertyChanged();
            }
        }



        private Visibility _importSoundVisibility = Visibility.Collapsed;

        public Visibility ImportSoundVisibility
        {
            get { return _importSoundVisibility; }
            set
            {
                _importSoundVisibility = value;
                OnPropertyChanged();
            }
        }

        private double _importSoundOpacity;

        public double ImportSoundOpacity
        {
            get { return _importSoundOpacity; }
            set
            {
                _importSoundOpacity = value;
                OnPropertyChanged();
            }
        }

        private string _importSoundText = string.Empty;

        public string ImportSoundText
        {
            get { return _importSoundText; }
            set
            {
                _importSoundText = value;
                OnPropertyChanged();
            }
        }

        private string _importSoundForeground = "#fff";

        public string ImportSoundForeground
        {
            get { return _importSoundForeground; }
            set
            {
                _importSoundForeground = value;
                OnPropertyChanged();
            }
        }



        private Visibility _savePresetVisibility = Visibility.Collapsed;

        public Visibility SavePresetVisibility
        {
            get { return _savePresetVisibility; }
            set
            {
                _savePresetVisibility = value;
                OnPropertyChanged();
            }
        }

        private double _savePresetOpacity;

        public double SavePresetOpacity
        {
            get { return _savePresetOpacity; }
            set
            {
                _savePresetOpacity = value;
                OnPropertyChanged();
            }
        }

        private string _savePresetText = string.Empty;

        public string SavePresetText
        {
            get { return _savePresetText; }
            set
            {
                _savePresetText = value;
                OnPropertyChanged();
            }
        }

        private string _savePresetForeground = "#fff";

        public string SavePresetForeground
        {
            get { return _savePresetForeground; }
            set
            {
                _savePresetForeground = value;
                OnPropertyChanged();
            }
        }



        public ICommand SwitchToClassicCommand { get; }
        public ICommand SwitchToPlusCommand { get; }
        public ICommand SwitchToBpmfinderCommand { get; }
        public ICommand SwitchToFAQCommand { get; }
        public ICommand SwitchToSettingsCommand { get; }
        public ICommand ToggleMenuCommand { get; }


        public MainWindowViewModel(NavigationStore navigationStore, BpmStore bpmStore, MetroStopFlag metroStopFlag, AudioMaster audioMaster, SoundStore soundStore, SettingsStore settingsStore, PresetStore presetStore, BpmFinderStore bpmFinderStore)
        {
            _metroStopFlag = metroStopFlag;
            _bpmStore = bpmStore;
            _navigationStore = navigationStore;
            _soundStore = soundStore;
            _audioMaster = audioMaster;
            _settingsStore = settingsStore;
            _presetStore = presetStore;
            MetroType = Loc.Get(navigationStore.MetroTypeHeaderStr);
            _navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;

            SwitchToClassicCommand = new NavigateCommand<MetroClassicViewModel>(navigationStore, () => new MetroClassicViewModel(_bpmStore, _metroStopFlag, audioMaster, _presetStore, _navigationStore), "Menu_Classic");
            SwitchToPlusCommand = new NavigateCommand<MetroPlusViewModel>(navigationStore, () => new MetroPlusViewModel(_bpmStore, _metroStopFlag, audioMaster, _navigationStore, _settingsStore, _presetStore, null), "Menu_Plus");
            SwitchToBpmfinderCommand = new NavigateCommand<MetroBpmFinderViewModel>(navigationStore, () => new MetroBpmFinderViewModel(audioMaster, bpmFinderStore, _navigationStore, ReturnFromFinderToClassic, ReturnFromFinderToPlus), "Menu_BpmFinder");
            SwitchToSettingsCommand = new NavigateCommand<MetroSettingsViewModel>(navigationStore, () => new MetroSettingsViewModel(_soundStore, audioMaster, _settingsStore), "Menu_Settings");
            SwitchToFAQCommand = new NavigateCommand<MetroFAQViewModel>(navigationStore, () => new MetroFAQViewModel(), "Menu_Faq");
            ToggleMenuCommand = new ToggleMenuCommand(this);

            _settingsStore.ChangesMade += OnChangesMade;
            _settingsStore.ChangesSaved += OnChangesSaved;
            _presetStore.PresetSaved += OnPresetSaved;

            _soundStore.SoundImportError += OnSoundImport;
            Loc.LanguageChanged += OnLanguageChanged;

            if (_settingsStore.IsLoaded)
            {
                ShowLoadedMessage();
            }
        }

        private void ReturnFromFinderToClassic(PresetBaseRecord? classicRecord)
        {
            var navigateBack = new NavigateCommand<MetroClassicViewModel>(
                _navigationStore, () => new MetroClassicViewModel(
                    _bpmStore,
                    _metroStopFlag,
                    _audioMaster,
                    _presetStore,
                    _navigationStore,
                    classicRecord as PresetClassicRecord),
                "Menu_Classic");
            navigateBack.Execute(null);
        }
        private void ReturnFromFinderToPlus(PresetBaseRecord? record)
        {
            var plusRecord = record as PresetPlusRecord;

            var navigateBack = new NavigateCommand<MetroPlusViewModel>(
                _navigationStore, () => new MetroPlusViewModel(
                    _bpmStore,
                    _metroStopFlag,
                    _audioMaster,
                    _navigationStore,
                    _settingsStore,
                    _presetStore,
                    null,
                    plusRecord),
                "Menu_Plus");
            navigateBack.Execute(null);
        }

        private void OnCurrentViewModelChanged()
        {
            OnPropertyChanged(nameof(currentViewModel));
            OnPropertyChanged(nameof(IsClassicSelected));
            OnPropertyChanged(nameof(IsPlusSelected));
            OnPropertyChanged(nameof(IsBpmFinderSelected));
            OnPropertyChanged(nameof(IsSettingsSelected));
            OnPropertyChanged(nameof(IsFAQSelected));
            MetroType = Loc.Get(_navigationStore.MetroTypeHeaderStr);
            BackgroundAngleVisibility = (currentViewModel is MetroFAQViewModel || currentViewModel is MetroSettingsViewModel || currentViewModel is MetroPresetsViewModel || currentViewModel is MetroBpmFinderViewModel) ? System.Windows.Visibility.Hidden : System.Windows.Visibility.Visible;
        }

        private void OnLanguageChanged()
        {
            MetroType = Loc.Get(_navigationStore.MetroTypeHeaderStr);
        }

        private void OnChangesSaved(bool saved)
        {
            if (saved)
            {
                ShowSavedMessage();
            }
            else
            {
                ShowNotSavedMessage();
            }
        }

        private void OnPresetSaved(bool saved)
        {
            ShowSavePresetMessage();
        }

        private void OnChangesMade(bool changesMade)
        {
            SavedForeground = "#ffc400";
            SavedText = Loc.Get("Toast_ChangesMade");
        }

        private void OnSoundImport(string? errorMessage)
        {
            ShowImportSoundMessage(errorMessage);
        }

        private async void ShowSavedMessage()
        {
            _savedFadeCts?.Cancel();
            _savedFadeCts = new CancellationTokenSource();
            var token = _savedFadeCts.Token;

            SavedForeground = "#4CAF50";
            SavedText = Loc.Get("Toast_SettingsSaved");
            SavedVisibility = Visibility.Visible;
            SavedOpacity = 1.0f;

            try
            {
                await Task.Delay(2000, token);

                for (double op = 1.0; op >= 0.0; op -= 0.05)
                {
                    SavedOpacity = Math.Max(0, op);
                    await Task.Delay(50, token);
                }

                SavedVisibility = Visibility.Collapsed;
            }
            catch (TaskCanceledException) { }

        }

        private async void ShowNotSavedMessage()
        {
            _savedFadeCts?.Cancel();
            _savedFadeCts = new CancellationTokenSource();
            var token = _savedFadeCts.Token;

            SavedForeground = "#cf0000";
            SavedText = Loc.Get("Toast_SettingsSaveError");
            SavedVisibility = Visibility.Visible;
            SavedOpacity = 1.0f;

            try
            {
                await Task.Delay(10000, token);

                while (!token.IsCancellationRequested)
                {
                    for (double op = 1.0; op >= 0.0; op -= 0.05)
                    {
                        SavedOpacity = Math.Max(0, op);
                        await Task.Delay(50, token);
                    }

                    for (double op = 0.0; op <= 1.0; op += 0.05)
                    {
                        SavedOpacity = Math.Max(0, op);
                        await Task.Delay(50, token);
                    }
                }
            }
            catch (TaskCanceledException) { }
        }
        private async void ShowLoadedMessage()
        {
            _loadedFadeCts?.Cancel();
            _loadedFadeCts = new CancellationTokenSource();
            var token = _loadedFadeCts.Token;

            LoadedForeground = "#4CAF50";
            LoadedText = Loc.Get("Toast_SettingsLoaded");
            LoadedVisibility = Visibility.Visible;
            LoadedOpacity = 1.0f;

            try
            {
                await Task.Delay(10000, token);

                for (double op = 1.0; op >= 0.0; op -= 0.05)
                {
                    LoadedOpacity = Math.Max(0, op);
                    await Task.Delay(50, token);
                }

                LoadedVisibility = Visibility.Collapsed;
            }
            catch (TaskCanceledException) { }
        }

        private async void ShowImportSoundMessage(string? errorMessage)
        {
            _importSoundFadeCts?.Cancel();
            _importSoundFadeCts = new CancellationTokenSource();
            var token = _importSoundFadeCts.Token;

            if (errorMessage == null)
            {
                ImportSoundForeground = "#4CAF50";
                ImportSoundText = Loc.Get("Toast_SoundLoaded");
            }
            else
            {
                ImportSoundForeground = "#cf0000";
                ImportSoundText = Loc.Format("Toast_SoundErrorFormat", Loc.Get(errorMessage));
            }

            ImportSoundVisibility = Visibility.Visible;
            ImportSoundOpacity = 1.0f;

            try
            {
                await Task.Delay(10000, token);

                for (double op = 1.0; op >= 0.0; op -= 0.05)
                {
                    token.ThrowIfCancellationRequested();
                    ImportSoundOpacity = Math.Max(0, op);
                    await Task.Delay(50, token);
                }
                token.ThrowIfCancellationRequested();
                ImportSoundVisibility = Visibility.Collapsed;
            }
            catch (OperationCanceledException) { }
        }

        private async void ShowSavePresetMessage()
        {
            _savePresetFadeCts?.Cancel();
            _savePresetFadeCts = new CancellationTokenSource();
            var token = _savePresetFadeCts.Token;

            SavePresetForeground = "#4CAF50";
            SavePresetText = Loc.Get("Toast_PresetSaved");
            SavePresetVisibility = Visibility.Visible;
            SavePresetOpacity = 1.0f;

            try
            {
                await Task.Delay(10000, token);

                for (double op = 1.0; op >= 0.0; op -= 0.05)
                {
                    SavePresetOpacity = Math.Max(0, op);
                    await Task.Delay(50, token);
                }

                SavePresetVisibility = Visibility.Collapsed;
            }
            catch (TaskCanceledException) { }
        }
    }
}
