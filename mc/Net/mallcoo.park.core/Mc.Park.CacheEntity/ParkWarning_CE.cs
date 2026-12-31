using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 车场预警机制
    /// </summary>
    public class ParkWarning_CE
    {
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 代码
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 最近一次通知时间
        /// </summary>
        public DateTime? NotifyTime { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        public long Timeout { get; set; }

        /// <summary>
        /// 过期时间（时间点）
        /// </summary>
        public DateTimeOffset ExpireAt { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ParkWarning_CE()
        {

        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="timeOut"></param>
        public ParkWarning_CE(long mallID, string key, long timeOut)
        {
            MallID = mallID;
            Key = key;
            Timeout = timeOut;
            StartTime = DateTime.Now;
            ExpireAt = DateTimeOffset.Now.AddSeconds(timeOut);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Park_Warning, key);
        }
    }
}
