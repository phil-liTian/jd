using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace Mc.Custom.ClientApp.API.HostCore.Util
{
    public static class ExtensionMethod
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <param name="paddingMode"></param>
        /// <returns></returns>
        public static string DES64EncryptUtil(this string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                DES des = new DESCryptoServiceProvider();
                des.Key = Encoding.Default.GetBytes(key);
                des.IV = Encoding.Default.GetBytes(key);
                des.Mode = CipherMode.ECB;////兼容其他语言的Des加密算法
                des.Padding = paddingMode;//自动补0 
                byte[] bytes = Encoding.Default.GetBytes(message);
                byte[] resultBytes = des.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
                return Convert.ToBase64String(resultBytes);
            }
            return "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="encrypt"></param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <param name="paddingMode"></param>
        /// <returns></returns>
        public static string DES64DecryptUtil(this string encrypt, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            if (!string.IsNullOrWhiteSpace(encrypt))
            {
                try
                {
                    byte[] data = Convert.FromBase64String(encrypt);
                    byte[] bKey = Encoding.Default.GetBytes(key.Substring(0, 8));
                    byte[] bIV = bKey;
                    DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                    desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                    desc.Padding = paddingMode;//自动补0  
                    MemoryStream mStream = new MemoryStream();
                    CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                    cStream.Write(data, 0, data.Length);
                    cStream.FlushFinalBlock();
                    byte[] result = mStream.ToArray();
                    return Encoding.Default.GetString(result, 0, result.Length).TrimEnd('\0');
                }
                catch
                {

                }
            }
            return "";
        }


        public static string SerializeObject(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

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

        /// <summary>
        /// 获取XML中的指定内容文本 
        /// 异常、默认返回空
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetXmlInnerText(this string content)
        {
            try
            {
                var xmlNode = new XmlDocument();
                xmlNode.LoadXml(content);
                return xmlNode.InnerText;
            }
            catch (Exception)
            {
                return "";
            }
        }

        /// <summary>
        /// 获取XML中的指定内容 异常、默认返回空
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetXmlString(this string content, string path)
        {
            try
            {
                var resultPath = "";
                if (path.Contains("{0}"))
                {
                    var p = path.Replace("{0}", ".*?");
                    var regex = new Regex(p);
                    var match = regex.Match(content);
                    var t = match.Value.Substring(match.Value.IndexOf(">") + 1);
                    resultPath = t.Substring(0, t.IndexOf("<"));
                }
                else
                {
                    var tag = "<" + path + ">";
                    var tag1 = "</" + path + ">";
                    var regex = new Regex(tag + ".*?" + tag1);
                    var match = regex.Match(content);
                    resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    if (string.IsNullOrWhiteSpace(resultPath))
                    {
                        regex = new Regex(tag + @"[\w\W]*" + tag1);
                        match = regex.Match(content);
                        resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    }
                }
                return resultPath;
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static string ToJson(this object obj)
        {
            if (obj == null)
            {
                return string.Empty;
            }

            return JsonConvert.SerializeObject(obj);
        }

        public static T ToObject<T>(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return default(T);
            }

            try
            {
                return JsonConvert.DeserializeObject<T>(str);
            }
            catch(Exception ex)
            {
                return default(T);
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
                catch (Exception ex)
                {

                }
            }
            return default(T);
        }

        /// <summary>
        /// 使用默认构造函数创建新实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="content"></param>
        /// <returns></returns>
        public static T JsonToObject<T>(this string content) where T : class
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    return JsonConvert.DeserializeObject<T>(content);
                }
                catch (Exception)
                {
                    return Activator.CreateInstance<T>();
                }
            }
            return Activator.CreateInstance<T>();
        }


        public static JToken ToObject(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return null;
            }

            return JsonConvert.DeserializeObject(str) as JToken;
        }

        public static DateTime ConvertTimeStampToDateTime(this long timeStamp)
        {
            DateTime defaultTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return defaultTime.AddMilliseconds(timeStamp * 1000).ToLocalTime();
        }
        /// <summary>
        /// 时间戳转为时间
        /// 【毫秒】
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DateTime TimeStampToDateTime(this string time)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                return DateTime.MinValue;
            }
            var dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            var lTime = long.Parse(time + "0000");
            var toNow = new TimeSpan(lTime);
            var dtResult = dtStart.Add(toNow);
            return dtResult;
        }
        public static long ToUnixTimestamp(this DateTime time)
        {
            return (time.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
        }


        /// <summary>
        /// 获取时间戳(精确到秒)
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToSeconds(this DateTime time)
        {
            return ((time.ToUniversalTime().Ticks - 621355968000000000) / 10000000).ToString();
        }

        /// <summary>
        /// MD5处理字符串
        /// </summary>
        /// <param name="param"></param>
        /// <param name="encoding">编码器</param>
        /// <param name="isLower">是否返回小写</param>
        /// <returns></returns>
        public static string MD5String(this string param,  bool isLower = true)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(param);
            byte[] hashBytes = MD5.Create().ComputeHash(bytes);
            string hashString = BitConverter.ToString(hashBytes).Replace("-", "");
            if (true == isLower)
            {
                return hashString.ToLower();
            }
            return hashString;
        }

        public static string ToGenderMF(this int gender, string male, string fmale, string unknow = "")
        {
            if (gender == 2)
            {
                return fmale;
            }
            else if (gender == 1)
            {
                return male;
            }
            else
            {
                return unknow;
            }
        }

        public static string ToMarriageString(this string marriage, string ymarriage = "Y", string nmarriage = "N", string unkonw = "K")
        {
            if (marriage == "0")
            {
                return nmarriage;
            }
            else if (marriage == "1")
            {
                return ymarriage;
            }
            else
            {
                return unkonw;
            }
        }

        public static string DateTimeToString(this DateTime date, string format = "yyyy-MM-dd HH:mm:ss")
        {
            return date.ToString(format);
        }


        public static string DateTimeToString(this DateTime? date, string format = "yyyy-MM-dd")
        {
            if (!date.HasValue)
            {
                return "";
            }

            return date.Value.ToString(format);
        }
        public static DateTime? StringToDateTime(this string date)
        {
            try
            {
                var tt = DateTime.Parse(date);
                return tt;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static DateTime StrToDateTime(this string date, string format)
        {
            try
            {
                var tt = DateTime.ParseExact(date, format, System.Globalization.CultureInfo.CurrentCulture);
                return tt;
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }
        public static string StringToDateTimeToStr(this string date, string format)
        {
            try
            {
                var tt = DateTime.ParseExact(date, format, System.Globalization.CultureInfo.CurrentCulture);
                return tt.ToString(format);
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static double ToDouble(this object d)
        {
            double t = 0;
            if (d != null && double.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0;
        }

        public static double StringToDouble(this string d)
        {
            double t = 0;
            if (!string.IsNullOrEmpty(d) && double.TryParse(d, out t))
            {
                return t;
            }
            return 0;
        }

        public static string NullDefVal(this string source, string defaultVal)
        {
            if (string.IsNullOrEmpty(source))
                return defaultVal;
            return source;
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

        public static int ToInt(this string d)
        {
            int t = 0;
            if (d != null && int.TryParse(d, out t))
            {
                return t;
            }
            return 0;
        }

        public static string MD5Encrypt(this string source, int length = 32)//默认参数
        {
            if (string.IsNullOrEmpty(source))
            {
                return string.Empty;
            }

            HashAlgorithm provider = CryptoConfig.CreateFromName("MD5") as HashAlgorithm;
            byte[] bytes = Encoding.UTF8.GetBytes(source);//这里需要区别编码的
            byte[] hashValue = provider.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder();
            switch (length)
            {
                case 16://16位密文是32位密文的9到24位字符
                    for (int i = 4; i < 12; i++)
                    {
                        sb.Append(hashValue[i].ToString("x2"));
                    }
                    break;
                case 32:
                    for (int i = 0; i < 16; i++)
                    {
                        sb.Append(hashValue[i].ToString("x2"));
                    }
                    break;
                default:
                    for (int i = 0; i < hashValue.Length; i++)
                    {
                        sb.Append(hashValue[i].ToString("x2"));
                    }
                    break;
            }
            return sb.ToString();
        }

        public static string ToNullTrim(this string s, string defaultArg = "", char[] c = null)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return defaultArg;
            }
            return s.Trim(c);
        }

        public static string ToNoNullTrim(this string s, string defaultArg = "")
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return defaultArg;
            }
            else
            {
                if (s.EqualCaseInsensitive("null"))
                {
                    return defaultArg;
                }
            }
            return s;
        }

        public static bool EqualCaseInsensitive(this string text, string otherText)
        {
            return string.Equals(text, otherText, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsNullOrWhiteSpace(this string s)
        {
            return string.IsNullOrWhiteSpace(s);
        }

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
        /// 获取指定日期，在为一年中为第几周
        /// </summary>
        /// <param name="dt">指定时间</param>
        /// <reutrn>返回第几周</reutrn>
        public static int GetWeekOfYear(DateTime dt)
        {
            GregorianCalendar gc = new GregorianCalendar();
            int weekOfYear = gc.GetWeekOfYear(dt, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            return weekOfYear;
        }

        /// <summary>
        /// 获取指定日期，在为一年中为第几周(第一周从所指定周首日的第一个匹配项开始)
        /// </summary>
        /// <param name="dt">指定时间</param>
        /// <reutrn>返回第几周</reutrn>
        public static int GetFullWeekOfYear(DateTime dt)
        {
            GregorianCalendar gc = new GregorianCalendar();
            int weekOfYear = gc.GetWeekOfYear(dt, CalendarWeekRule.FirstFullWeek, DayOfWeek.Monday);
            return weekOfYear;

        }
    }
}
