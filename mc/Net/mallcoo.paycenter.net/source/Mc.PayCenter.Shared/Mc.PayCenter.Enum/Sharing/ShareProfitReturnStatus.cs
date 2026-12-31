using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账回退状态
    /// </summary>
    public enum ShareProfitReturnStatus:int
    {
        /// <summary>
        /// 无意义数据
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 准备退款
        /// </summary>
        [Description("准备退款")]
        PreRefund = 1,
        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 2,

        /// <summary>
        /// 等待抽佣退回完成
        /// </summary>
        [Description("等待抽佣退回完成")]
        WaitCommissionReturn = 3,
        /// <summary>
        /// 等待商户收款退回完成
        /// </summary>
        [Description("等待商户收款退回完成")]
        WaitShopPaymentReturn = 4,
        /// <summary>
        /// 回退成功
        /// </summary>
        [Description("回退成功")]
        Returned = 5,
        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefturnFailed = 6,

        /// <summary>
        /// 退回失败重试中
        /// </summary>
        [Description("退回失败重试中")]
        RetryReturning = 7,

    }
}
