using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public class CustomDateTimeConverter : IsoDateTimeConverter
    {

        private readonly string[] _dateFormats;


        public CustomDateTimeConverter(params string[] dateFormats)
        {
            _dateFormats = dateFormats;
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            string value = reader?.Value?.ToString() ?? "";
            if (value == null || string.IsNullOrWhiteSpace(value))
            {
                // 处理空字符串的情况，例如返回DateTime.MinValue或其他默认值
                return DateTime.MinValue; // 或者其他适当的默认值
            }
            foreach (var format in _dateFormats)
            {
                DateTime dt;
                if (DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                {
                    return dt;
                }
            }
            return base.ReadJson(reader, objectType, existingValue, serializer);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            DateTime dateTime = (DateTime)value;
            string formatToUse = _dateFormats[0]; // Assume the first format for writing.
            writer.WriteValue(dateTime.ToString(formatToUse, CultureInfo.InvariantCulture));
        }
    }
}
