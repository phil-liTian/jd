using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.AspNetCore.Converters
{
    //
    // 摘要:
    //     解决null值和空字符串转换为值类型报错问题
    public class CustomNumbericDefaultValueConverterSpec : JsonConverter
    {
        //
        // 摘要:
        //     限制仅数值类型
        //
        // 参数:
        //   objectType:
        public override bool CanConvert(Type objectType)
        {
            return IsNumberic(objectType);
        }

        //
        // 摘要:
        //     读取Json对象字段
        //
        // 参数:
        //   reader:
        //
        //   objectType:
        //
        //   existingValue:
        //
        //   serializer:
        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            if (reader.Value == null || string.IsNullOrWhiteSpace(reader.Value!.ToString()))
            {
                return existingValue;
            }


            return ConvertToNumeric(objectType, reader.Value);
        }


        //
        // 参数:
        //   writer:
        //
        //   value:
        //
        //   serializer:
        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            writer.WriteValue(value);
        }

        private static object? ConvertToNumeric(Type type, object value)
        {
            bool isNullable = IsNullable(type);


            byte result;
            sbyte result2;
            ushort result3;
            uint result4;
            ulong result5;
            short result6;
            int result7;
            long result8;
            decimal result9;
            double result10;
            float result11;

            return GetTypeCode(type) switch
            {
                TypeCode.Byte => byte.TryParse(value?.ToString(), out result) ? result : (isNullable ? null : 0),
                TypeCode.SByte => sbyte.TryParse(value?.ToString(), out result2) ? result2 : (isNullable ? null : 0),
                TypeCode.UInt16 => ushort.TryParse(value?.ToString(), out result3) ? result3 : (isNullable ? null : 0),
                TypeCode.UInt32 => uint.TryParse(value?.ToString(), out result4) ? result4 : (isNullable ? null : 0u),
                TypeCode.UInt64 => ulong.TryParse(value?.ToString(), out result5) ? result5 : (isNullable ? null : 0),
                TypeCode.Int16 => (short.TryParse(value?.ToString(), out result6) ? result6 : (isNullable ? null : 0)),
                TypeCode.Int32 => int.TryParse(value?.ToString(), out result7) ? result7 : (isNullable ? null : 0),
                TypeCode.Int64 => long.TryParse(value?.ToString(), out result8) ? result8 : (isNullable ? null : 0),
                TypeCode.Decimal => decimal.TryParse(value?.ToString(), out result9) ? result9 : (isNullable ? null : 0f),
                TypeCode.Double => double.TryParse(value?.ToString(), out result10) ? result10 : (isNullable ? null : 0.0),
                TypeCode.Single => float.TryParse(value?.ToString(), out result11) ? result11 : (isNullable ? null : 0f),
                _ => value,
            };

        }

        private static bool IsNumberic(Type type)
        {
            var typex = GetTypeCode(type);
            switch (typex)
            {
                case TypeCode.SByte:
                case TypeCode.Byte:
                case TypeCode.Int16:
                case TypeCode.UInt16:
                case TypeCode.Int32:
                case TypeCode.UInt32:
                case TypeCode.Int64:
                case TypeCode.UInt64:
                case TypeCode.Single:
                case TypeCode.Double:
                case TypeCode.Decimal:
                    return true;
                default:
                    return false;
            }
        }


        /// <summary>
        /// 判断是否可空字段
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static bool IsNullable(Type type)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                return true;
            }
            return false;
        }

        private static TypeCode GetTypeCode(Type type)
        {
            TypeCode typeCode;
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                Type underlyingType = Nullable.GetUnderlyingType(type);
                typeCode = Type.GetTypeCode(underlyingType);
            }
            else
            {
                typeCode = Type.GetTypeCode(type);
            }
            return typeCode;
        }
    }
}
