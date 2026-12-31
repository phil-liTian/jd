using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ShoppingMall.CMS.Service.HostWeb.Common
{
    /// <summary>
    /// 
    /// </summary>
    //public class MyCustomDateTimeConverter : IsoDateTimeConverter
    //{
    //    private readonly string[] _formats = { "yyyy-MM-dd HH:mm:ss", "yyyy/MM/dd HH:mm:ss" };

    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    /// <param name="reader"></param>
    //    /// <param name="objectType"></param>
    //    /// <param name="existingValue"></param>
    //    /// <param name="serializer"></param>
    //    /// <returns></returns>
    //    public override object? ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    //    {
    //        if (reader.Value != null && reader.Value is string stringValue)
    //        {
    //            if (DateTime.TryParseExact(stringValue, _formats, null, System.Globalization.DateTimeStyles.None, out DateTime parsedDateTime))
    //            {
    //                return parsedDateTime;
    //            }
    //        }

    //        return base.ReadJson(reader, objectType, existingValue, serializer);
    //    }
    //}
}
