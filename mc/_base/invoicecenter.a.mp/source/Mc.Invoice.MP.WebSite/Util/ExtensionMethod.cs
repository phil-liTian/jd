using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.MP.WebSite
{
    public static class ExtensionMethod
    {
        public static string ToJson(this object obj)
        {
            if (obj == null)
                return string.Empty;
            return JsonConvert.SerializeObject(obj);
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
        public static string ToNullTrim(this string s, string defaultArg = "", char[] c = null)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return defaultArg;
            }
            return s.Trim(c);
        }
    }
}