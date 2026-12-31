using Mc.Custom.Service.HostWins.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Util
{
    public static class JsonUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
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
        /// 把字符串转换为Json对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="content"></param>
        /// <returns></returns>
        public static T ToJsonObject<T>(this string content) where T : class
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
                }
                catch (Exception ex)
                {

                }
            }
            return default(T);
        }

        /// <summary>
        /// 字符串转为整型
        /// （不四舍五入，直接截断）
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static int ToInt32(object d)
        {
            if (d == null)
            {
                return 0;
            }

            int t = 0;
            //若是带有小数字符串直接截断
            var intStr = d.ToString().Contains(".") ? d.ToString().Split('.')[0] : d.ToString();
            if (Int32.TryParse(intStr, out t))
            {
                return t;
            }

            return 0;
        }
    }
}
