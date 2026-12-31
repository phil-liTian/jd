using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Mc.Custom.BIAPIClient.JsonConvertHelper
{
    internal class SystemTextJsonConvert : IJsonConvert<System.Text.Json.JsonSerializerOptions>
    {
        JsonSerializerOptions _options = new JsonSerializerOptions()
        {
            //序列化时不做转义
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            //属性名忽略大小写
            PropertyNameCaseInsensitive = true,
            //允许字符串形式的数字
            NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString,
        };
        public SystemTextJsonConvert()
        {
            _options.Converters.Add(new DataJsonConverter());
        }
        public object Deserialize(string data)
        {
            return JsonSerializer.Deserialize<object>(data, _options);
        }

        public T Deserialize<T>(string data)
        {
            return JsonSerializer.Deserialize<T>(data, _options);
        }

        public JsonSerializerOptions GetJsonSerializeOption()
        {
            return _options;
        }

        public string Serialize(object data)
        {
            return JsonSerializer.Serialize(data, _options);
        }
        public string Serialize<T>(T data)
        {
            return JsonSerializer.Serialize<T>(data, _options);
        }

        internal class DataJsonConverter : JsonConverter<DateTime>
        {
            public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.String)
                {
                    if (DateTime.TryParse(reader.GetString(), out DateTime date))
                    {
                        return date;
                    }
                }
                return reader.GetDateTime();
            }

            public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
            {
                writer.WriteStringValue(value.ToString("yyyy-MM-dd HH:mm:ss"));
            }
        }
    }
}
