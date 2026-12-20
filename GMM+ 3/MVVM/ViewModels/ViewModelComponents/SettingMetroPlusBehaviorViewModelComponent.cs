using GMM__3.Core;
using GMM__3.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.ViewModels.ViewModelComponents
{
    internal class SettingMetroPlusBehaviorViewModelComponent : ViewModelBase
    {
        private readonly SettingsStore _settingsStore;

        public SettingMetroPlusBehaviorViewModelComponent(SettingsStore settingsStore)
        {
            _settingsStore = settingsStore;
        }
    }
}
