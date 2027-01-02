using GMM__3.Core;
using GMM__3.Events;
using GMM__3.records;
using System.Collections.ObjectModel;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class SettingMetroLanguageViewModelComponent : ViewModelBase
    {
        private readonly SettingsStore _settingsStore;

        public ObservableCollection<LanguageItemRecord> AvailableLangs { get; }

        private LanguageItemRecord? _selectedLang;
        public LanguageItemRecord? SelectedLang
        {
            get => _selectedLang;
            set
            {
                if (_selectedLang == value || value == null) return;
                _selectedLang = value;
                OnPropertyChanged();

                Loc.SetLanguage(value.Code);
                _settingsStore.Language = value.Code;
            }
        }

        public SettingMetroLanguageViewModelComponent(SettingsStore settingsStore)
        {
            _settingsStore = settingsStore;

            AvailableLangs = new ObservableCollection<LanguageItemRecord>
            {
                new LanguageItemRecord("it", Loc.Get("Settings_Language_Italian")),
                new LanguageItemRecord("en", Loc.Get("Settings_Language_English"))
            };

            _selectedLang = AvailableLangs.FirstOrDefault(l =>
                l.Code.Equals(_settingsStore.Language, StringComparison.OrdinalIgnoreCase))
                ?? AvailableLangs.FirstOrDefault();
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
