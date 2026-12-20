using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class SettingMetroAudioAndVolumeViewModelComponent : ViewModelBase
    {
        private readonly AudioMaster _audioMaster;
        private readonly SettingsStore _settingsStore;

        public SettingMetroAudioAndVolumeViewModelComponent(AudioMaster audioMaster, SettingsStore settingsStore)
        {
            _audioMaster = audioMaster;
            _settingsStore = settingsStore;
        }
    }
}
