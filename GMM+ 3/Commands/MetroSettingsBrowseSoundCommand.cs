using GMM__3.Core;
using GMM__3.Events;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using GMM__3.records;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace GMM__3.Commands
{
    internal class MetroSettingsBrowseSoundCommand : CommandBase
    {
        private readonly SettingMetroSoundViewModelComponent _metroSoundViewModelComponent;
        private readonly SettingsStore _settingsStore;
        private readonly SoundStore _soundStore;

        public MetroSettingsBrowseSoundCommand(SettingMetroSoundViewModelComponent metroSoundViewModelComponent, SettingsStore settingsStore, SoundStore soundStore)
        {
            _metroSoundViewModelComponent = metroSoundViewModelComponent;
            _settingsStore = settingsStore;
            _soundStore = soundStore;
        }

        public override bool CanExecute(object? parameter)
        {
            return base.CanExecute(parameter);
        }
        public override void Execute(object? parameter)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Seleziona un suono (.wav | 48000Hz)",
                Filter = "File audio WAV (*.wav)|*.wav",
                Multiselect = false
            };

            if(dialog.ShowDialog() == true)
            {
                string selectedFilePath = dialog.FileName;
                ImportSoundResultRecord record = _soundStore.ImportCustomSound(selectedFilePath);
                if (!record.IsSuccess) return;
                _metroSoundViewModelComponent.AvailableSounds.Add(record.soundFileName!);
                _metroSoundViewModelComponent.SelectedSound = record.soundFileName!;
            }
        }
    }
}
