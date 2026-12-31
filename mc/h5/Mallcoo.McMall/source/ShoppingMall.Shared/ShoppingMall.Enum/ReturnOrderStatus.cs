using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 退单申请状态
    /// </summary>
    public enum ReturnOrderStatus
    {
        /// <summary>
        /// 申请退款中|1
        /// </summary>
        [Description("申请退款中")]
        Request = 1,       
        
        /// <summary>
        /// 退款驳回|2
        /// </summary>
        [Description("退款驳回")]
        Reject = 2,

        /// <summary>
        /// 打款中|3
        /// </summary>
        [Description("打款中")]
        WaitReturn = 3,

        /// <summary>
        /// 退款完成|4
        /// </summary>
        [Description("退款完成")]
        Returned = 4,

        /// <summary>
        /// 退款失败|5
        /// </summary>
        [Description("退款失败")]
        ReturnFail = 5,

        /// <summary>
        /// 审核通过|6
        /// </summary>
        [Description("审核通过")]
        Approved =6,

        /// <summary>
        /// 退货中|7
        /// </summary>
        [Description("退货中")]
        Delivering =7,

        /// <summary>
        /// 取消退款 | 8
        /// </summary>
        [Description("取消退款")]
        Canceled=8,

    }

    /// <summary>
    /// 退单类型，未受理未发货前是“申请退款|1”，发货后是“申请售后|2”
    /// </summary>
    public enum ReturnOrderType
    {
        /// <summary>
        /// 申请退款|1
        /// </summary>
        [Description("申请退款")]
        ReturnAmount = 1,

        /// <summary>
        /// 申请售后|1
        /// </summary>
        [Description("申请售后")]
        ReturnProduct = 2,
    }

    /// <summary>
    /// 第三方退款状态
    /// </summary>
    public enum ThirdPartyReturnOrderStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None =0,

        /// <summary>
        /// 申请退款中|1
        /// </summary>
        [Description("申请退款中")]
        Request = 1,

        /// <summary>
        /// 取消退款 | 2
        /// </summary>
        [Description("取消退款")]
        Canceled = 2,

        /// <summary>
        /// 退款失败|3
        /// </summary>
        [Description("退款失败")]
        ReturnFail = 3,

        /// <summary>
        /// 打款中|4
        /// </summary>
        [Description("打款中")]
        WaitReturn = 4,

        /// <summary>
        /// 退款完成|5
        /// </summary>
        [Description("退款完成")]
        Returned = 5,

        /// <summary>
        /// 退款驳回|6
        /// </summary>
        [Description("退款驳回")]
        Reject = 6,

        /// <summary>
        /// 审核通过|7
        /// </summary>
        [Description("审核通过")]
        Approve =7,
    }
}
