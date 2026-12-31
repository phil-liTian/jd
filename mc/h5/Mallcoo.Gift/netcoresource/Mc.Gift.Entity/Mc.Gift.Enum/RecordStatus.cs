using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 兑换记录状态(已废弃)
    /// </summary>
    public enum RecordStatus
    {
        /// <summary>
        /// 创建兑换礼品记录,未支付
        /// </summary>
        Created = 0,

        /// <summary>
        /// 兑礼接口调用成功
        /// </summary>
        ExchangedSuccess = 1,

        /// <summary>
        /// 兑礼接口调用失败
        /// </summary>
        ExchangedFailed = -1,

        /// <summary>
        /// 支付成功(当前只支持积分)
        /// </summary>
        FeePayedSuccess = 2,

        /// <summary>
        /// 支付失败(当前只支持积分)
        /// </summary>
        FeePayedFailed = -2,

        /// <summary>
        /// 发券成功
        /// </summary>
        CouponSendSuccess = 3,

        /// <summary>
        /// 发券失败
        /// </summary>
        CouponSendFailed = -3,

        /// <summary>
        /// 礼品退还成功
        /// </summary>
        ReturnSuccess = 4,

        /// <summary>
        /// 礼品退还失败
        /// </summary>
        ReturnFailed = -4,
    }
}
