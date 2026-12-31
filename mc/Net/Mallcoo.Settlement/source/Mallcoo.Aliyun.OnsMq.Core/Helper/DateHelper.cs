using System;

namespace Mallcoo.Aliyun.OnsMq.Core.Helper
{
    public static class DateHelper
    {
        /// <summary>
        /// 获取时间的时间戳（UTC）
        /// 由于c#的时间戳（ticks是从0001.01.01开始算而 java（包括mysql等）中的时间戳是1970.01.01）
        /// </summary>
        /// <param name="date"></param>
        /// <returns>时间戳毫秒</returns>
        public static long GetTimeSpan(DateTime date)
        {
            // 除10000 转化为毫秒
            return (date.ToUniversalTime().Ticks - new DateTime(1970, 1, 1).Ticks) / 10000;
        }
    }
}