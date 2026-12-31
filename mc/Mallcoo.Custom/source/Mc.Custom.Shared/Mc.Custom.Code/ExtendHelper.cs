using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Code
{
    public static class ExtendHelper
    {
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
        /// 获取时间戳（精确到毫秒）
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToMilliseconds(this DateTime time)
        {
            return ((time.ToUniversalTime().Ticks - 621355968000000000) / 10000).ToString();
        }

        /// <summary>
        /// 格式化为yyyy-MM-dd
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToDateString(this DateTime time)
        {
            return time.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 格式化为yyyy-MM-dd HH:mm:ss
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToDateTimeString(this DateTime time)
        {
            return time.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 格式化为yyyy-MM-dd HH:mm
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToDateTimeMinuteString(this DateTime time)
        {
            return time.ToString("yyyy-MM-dd HH:mm");
        }

        /// <summary>
        /// 保留到【分】
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static DateTime ToDateTimeMinute(this DateTime time)
        {
            return new DateTime(time.Year, time.Month, time.Day, time.Hour, time.Minute, 0);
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
        public static string DateTimeToString(this DateTime date, string format = "yyyy-MM-dd")
        {
            return date.ToString(format);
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
            DateTime tt;
            if (DateTime.TryParseExact(date.Trim(), format, System.Globalization.CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out tt))
            {
                return tt;
            }
            else
            {
                return null;
            }
        }
        public static DateTime StrToDateTime(this string date, string format)
        {
            DateTime tt;
            if (!DateTime.TryParseExact(date.Trim(), format, System.Globalization.CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out tt))
            {
                tt = DateTime.Now;
            }
            return tt;
        }
        public static string StringToDateTimeToStr(this string date, string format)
        {
            try
            {
                var tt = DateTime.ParseExact(date.Trim(), format, System.Globalization.CultureInfo.CurrentCulture);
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

        /// <summary>
        /// 获取Int32开头的部分(非负数)
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int ToFirstInt(this string str)
        {
            var numStr = str.ToFirstNumString();
            if (string.IsNullOrWhiteSpace(numStr))
            {
                return -1;
            }
            else
            {
                int result = 0;
                if (int.TryParse(numStr, out result) == true)
                {
                    return result;
                }
                else
                {
                    return -1;
                }
            }
        }

        /// <summary>
        /// 获取Long开头的部分(非负数)
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static long ToFirstLong(this string str)
        {
            var numStr = str.ToFirstNumString();
            if (string.IsNullOrWhiteSpace(numStr))
            {
                return -1;
            }
            else
            {
                return long.Parse(numStr);
            }
        }

        /// <summary>
        /// 查找数字开头的部分(非负数)
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string ToFirstNumString(this string str)
        {
            StringBuilder sb = new StringBuilder();
            var bytes = Encoding.ASCII.GetBytes(str);
            foreach (var item in bytes)
            {
                //数字范围
                if (item > 47 && item < 58)
                {
                    sb.Append(item - 48);
                }
                else
                {
                    break;
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 基于逗号分隔符分割字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public static IEnumerable<T> ConvertToList<T>(this string mallIds)
        {
            if (string.IsNullOrWhiteSpace(mallIds))
            {
                return null;
            }
            var list = mallIds.Split(',');
            return list.Select(o => (T)Convert.ChangeType(o, typeof(T)));
        }

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1,
                                                        Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>
                  (Expression.Or(expr1.Body, invokedExpr), expr1.Parameters);
        }

        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1,
                                                                 Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>
                  (Expression.And(expr1.Body, invokedExpr), expr1.Parameters);
        }


        public static string DefaultVal(this string source, string defaultVal)
        {
            if (string.IsNullOrEmpty(source))
                return defaultVal;
            return source;
        }

        public static string DefaultValOrExtVal(this string source, string defaultVal,string pre = "",string nex="")
        {
            if (string.IsNullOrEmpty(source))
                return defaultVal;
            return pre + source + nex;
        }

        public static decimal ToNumberStringFixed(this object number, int fixNum = 2)
        {
            return Math.Round(decimal.Parse(number.ToString()), fixNum);
        }
    }
}
