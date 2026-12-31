using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.Repository
{
    public  class GiftUtil
    {

        /// <summary>
        /// 生成高级限购日期区间
        /// </summary>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        public static  Tuple<DateTime, DateTime> GenerateDateTime(DateTime datetime, LimitStockType limitStockType)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
            startTime = datetime.Date;// 00:00:00
            endTime = startTime.Value.AddDays(1);// 23:59:59
            if (limitStockType == LimitStockType.Weekly)
            {
                int weekNow = getWeekNow(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                endTime = startTime.Value.AddDays(8 - weekNow);
                startTime = endTime.Value.AddDays(-7);
            }
            else if (limitStockType == LimitStockType.Monthly)
            {
                startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                endTime = startTime.Value.AddMonths(1);
            }
            // 已领取数量
            return new Tuple<DateTime, DateTime>(startTime.Value, endTime.Value);
        }

        /// <summary>
        /// 生成高级限购日期区间
        /// </summary>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        public static Tuple<DateTime?, DateTime?> GenerateDateTime(LimitStockType limitStockType)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
            startTime = DateTime.Now.Date;// 00:00:00
            endTime = startTime.Value.AddDays(1);// 23:59:59
            if (limitStockType == LimitStockType.Weekly)
            {
                int weekNow = getWeekNow(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                endTime = startTime.Value.AddDays(8 - weekNow);
                startTime = endTime.Value.AddDays(-7);
            }
            else if (limitStockType == LimitStockType.Monthly)
            {
                startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                endTime = startTime.Value.AddMonths(1);
            }
            // 已领取数量
            return new Tuple<DateTime?, DateTime?>(startTime, endTime);
        }


        public static int getWeekNow(DayOfWeek DayOfWeek)
        {
            switch (DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    return 7;
                case DayOfWeek.Monday:
                    return 1;
                case DayOfWeek.Tuesday:
                    return 2;
                case DayOfWeek.Wednesday:
                    return 3;
                case DayOfWeek.Thursday:
                    return 4;
                case DayOfWeek.Friday:
                    return 5;
                case DayOfWeek.Saturday:
                    return 6;
                default:
                    return 0;
            }
        }
    }
}
