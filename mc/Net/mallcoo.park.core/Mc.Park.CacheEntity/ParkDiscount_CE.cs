using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 车场优惠
    /// </summary>
    public class ParkDiscount_CE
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
        /// 过期时间（秒）
        /// </summary>
        public long Timeout { get; set; }

        /// <summary>
        /// 过期时间（时间点）
        /// </summary>
        public DateTimeOffset ExpireAt { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 补差金额
        /// </summary>
        public int AllowanceAmount { get; set; }

        /// <summary>
        /// 唯一码
        /// </summary>
        public string BusiID { get; set; }

        /// <summary>
        /// 标识字段
        /// </summary>
        public string BusiName { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ParkDiscount_CE()
        {

        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="timeOut"></param>
        /// <param name="amount"></param>
        /// <param name="busiID"></param>
        /// <param name="busiName"></param>
        /// <param name="allowanceAmount"></param>
        public ParkDiscount_CE(long mallID, string key, long timeOut, int amount, string busiID, string busiName, int allowanceAmount = 0)
        {
            MallID = mallID;
            Key = key;
            Timeout = timeOut;
            ExpireAt = DateTimeOffset.Now.AddSeconds(timeOut);
            Amount = amount;
            BusiID = busiID;
            BusiName = busiName;
            AllowanceAmount = allowanceAmount;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Park_Discount, key);
        }
    }
}
