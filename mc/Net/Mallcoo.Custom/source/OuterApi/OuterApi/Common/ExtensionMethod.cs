using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Security.Cryptography;
using System.Text;

namespace OuterApi.Common
{
    public static class ExtensionMethod
    {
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

            return JsonConvert.DeserializeObject<T>(str);
        }
        public static JToken ToObject(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return null;
            }

            return JsonConvert.DeserializeObject(str) as JToken;
        }

        public static DateTime ConvertTimeStampMSToDateTime(this long timeStamp)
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
        public static DateTime TimeStampMSToDateTime(this string time)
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
        /// <summary>
        /// 时间戳转为时间【秒】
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
            var lTime = long.Parse(time);
            var dtResult = dtStart.AddSeconds(lTime);
            return dtResult;
        }

        public static long ToUnixTimestamp(this DateTime time)
        {
            return (time.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
        }

        /// <summary>
        /// 格式化为日期字符串，默认为yyyy-MM-dd
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string DateTimeToString(this DateTime? date, string format = "yyyy-MM-dd")
        {
            if (!date.HasValue)
            {
                return "";
            }

            return date.Value.ToString(format);
        }
        /// <summary>
        /// 格式化为时间字符串，yyyy-MM-dd HH:mm:ss
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string ToDateTimeString(this DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }
        /// <summary>
        /// 格式化为日期字符串，紧凑模式，yyyyMMdd
        /// </summary>
        /// <param name="dateTime"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string ToDateStringCompact(this DateTime dateTime)
        {
            return dateTime.ToString("yyyyMMdd");
        }
        public static DateTime? StringToDateTime(this string date, string format)
        {
            try
            {
                var tt = DateTime.ParseExact(date, format, System.Globalization.CultureInfo.CurrentCulture);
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
        public static long ToLong(this object d)
        {
            long t = 0;
            if (d != null && long.TryParse(d.ToString(), out t))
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

        #region 开放平台
        public static Models.OpenAPI.OpenAPIAppConfig ToOpenAPIAppConfig(this string s)
        {
            var temp = s.Split('#');
            if (s.Length != 3)
            {
                return null;
            }
            return new Models.OpenAPI.OpenAPIAppConfig()
            {
                AppID = temp[0],
                PublicKey = temp[1],
                PrivateKey = temp[2],
            };
        }
        #endregion

        #region 获取枚举Description内容
        /// <summary>
        /// 获取枚举的Description属性
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Description(this System.Enum value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            string description = value.ToString();
            System.Reflection.FieldInfo fieldInfo = value.GetType().GetField(description);
            if (fieldInfo == null)
            {
                return "";
            }
            System.ComponentModel.DescriptionAttribute[] attributes = (System.ComponentModel.DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false);
            if (attributes != null && attributes.Length > 0)
            {
                description = attributes[0].Description;
            }
            else
            {
                description = value.ToString();//如果没有设置Description返回英文
            }
            return description;
        }
        #endregion
    }
}