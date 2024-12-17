using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMM__3.MVVM.Models
{
    class JsonQuery
    {
        private readonly string filePath = Path.Combine(Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.Parent.FullName, @"data\FAQMessageData.json");
        private string myFAQMessage;

        public JsonQuery()
        {
            
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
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
            return jOggetto["Message"].ToString();
        }

        public string MyFAQMessage { get { return myFAQMessage; } }
    }
}
