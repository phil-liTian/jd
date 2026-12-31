using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Business
{
    public class DateTimeBusiness
    {
        /// <summary>
        /// 获取指定年月日的 开始/结束 时间
        /// </summary>
        /// <param name="dt">指定时间</param>
        /// <param name="dtType">类型（1：开始时间，否则为结束时间）</param>
        /// <returns></returns>
        public static DateTime GetDailyTime(DateTime dt, int dtType)
        {
            if (dtType == 1)
            {
                return DateTime.Parse(dt.ToString("yyyy-MM-dd") + " 00:00:00");
            }
            else
            {
                return DateTime.Parse(dt.ToString("yyyy-MM-dd") + " 23:59:59");
            }
        }

        /// <summary>
        /// 获取指定年月的 开始/结束 时间
        /// </summary>
        /// <param name="dt">指定时间</param>
        /// <param name="dtType">类型（1：开始时间，否则为结束时间）</param>
        /// <returns></returns>
        public static DateTime GetMonthTime(DateTime dt, int dtType)
        {
            if (dtType == 1)
            {
                return DateTime.Parse(dt.ToString("yyyy-MM") + "-01 00:00:00");
            }
            else
            {
                var monthTime1 = DateTime.Parse(dt.AddMonths(1).ToString("yyyy-MM") + "-01 00:00:00");
                return monthTime1.AddSeconds(-1);
            }
        }
    }
}
