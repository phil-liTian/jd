using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.Business
{
    /// <summary>
    /// 时间帮助类
    /// </summary>
    public class DateTimeUtil
    {
        /// <summary>
        /// 获取当天年月日，格式：20240913
        /// </summary>
        public static long GetDailyInt()
        {
            return long.Parse(DateTime.Now.ToString("yyyyMMdd"));
        }

        /// <summary>
        /// 获取指定天年月日，格式：20240913
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static long GetDailyIntByDate(DateTime date)
        {
            return long.Parse(date.ToString("yyyyMMdd"));
        }
    }
}
