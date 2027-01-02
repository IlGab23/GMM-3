using Newtonsoft.Json.Linq;
using System.IO;
using System.Reflection;
using System.Text;

namespace GMM__3.MVVM.Models
{
    class JsonQuery
    {
        private const string ResourceName = "GMM__3.data.FAQMessageData.json";
        private string myFAQMessage;

        public JsonQuery()
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream? stream = assembly.GetManifestResourceStream(ResourceName);

            if (stream != null)
            {
                using var reader = new StreamReader(stream, Encoding.UTF8);
                string json = reader.ReadToEnd();
                myFAQMessage = deserializeString(json);
            }
            else
            {
                myFAQMessage = "Errore nella configurazione del messaggio";
            }

        }

        public string deserializeString(string json)
        {
            JObject jOggetto = JObject.Parse(json);
            return jOggetto["Message"]!.ToString() ?? string.Empty;
        }

        public string MyFAQMessage { get { return myFAQMessage; } }
    }
}
