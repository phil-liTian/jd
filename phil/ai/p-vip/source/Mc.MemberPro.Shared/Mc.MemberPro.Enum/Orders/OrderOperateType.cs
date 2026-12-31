using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 订单操作类别枚举
    /// </summary>
    public enum OrderOperateType
    {
        /// <summary>
        /// 创建订单 | 1
        /// </summary>
        Order_Create = 1,

        /// <summary>
        /// 创建支付单 | 2
        /// </summary>
        PayOrder_Create = 2,

        /// <summary>
        /// 支付订单 | 3
        /// </summary>
        Order_Pay = 3,

        /// <summary>
        /// 关闭订单（用户手动关闭） | 4
        /// </summary>
        User_Close_Order = 4,

        /// <summary>
        /// 关闭订单（系统自动关闭） | 5
        /// </summary>
        System_Close_Order = 5,

        /// <summary>
        /// 券操作 | 6
        /// </summary>
        Coupon_Operate = 6,


        #region 退单【20-40】
        /// <summary>
        /// 申请退款
        /// </summary>
        Refund = 20,

        /// <summary>
        /// 退款审核
        /// </summary>
        Refund_Audit = 21,

        /// <summary>
        /// 退款操作
        /// </summary>
        Refund_Operate = 22,
        #endregion
    }
}
