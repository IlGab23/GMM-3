using GMM__3.Core;
using GMM__3.Enums;
using GMM__3.records;
using NAudio.SoundFont;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Events
{
    class PresetStore
    {

        public event Action<List<PresetBaseRecord>>? PresetsChanged;
        public event Action<bool>? PresetSaved;

        public List<PresetBaseRecord> Presets { get; set; }
        private string presetPath;
        private string filePath = string.Empty;

        public PresetStore()
        {
            Presets = new List<PresetBaseRecord>();


            presetPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GMM+ 3", "Presets");
            Directory.CreateDirectory(presetPath);
        }

        public List<PresetBaseRecord> LoadPresets(PresetMetroTypeEnum metroType)
        {
            Presets.Clear();
            filePath = Path.Combine(presetPath, metroType.ToString() + "Preset.json");

            if (metroType == PresetMetroTypeEnum.Classic)
            {
                var loaded = new List<PresetClassicRecord>();
                JsonProvider.Load(filePath, loaded);

                foreach (var item in loaded)
                {
                    Presets.Add(item);
                }
            }
            else
            {
                var loaded = new List<PresetPlusRecord>();
                JsonProvider.Load(filePath, loaded);

                foreach (var item in loaded)
                {
                    Presets.Add(item);
                }
            }

            return Presets;
        }

        public void AdjustPresetList(int newPos, PresetBaseRecord? selectedPreset)
        {
            if (selectedPreset == null) return;

            int oldIndex = Presets.IndexOf(selectedPreset);
            int targetIndex = newPos - 1;

            if (oldIndex >= 0 && targetIndex >= 0 && targetIndex < Presets.Count && oldIndex != targetIndex)
            {
                Presets.RemoveAt(oldIndex);
                Presets.Insert(targetIndex, selectedPreset);
                RecalculatePresetIndexes(Math.Min(oldIndex, targetIndex));
                SavePresets();
            }
        }

        public void SyncStoreList(List<PresetBaseRecord> NewPresetList)
        {
            Presets = new List<PresetBaseRecord>(NewPresetList);

        }

        private void RecalculatePresetIndexes(int posChanged)
        {
            int listCount = Presets.Count;
            for(int i = posChanged; i < listCount; i++)
            {
                Presets[i] = Presets[i] with { PresetCount = i + 1 };
            }
        }

        public void AddPreset(PresetMetroTypeEnum metroType, PresetBaseRecord newPreset)
        {
            LoadPresets(metroType);
            Presets.Add(newPreset with { PresetCount = Presets.Count + 1 });
            bool saved = SavePresets();
            PresetSaved?.Invoke(saved);
        }

        public void RemovePreset(int pos)
        {
            int index = pos - 1;
            if (index < 0 || index >= Presets.Count) return;

            Presets.RemoveAt(index);
            RecalculatePresetIndexes(index);
            SavePresets();
        }

        public bool SavePresets()
        {
            if (string.IsNullOrWhiteSpace(filePath)) return false;

            bool saved = JsonProvider.Save(filePath, Presets);
            PresetsChanged?.Invoke(Presets);
            return saved;
        }
    }
}
