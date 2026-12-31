using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 订单明细状态
    /// </summary>
    public enum OrderDetailStatus
    {
        /// <summary>
        /// 正常|1
        /// </summary>
        [Description("正常交易")]
        Normal = 1,

        /// <summary>
        /// 申请退款中|5
        /// </summary>
        [Description("申请退款中")]
        Refunding = 5,

        /// <summary>
        /// 退款已审核|6
        /// </summary>
        [Description("退款已审核")]
        RefundAudited = 6,

        /// <summary>
        /// 退款已完成|7
        /// </summary>
        [Description("退款已完成")]
        Refunded = 7,

        /// <summary>
        /// 交易关闭(系统自动关闭订单)|12
        /// </summary>
        [Description("退款驳回或失败作废")]
        SystemClose = 12,
    }
}
