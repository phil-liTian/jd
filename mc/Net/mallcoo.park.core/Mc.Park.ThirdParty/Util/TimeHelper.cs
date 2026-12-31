using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty.Util
{
    /// <summary>
    /// 
    /// </summary>
    public static class TimeHelper
    {
        /// <summary>
        /// 将时间转换为unix时间戳（数字)
        /// </summary>
        /// <param name="time">要转换的时间</param>
        /// <param name="unit">默认秒级</param>
        /// <returns></returns>
        public static long ConvertDateTimeToUnixTimeStamp(DateTime time, long unit = 10000000)
        {
            return (time.ToUniversalTime().Ticks - 621355968000000000) / unit;
        }

        /// <summary>
        /// 将Unix时间戳转换为本地时间
        /// </summary>
        /// <param name="unixTimeStamp"></param>
        /// <returns></returns>
        public static DateTime ConvertUnixTimeStampToDateTime(string unixTimeStamp, long unit = 10000000)
        {
            double timeStamp = double.Parse(unixTimeStamp);
            //create a new datetime value based on the unix epoch
            DateTime converted = new DateTime(1970, 1, 1, 0, 0, 0, 0);
            //add the timestamp to the value
            DateTime newdatetime = (unit == 10000000 ? converted.AddSeconds(timeStamp) : converted.AddMilliseconds(timeStamp));
            //convert to localtime
            return newdatetime.ToLocalTime();
        }
    }
}
