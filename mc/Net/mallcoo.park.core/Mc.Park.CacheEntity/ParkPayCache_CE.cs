using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 第三方车场登录token缓存
    /// </summary>
    public class ParkPayCache_CE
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
        /// 是否正在缴费中
        /// </summary>
        public bool IsInPay { get; set; }

        /// <summary>
        /// 缴费成功后生成的订单号
        /// </summary>
        public long OrderID { get; set; }
        
        /// <summary>
        /// 构造
        /// </summary>
        public ParkPayCache_CE()
        {

        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        public ParkPayCache_CE(long mallID, string key)
        {
            MallID = mallID;
            Key = key;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="isInPay"></param>
        public ParkPayCache_CE(long mallID, string key, bool isInPay)
        {
            MallID = mallID;
            Key = key;
            IsInPay = isInPay;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="orderID"></param>
        public ParkPayCache_CE(long mallID, string key, long orderID)
        {
            MallID = mallID;
            Key = key;
            OrderID = orderID;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Park_Pay, key);
        }
    }
}
