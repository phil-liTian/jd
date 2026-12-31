using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 退款重试记录 状态
    /// </summary>
    public enum ReturnOrderRecordStatus
    {

        /// <summary>
        /// 删除
        /// </summary>
        [Description("删除")]
        Delete = -1,
        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 1,

        /// <summary>
        /// 退款成功
        /// </summary>
        [Description("退款成功")]
        RefundSuccess = 10,
        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFail = 20,

    }
}
