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

        private bool _isResetValuesSelected;

        public bool IsResetValuesSelected
        {
            get { return _isResetValuesSelected; }
            set {
                _isResetValuesSelected = value;
                OnPropertyChanged();
                if (!_isResetValuesSelected) return;

                _settingsStore.PlusStopBehavior = Enums.PlusStopBehaviorEnum.ResetFields;
            }
        }

        private bool _isKeepValuesSelected;

        public bool IsKeepValuesSelected
        {
            get { return _isKeepValuesSelected; }
            set {
                _isKeepValuesSelected = value;
                OnPropertyChanged();
                if (!_isKeepValuesSelected) return;

                _settingsStore.PlusStopBehavior = Enums.PlusStopBehaviorEnum.KeepValues;
            }
        }
        public SettingMetroPlusBehaviorViewModelComponent(SettingsStore settingsStore)
        {
            _settingsStore = settingsStore;

            if (_settingsStore.PlusStopBehavior == Enums.PlusStopBehaviorEnum.KeepValues)
                _isKeepValuesSelected = true;
            else
                _isResetValuesSelected = true;
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
