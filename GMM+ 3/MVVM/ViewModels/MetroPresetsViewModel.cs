using GMM__3.Commands;
using GMM__3.Core;
using GMM__3.Enums;
using GMM__3.Events;
using GMM__3.MVVM.ViewModels.ViewModelComponents;
using GMM__3.records;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace GMM__3.MVVM.ViewModels
{
    internal class MetroPresetsViewModel : ViewModelBase
    {
        private readonly Action<PresetBaseRecord?> _onReturn;
        public PresetCountSelectorViewModelComponent PresetCountComponent { get; }
        public RhythmPatternViewModelComponent RhythmPatternComponentViewModel { get; }

        private readonly PresetStore _presetStore;
        public ObservableCollection<PresetBaseRecord> Presets { get; set; }


        private PresetBaseRecord? _selectedPreset;

        public PresetBaseRecord? SelectedPreset
        {
            get { return _selectedPreset; }
            set
            {
                _selectedPreset = value;
                OnPropertyChanged();

                if (_selectedPreset != null)
                {
                    int index = Presets.IndexOf(_selectedPreset);
                    if (index >= 0)
                        PresetCountComponent.CardSelected(index + 1);

                    RhythmPatternComponentViewModel.PopulateDotsLists(_selectedPreset.RhythmPatternRecord);
                    RhythmPatternComponentViewModel.RhythmPreviewVisibility = Visibility.Visible;
                }
                else
                {
                    PresetCountComponent.ClearSelection();
                    RhythmPatternComponentViewModel.RhythmPreviewVisibility = Visibility.Hidden;
                }
            }
        }

        private Visibility _noSaved;

        public Visibility NoSaved
        {
            get { return _noSaved; }
            set
            {
                _noSaved = value;
                OnPropertyChanged();
            }
        }


        public ICommand ImportPresetCommand { get; set; }
        public ICommand DeletePresetCommand { get; set; }
        public ICommand FallBackPresetCommand { get; set; }

        public MetroPresetsViewModel(PresetMetroTypeEnum metroType, PresetStore presetStore, Action<PresetBaseRecord?> onReturn)
        {
            _onReturn = onReturn;
            ImportPresetCommand = new ImportPresetCommand(this);
            DeletePresetCommand = new DeletePresetCommand(this);
            FallBackPresetCommand = new FallBackPresetCommand(this);
            RhythmPatternComponentViewModel = new RhythmPatternViewModelComponent(false, 12, 12);
            RhythmPatternComponentViewModel.RhythmPreviewVisibility = Visibility.Hidden;
            _presetStore = presetStore;

            Presets = new ObservableCollection<PresetBaseRecord>(_presetStore.LoadPresets(metroType));
            NoSaved = Presets.Count > 0 ? Visibility.Collapsed : Visibility.Visible;

            PresetCountComponent = new(Presets.Count);
            PresetCountComponent.CountChanged += OnCountChanged;

            _presetStore.PresetsChanged += OnPresetsChanged_UpdateCollection;
        }

        public void FallBackToMetro()
        {
            _onReturn(null);
        }

        public void FallBackWithPreset()
        {
            _onReturn(_selectedPreset);
        }

        private void OnCountChanged(int pos)
        {
            _presetStore.AdjustPresetList(pos, SelectedPreset);
        }

        private void OnPresetsChanged_UpdateCollection(List<PresetBaseRecord> NewCollection)
        {
            int selectedIndex = int.TryParse(PresetCountComponent.Pos, out int pos) ? pos - 1 : -1;

            Presets.Clear();
            foreach (var item in NewCollection)
            {
                Presets.Add(item);
            }
            PresetCountComponent.MaxCount = Presets.Count;
            NoSaved = Presets.Count > 0 ? Visibility.Collapsed : Visibility.Visible;

            if (selectedIndex >= 0 && selectedIndex < Presets.Count)
            {
                SelectedPreset = Presets[selectedIndex];
            }
            else
            {
                SelectedPreset = null;
                PresetCountComponent.ClearSelection();
            }

        }

        public void RemovePreset()
        {
            if (_selectedPreset == null) return;

            _presetStore.RemovePreset(_selectedPreset.PresetCount);
        }

        public override void Dispose()
        {
            _presetStore.PresetsChanged -= OnPresetsChanged_UpdateCollection;
            base.Dispose();
        }
    }
}
