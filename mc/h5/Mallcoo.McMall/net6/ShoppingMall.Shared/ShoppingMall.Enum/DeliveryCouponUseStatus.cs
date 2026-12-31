using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 提货卷使用状态(-2：不可用,-1：已过期,1:未使用,2：已使用,5：申请退款中,6：退款已审核,7：退款已完成)
    /// </summary>
    public enum DeliveryCouponUseStatus
    {
        /// <summary>
        /// 不可用|-2
        /// </summary>
        [Description("不可用")]
        NotUse = -2,
        /// <summary>
        /// 已过期|-1
        /// </summary>
        [Description("已过期")]
        Out = -1,

        /// <summary>
        /// 未使用|1
        /// </summary>
        [Description("待验证")]
        UnUse = 1,

        /// <summary>
        /// 已使用|2
        /// </summary>
        [Description("已验证")]
        Used = 2

        ///// <summary>
        ///// 申请退款中|5
        ///// </summary>
        //Refunding = 5,

        ///// <summary>
        ///// 退款已审核|6
        ///// </summary>
        //RefundAudited = 6,

        ///// <summary>
        ///// 退款已完成|7
        ///// </summary>
        //Refunded = 7
    }
}
