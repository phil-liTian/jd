using System;
using Newtonsoft.Json;

namespace Mc.CardVoucher.Enum
{
    public class CustomEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, System.Enum
    {
        //public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        //{
        //    if (reader.TryGetInt32(out int intValue))
        //    {
        //        return (TEnum)intValue;
        //    }

        //    throw new JsonException($"Unable to convert {reader.GetString()} to {typeof(TEnum)}");
        //}

        public override TEnum ReadJson(JsonReader reader, Type objectType, TEnum existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.Value!=null && int.TryParse(reader.Value.ToString(), out int intValue))
            {
                return (TEnum)System.Enum.Parse(typeof(TEnum), intValue.ToString());
            }
            throw new JsonException($"Unable to convert {reader.Value} to {typeof(TEnum)}");
        }

        //public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        //{
        //    writer.WriteNumberValue(Convert.ToInt32(value));
        //}

        public override void WriteJson(JsonWriter writer, TEnum value, JsonSerializer serializer)
        {
            writer.WriteValue(Convert.ToInt32(value));
            //throw new NotImplementedException();
        }
    }
}
