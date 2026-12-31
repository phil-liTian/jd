using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Mc.InvoiceCenter.Code
{
    public static class ExtensionMethod
    {
        public static string ToJson(this object obj)
        {
            if (obj == null)
                return string.Empty;
            return JsonConvert.SerializeObject(obj);
        }

        public static T JsonToObject<T>(this string content) where T : class
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
                }
                catch (Exception)
                {

                }
            }
            return default(T);
        }

        public static T ToObject<T>(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return default(T);
            return JsonConvert.DeserializeObject<T>(str);
        }
        public static JToken ToObject(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return null;
            return JsonConvert.DeserializeObject(str) as JToken;
        }

        public static DateTime ConvertTimeStampToDateTime(this long timeStamp)
        {
            DateTime defaultTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return defaultTime.AddMilliseconds(timeStamp * 1000).ToLocalTime();
        }

    }
}
