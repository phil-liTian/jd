using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace Mc.Custom.MP.WebSite.Common
{
    public static class ToolExtendHelper
    {
        /// <summary>
        /// 获取时间戳(精确到秒)
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToTimestamp(this DateTime time)
        {
            return ((time.ToUniversalTime().Ticks - 621355968000000000) / 10000000).ToString();
        }

        /// <summary>
        /// 获取时间戳（精确到毫秒）
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToTimestampMs(this DateTime time)
        {
            return ((time.ToUniversalTime().Ticks - 621355968000000000) / 10000).ToString();
        }

        /// <summary>
        /// 获取时间戳（猫酷私有CRM）
        /// </summary>
        /// <returns></returns>
        public static long GetTimeStamp(this DateTime time)
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds);
        }

        public static string DateTimeFormat(this DateTime time, string format = "yyyy-MM-dd HH:mm:ss")
        {
            return time.ToString(format);

        }
        public static DateTime StrToDateTime(this string str, string format = "yyyy-MM-dd")
        {
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortDatePattern = format;
            try
            {
                return Convert.ToDateTime(str, dtFormat);
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        public static DateTime? StrToDateTimeOrNull(this string str, string format = "yyyy-MM-dd HH:mm:ss")
        {
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortDatePattern = format;
            try
            {
                var data = Convert.ToDateTime(str, dtFormat);
                if (data == DateTime.MinValue)
                {
                    return null;
                }
                else
                {
                    return data;
                }
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// 获取时间
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DateTime? ToDateTime(this string time)
        {
            if (!string.IsNullOrWhiteSpace(time))
            {
                DateTime t;
                DateTime.TryParse(time, out t);
                if (t != null && t.Year > 1900)
                {
                    return t;
                }
            }
            return null;
        }


        /// <summary>
        /// 获取时间
        /// </summary>
        /// <param name="time"></param>
        /// <param name="format">特定格式</param>
        /// <returns></returns>
        public static DateTime? ToDateTime(this string time, string format)
        {
            try
            {
                var tt = DateTime.ParseExact(time, format, System.Globalization.CultureInfo.CurrentCulture);
                return tt;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 时间戳（毫秒级）转换成时间格式
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DateTime? TimeStampToDateTime(this string time)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                return null;
            }
            var dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            var lTime = long.Parse(time + "0000");
            var toNow = new TimeSpan(lTime);
            var dtResult = dtStart.Add(toNow);
            return dtResult;
        }
        /// <summary>
        /// 时间戳（秒级）转换成时间格式
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DateTime TimeStampToDateTime2(this string time)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                return DateTime.MinValue;
            }
            var dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            var lTime = long.Parse(time + "0000000");
            var toNow = new TimeSpan(lTime);
            var dtResult = dtStart.Add(toNow);
            return dtResult;
        }


        public enum DateTimeType
        {
            StartTime,
            EntTime
        }

        /// <summary>
        /// 获取时间
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToString(this DateTime time, string format)
        {
            return time.ToString(format);
        }


        /// <summary>
        /// 清除空
        /// </summary>
        /// <param name="s"></param>
        /// <param name="defaultArg"></param>
        /// <param name="c">特定字符清除</param>
        /// <returns></returns>
        public static string ToNullTrim(this string s, string defaultArg = "", char[] c = null)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return defaultArg;
            }
            return s.Trim(c);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="s"></param>
        /// <param name="empty">指定某数据为空</param>
        /// <param name="defaultArg"></param>
        /// <returns></returns>
        public static string ToNullNumberTrim(this string s, string empty, string defaultArg = "")
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                if (string.IsNullOrWhiteSpace(defaultArg))
                {
                    return "";
                }
                else
                {
                    return defaultArg.Trim();
                }
            }
            else
            {
                return s.Trim();
            }
        }

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static double ToDouble(this object d)
        {
            double t = 0;
            if (d != null && double.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0;
        }

        public static long ToLong(this object d)
        {
            long t = 0;
            if (d != null && long.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0;
        }


        /// <summary>
        /// 字符串转为整型
        /// （不四舍五入，直接截断）
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static int ToInt32(this object d)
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
        public static decimal ToDecimal(this object d)
        {
            decimal t = 0;
            if (d != null && decimal.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0;
        }


        /// <summary>
        /// other实体转换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="other"></param>
        /// <returns></returns>
        public static T ToOther<T>(this string other) where T : class
        {
            if (!string.IsNullOrWhiteSpace(other))
            {
                return JsonConvert.DeserializeObject<T>(other);
            }
            else
            {
                return Activator.CreateInstance<T>();
            }
        }

        /// <summary>
        /// other实体转换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="other"></param>
        /// <returns></returns>
        public static string ToJson(this object other)
        {
            if (other != null)
            {
                return JsonConvert.SerializeObject(other);
            }
            else
            {
                return "";
            }
        }

        public static T ToJsonObject<T>(this string content) where T : class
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

        public static string ToJsonExcludeNull(this object other)
        {
            if (other != null)
            {
                return JsonConvert.SerializeObject(other, Formatting.Indented, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                });
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string ToUrlDecode(this string s)
        {
            if (!string.IsNullOrWhiteSpace(s))
            {
                return HttpUtility.UrlDecode(s);
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static string ToUrlEncode(this string s)
        {
            if (!string.IsNullOrWhiteSpace(s))
            {
                return HttpUtility.UrlEncode(s);
            }
            else
            {
                return "";
            }
        }

        public static string GetEConfig(string testvalue, string productValue)
        {
            var url = System.Configuration.ConfigurationManager.AppSettings["3rdHttp"].ToLower();
            if (url.Contains("-t") || url.Contains("localhost"))
            {
                return testvalue;
            }
            else
            {
                return productValue;
            }
        }

        /// <summary>
        /// 安全获取Dictionary{string,string}的值
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static string GetValueSafely<TKey>(this Dictionary<TKey, string> dic, TKey key, string defaultValue = "", string err = "")
        {
            if (dic != null && key != null && dic.ContainsKey(key))
            {
                //有值
                return dic[key];
            }
            if (!string.IsNullOrWhiteSpace(err))
            {
                //无值且定义了异常信息
                throw new Exception(err);
            }
            //无值返回默认值
            return defaultValue;
        }

        /// <summary>
        /// 无视大小写比较
        /// </summary>
        /// <param name="text"></param>
        /// <param name="otherText"></param>
        /// <returns></returns>
        public static bool EqualCaseInsensitive(this string text, string otherText)
        {
            return string.Equals(text, otherText, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Dictionary转换xml
        /// </summary>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        public static string ToXml(this IDictionary<string, string> dictionary)
        {
            if (dictionary == null)
            {
                return String.Empty;
            }
            var sb = new StringBuilder();
            foreach (var keyValuePair in dictionary)
            {
                sb.AppendFormat("<{0}>{1}</{0}>", keyValuePair.Key, keyValuePair.Value);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Dictionary转换xml
        /// </summary>
        /// <param name="dictionary"></param>
        /// <returns></returns>
        public static string ToXml(this Dictionary<string, Dictionary<string, string>> dictionary)
        {
            if (dictionary == null)
            {
                return String.Empty;
            }
            var sb = new StringBuilder();
            foreach (var o in dictionary)
            {
                var sbSub = new StringBuilder();
                foreach (var i in o.Value)
                {
                    sbSub.AppendFormat("<{0}>{1}</{0}>", i.Key, i.Value);
                }
                sb.AppendFormat("<{0}>{1}</{0}>", o.Key, sbSub.ToString());
            }
            return sb.ToString();
        }

        /// <summary>
        /// 通过NET获取网络图片
        /// </summary>
        /// <param name="url">要访问的图片所在网址</param>
        /// <param name="requestAction">对于WebRequest需要进行的一些处理，比如代理、密码之类</param>
        /// <param name="responseFunc">如何从WebResponse中获取到图片</param>
        /// <returns></returns>
        public static Image GetImageFromNet(this string url, Action<WebRequest> requestAction = null, Func<WebResponse, Image> responseFunc = null)
        {
            return new Uri(url).GetImageFromNet(requestAction, responseFunc);
        }

        /// <summary>
        /// 通过NET获取网络图片
        /// </summary>
        /// <param name="url">要访问的图片所在网址</param>
        /// <param name="requestAction">对于WebRequest需要进行的一些处理，比如代理、密码之类</param>
        /// <param name="responseFunc">如何从WebResponse中获取到图片</param>
        /// <returns></returns>
        public static Image GetImageFromNet(this Uri url, Action<WebRequest> requestAction = null, Func<WebResponse, Image> responseFunc = null)
        {
            Image img;
            try
            {
                WebRequest request = WebRequest.Create(url);
                if (requestAction != null)
                {
                    requestAction(request);
                }
                using (WebResponse response = request.GetResponse())
                {
                    if (responseFunc != null)
                    {
                        img = responseFunc(response);
                    }
                    else
                    {
                        img = Image.FromStream(response.GetResponseStream());
                    }
                }
            }
            catch
            {
                img = null;
            }
            return img;
        }

        /// <summary>
        /// 图片转为base64编码的字符串
        /// </summary>
        /// <param name="bmp">待转的Bitmap</param>
        /// <returns>转换后的base64字符串</returns>
        public static string ImgToBase64String(this Image bmp)
        {
            string strbaser64 = string.Empty;
            var btarr = convertByte(bmp);
            strbaser64 = Convert.ToBase64String(btarr);

            return strbaser64;
        }

        /// <summary>
        /// Image转byte[]
        /// </summary>
        /// <param name="img">Img格式数据</param>
        /// <returns>byte[]格式数据</returns>
        public static byte[] convertByte(Image img)
        {
            MemoryStream ms = new MemoryStream();
            img.Save(ms, img.RawFormat);
            byte[] bytes = ms.ToArray();
            ms.Close();
            return bytes;
        }
    }
}