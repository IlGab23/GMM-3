using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.Core
{
    public static class JsonProvider
    {
        public static bool Load(string filePath, object obj)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    JsonConvert.PopulateObject(json, obj);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[JsonProvider] An error has occurred while tring to load {Path.GetFileName(filePath)}: {ex.Message}");
                return false;
            }
            return true;
        }

        public static bool Save(string filePath, object obj)
        {
            try
            {
                string json = JsonConvert.SerializeObject(obj, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[JsonProvider] An error has occured while tring to save {Path.GetFileName(filePath)}: {ex.Message}");
                return false;
            }

            return true;
        }
    }
}
