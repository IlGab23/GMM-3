using GMM__3.records;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Events
{
    class SoundStore
    {
        public event Action<byte[]>? SoundChanged;
        public event Action<string?>? SoundImportError;

        private Dictionary<string, byte[]> _soundResources;

        public SoundStore()
        {
            _soundResources = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            LoadSoundResources();
            LoadCustomSoundResources();
        }

        private void LoadSoundResources()
        {
            var resourceProperties = typeof(Properties.Resources).GetProperties(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (var property in resourceProperties)
            {
                if (property.Name.Contains("bep", StringComparison.OrdinalIgnoreCase)) // Controllo sul nome del file [contiene bep]
                {
                    var resource = Properties.Resources.ResourceManager.GetObject(property.Name) as byte[];
                    if (resource != null)
                    {
                        string soundName = property.Name;
                        _soundResources.Add(soundName, resource);
                    }
                }
            }
        }

        private void LoadCustomSoundResources()
        {
            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GMM+ 3", "CustomSounds");
            if (!Directory.Exists(folderPath))
                return;

            foreach (string file in Directory.GetFiles(folderPath, "*.wav"))
            {
                try
                {
                    string fileName = Path.GetFileNameWithoutExtension(file);
                    if (!_soundResources.ContainsKey(fileName))
                    {
                        _soundResources.Add(fileName, File.ReadAllBytes(file));
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[SoundStore] Errore caricamento {file}: {ex.Message}");
                }

            }
        }

        public void ChangeSound(string soundResourceName)
        {
            if (!_soundResources.TryGetValue(soundResourceName, out byte[]? soundResource))
            {
                soundResource = _soundResources.Values.FirstOrDefault();
            }

            if (soundResource != null)
            {
                SoundChanged?.Invoke(soundResource);
            }
        }

        public List<string> GetSoundResourcesNames()
        {
            List<string> soundResourcesNames = new List<string>();

            foreach (string soundName in _soundResources.Keys)
            {
                soundResourcesNames.Add(soundName);
            }

            return soundResourcesNames;
        }

        public ImportSoundResultRecord ImportCustomSound(string soundFilePath)
        {
            ImportSoundResultRecord result = ImportSoundResultRecords.CAN_NOT_READ_FILE;
            try
            {
                if (new FileInfo(soundFilePath).Length > 2 * 1024 * 1024) // max 2 MB
                    return result = ImportSoundResultRecords.MAX_FILE_SIZE_EXCEEDED;

                using (WaveFileReader waveFileReader = new WaveFileReader(soundFilePath))
                {
                    if (waveFileReader.TotalTime.TotalMilliseconds > 250) // max 250 ms
                        return result = ImportSoundResultRecords.MAX_SOUND_DURATION_EXCEEDED;
                }

                string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GMM+ 3", "CustomSounds");
                Directory.CreateDirectory(folderPath);

                string fileName = Path.GetFileNameWithoutExtension(soundFilePath);
                if (_soundResources.ContainsKey(fileName))
                    return result = ImportSoundResultRecords.FILE_NAME_ALREADY_EXISTS;

                string toCopyPath = Path.Combine(folderPath, Path.GetFileName(soundFilePath));
                File.Copy(soundFilePath, toCopyPath, overwrite: true);

                _soundResources.Add(fileName, File.ReadAllBytes(toCopyPath));

                return result = new ImportSoundResultRecord(null, fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SoundStore]An error as occurred while tring to read imported sound: {ex.Message}");
                return result = ImportSoundResultRecords.CAN_NOT_READ_FILE;
            }
            finally
            {
                SoundImportError?.Invoke(result.ErrorMessage);
            }
        }
    }
}
