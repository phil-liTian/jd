using System;
using Newtonsoft.Json;
namespace Mc.OpenPlatform.ClientApp.WebApi.Util
{

    public class CustomConverter : JsonConverter
    {
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            try
            {
                string fieldValue = (string)value; // 将字段值转换为字符串
                writer.WriteValue(fieldValue);
            }
            catch (Exception)
            {
                writer.WriteValue("默认值"); // 转换失败时写入默认值
            }
        }


        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(string); // 指定需要转换的字段类型
        }

        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }

}
