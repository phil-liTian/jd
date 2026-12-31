using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Mc.Custom.BIAPIClient.JsonConvertHelper
{
    public class NewtonsoftJsonConvert : IJsonConvert<JsonSerializerSettings>
    {
        JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
        public object Deserialize(string data)
        {
            return JsonConvert.DeserializeObject(data, jsonSerializerSettings);
        }

        public T Deserialize<T>(string data)
        {
            return JsonConvert.DeserializeObject<T>(data, jsonSerializerSettings);
        }

        public string Serialize(object data)
        {
            return JsonConvert.SerializeObject(data, jsonSerializerSettings);
        }
        public string Serialize<T>(T data)
        {
            return JsonConvert.SerializeObject(data, typeof(T), jsonSerializerSettings);
        }

        public JsonSerializerSettings GetJsonSerializeOption()
        {
            return jsonSerializerSettings;
        }
    }
}
