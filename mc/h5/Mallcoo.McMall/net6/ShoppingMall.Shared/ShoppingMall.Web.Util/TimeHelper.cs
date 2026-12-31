using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 
    /// </summary>
    public static class TimeHelper
    {
        /// <summary>        
        /// 时间戳转为C#格式时间        
        /// </summary>        
        /// <param name=”timeStamp”></param>        
        /// <returns></returns>        
        public static DateTime ConvertStringToDateTime(string timeStamp)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(timeStamp + "0000");
            TimeSpan toNow = new TimeSpan(lTime);
            return dtStart.Add(toNow);
        }

        /// <summary>
        /// 时间戳转换为C#格式时间（秒级时间戳）
        /// </summary>
        /// <param name="timeStamp"></param>
        /// <returns></returns>
        public static DateTime ConvertSecondToTime(long timeStamp)
        {
            //当地时区
            var startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            return startTime.AddSeconds(timeStamp);
        }

        /// <summary>
        /// 获取当月的起始时间与结束时间
        /// </summary>
        /// <param name="mouthDate"></param>
        /// <returns></returns>
        public static Tuple<DateTime, DateTime> GetTimeByMouth(DateTime mouthDate)
        {
            DateTime dt_First = mouthDate.AddDays(1 - (mouthDate.Day));
            int year = mouthDate.Date.Year;
            int month = mouthDate.Date.Month;
            int dayCount = DateTime.DaysInMonth(year, month);
            DateTime dt_Last = dt_First.AddDays(dayCount - 1);
            dt_Last = dt_Last.AddDays(1).AddMilliseconds(-1);
            return new Tuple<DateTime, DateTime>(dt_First, dt_Last);
        }

        /// <summary>
        /// 获取当天的起始时间与结束时间
        /// </summary>
        /// <param name="mouthDate"></param>
        /// <returns></returns>
        public static Tuple<DateTime, DateTime> GetTimeByDay(DateTime now)
        {
            DateTime start = new DateTime(now.Year, now.Month, now.Day);
            DateTime end = start.AddDays(1).AddSeconds(-1);
            return new Tuple<DateTime, DateTime>(start, end);
        }


        /// <summary>
        /// 获取周几
        /// </summary>
        /// <param name="now"></param>
        /// <returns></returns>
        public static string GetWeek(DateTime now)
        {
            var dayOfWeek = now.DayOfWeek;
            var dayOfWeekStr = "";
            switch (dayOfWeek)
            {
                case DayOfWeek.Sunday:
                    dayOfWeekStr = "周日";
                    break;
                case DayOfWeek.Monday:
                    dayOfWeekStr = "周一";
                    break;
                case DayOfWeek.Tuesday:
                    dayOfWeekStr = "周二";
                    break;
                case DayOfWeek.Wednesday:
                    dayOfWeekStr = "周三";
                    break;
                case DayOfWeek.Thursday:
                    dayOfWeekStr = "周四";
                    break;
                case DayOfWeek.Friday:
                    dayOfWeekStr = "周五";
                    break;
                case DayOfWeek.Saturday:
                    dayOfWeekStr = "周六";
                    break;
                default:
                    break;
            }

            return dayOfWeekStr;
        }


        /// <summary>
        /// 获取timespan 时间格式
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string GetTimeSpan2Str(TimeSpan time)
        {
            return string.Format("{0:D2}:{1:D2}", time.Hours, time.Minutes);
        }


        /// <summary>
        /// 获取timespan 时间格式
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string TimeSpan2Str(TimeSpan time)
        {
            return string.Format("{0:D2}:{1:D2}:{2:D2}", time.Hours, time.Minutes, time.Seconds);
        }
    }
}
