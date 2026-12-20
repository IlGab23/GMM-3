using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Events
{
    class SoundStore
    {
        public event Action<byte[]> SoundChanged;

        private Dictionary<string, byte[]> _soundResources;

        public SoundStore()
        {
            _soundResources = new Dictionary<string, byte[]>();
            LoadSoundResources();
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

        public void ChangeSound(string soundResourceName)
        {
            if(!_soundResources.TryGetValue(soundResourceName, out byte[]? soundResource))
            {
                soundResource = _soundResources[soundResourceName];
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
    }
}
