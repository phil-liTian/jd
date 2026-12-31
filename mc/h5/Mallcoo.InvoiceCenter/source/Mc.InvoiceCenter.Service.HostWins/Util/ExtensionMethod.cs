using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Util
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

        public static bool IsNullOrWhiteSpace(this string str)
        {
            return string.IsNullOrWhiteSpace(str);
        }


        public static string GetJsonString(this string content, string path)
        {
            try
            {
                var arr = path.Split('.').ToList();
                var j = JObject.Parse(content);
                JToken jToken = null;
                foreach (var item in arr)
                {
                    bool hasIndex = item.EndsWith("]");
                    if (hasIndex)
                    {
                        var key = item.TrimEnd(']');
                        var arrp = key.Split(new string[] { "[" }, StringSplitOptions.RemoveEmptyEntries);
                        key = arrp[0];
                        var index = ToInt32(arrp[1]);
                        if (jToken != null)
                        {
                            jToken = jToken[index][key];
                        }
                        else
                        {
                            jToken = j[index][key];
                        }
                    }
                    else
                    {
                        if (jToken != null)
                        {
                            jToken = jToken[item];
                        }
                        else
                        {
                            jToken = j[item];
                        }
                    }
                }
                return jToken.ToString();
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static int? ToInt32(this string d)
        {
            if (d == null)
            {
                return null;
            }

            int t = 0;
            //若是带有小数字符串直接截断
            var intStr = d.ToString().Contains(".") ? d.ToString().Split('.')[0] : d.ToString();
            if (Int32.TryParse(intStr, out t))
            {
                return t;
            }

            return null;
        }
    }
}
