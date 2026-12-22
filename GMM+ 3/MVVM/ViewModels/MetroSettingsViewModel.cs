using GMM__3.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using GMM__3.Events;

namespace GMM__3.MVVM.ViewModels
{
    internal class MetroSettingsViewModel : ViewModelBase
    {
        public SettingMetroSoundViewModelComponent SettingMetroSoundComponentViewModel { get; set; }
        public SettingMetroAudioAndVolumeViewModelComponent SettingMetroAudioVolumeComponentViewModel { get; set; }
        public SettingMetroPlusBehaviorViewModelComponent SettingMetroPlusBehaviorComponentViewModel { get; set; }

        private readonly SoundStore _soundStore;
        private readonly AudioMaster _audioMaster;
        private readonly SettingsStore _settingsStore;

        public MetroSettingsViewModel(SoundStore soundStore, AudioMaster audioMaster, SettingsStore settingsStore)
        {
            _soundStore = soundStore;
            _audioMaster = audioMaster;
            _settingsStore = settingsStore;

            SettingMetroSoundComponentViewModel = new SettingMetroSoundViewModelComponent(_soundStore, _audioMaster, _settingsStore); // TODO: Verificare che vengano disposed
            SettingMetroAudioVolumeComponentViewModel = new SettingMetroAudioAndVolumeViewModelComponent(_audioMaster, _settingsStore);
            SettingMetroPlusBehaviorComponentViewModel = new SettingMetroPlusBehaviorViewModelComponent(_settingsStore);
        }

        public override void Dispose()
        {
            _audioMaster.Stop();

            SettingMetroSoundComponentViewModel.Dispose();
            SettingMetroAudioVolumeComponentViewModel.Dispose();
            SettingMetroPlusBehaviorComponentViewModel.Dispose();

            base.Dispose();
        }
    }
}
