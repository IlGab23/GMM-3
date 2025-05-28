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

        private List<byte[]> _soundResources;

        public SoundStore()
        {
            _soundResources = new List<byte[]>();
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
                        _soundResources.Add(resource);
                    }
                }
            }
        }

        public void ChangeSound(int soundResourceValue)
        {
            var soundResource = _soundResources[soundResourceValue];
            if (soundResource != null)
            {
                SoundChanged?.Invoke(soundResource);
            }
        }
    }
}
