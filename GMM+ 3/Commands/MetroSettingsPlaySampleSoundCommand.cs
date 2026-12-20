using GMM__3.Core;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Commands
{
    internal class MetroSettingsPlaySampleSoundCommand : CommandBase
    {

        private ViewModelBase _viewModel;
        private readonly AudioMaster _audioMaster;

        public MetroSettingsPlaySampleSoundCommand(ViewModelBase viewModel, AudioMaster audioMaster)
        {
            _viewModel = viewModel;
            _audioMaster = audioMaster;
        }

        public override bool CanExecute(object? parameter)
        {
            bool soundSelected = false;
            if(_viewModel is SettingMetroSoundViewModelComponent component)
            {
                soundSelected = !string.IsNullOrWhiteSpace(component.SelectedSound);
            }
            return soundSelected && base.CanExecute(parameter);
        }
        public override void Execute(object? parameter)
        {
            _audioMaster.PlayOneShot();
        }
    }
}
