using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Util
{
    public static class DateTimeExt
    {
        public static string ToWXDateParmString(this DateTime value)
        {
            return value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        }

        #region 微信券固定有效期描述
        /// <summary>
        /// 微信券固定有效期描述
        /// </summary>
        /// <param name="fixedDateBegin">固定日期-开始时间</param>
        /// <param name="fixedDateEnd">固定日期-结束时间</param>
        /// <returns></returns>
        public static string GetUseSpanDsc_Fixed(DateTime fixedDateBegin, DateTime fixedDateEnd)
        {
            TimeSpan startTime = fixedDateBegin.Subtract(DateTime.Parse(fixedDateBegin.ToString("yyyy-MM-dd 00:00:00")));
            TimeSpan endTime = fixedDateEnd.Subtract(DateTime.Parse(fixedDateEnd.ToString("yyyy-MM-dd 00:00:00")));
            string useSpanDsc = string.Format("{0} {1} 至 {2} {3}", fixedDateBegin.ToString("yyyy-MM-dd"), GetUseSpanTimeDsc(startTime, 1), fixedDateEnd.ToString("yyyy-MM-dd"), GetUseSpanTimeDsc(endTime, 2));
            return useSpanDsc;
        }
        #endregion


        /// <summary>
        /// 有效期 获取其对应的时分秒描述
        /// </summary>
        /// <param name="time">时分秒</param>
        /// <param name="type">类别（1：起始时间，2：结束时间）</param>
        /// <returns>时分秒的描述</returns>
        private static string GetUseSpanTimeDsc(TimeSpan time, int type)
        {
            string timeDesc = string.Empty;

            if (time == null)
            {
                return timeDesc;
            }

            //起始时间是00:00:00 或 结束时间是23:59:59
            //if ((type == 1 && time < new TimeSpan(0, 0, 0)) || (type == 2 && time > new TimeSpan(23, 59, 59)))
            //{
            //    return timeDesc;
            //}

            return TimeSpanFormat(time);
        }

        #region 格式化TimeSpan

        /// <summary>
        /// 格式化TimeSpan
        /// </summary>
        /// <param name="ts"></param>
        /// <returns></returns>
        private static string TimeSpanFormat(TimeSpan ts)
        {
            //if (ts == null || ts == new TimeSpan(0, 0, 0))
            //{
            //    return null;
            //}

            return ts.ToString();
        }

        #endregion
    }
}