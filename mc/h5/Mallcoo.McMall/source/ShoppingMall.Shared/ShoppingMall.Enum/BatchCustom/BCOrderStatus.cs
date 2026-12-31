using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.BatchCustom
{
    /// <summary>
    ///  批量定制单状态
    /// </summary>
    public enum BCOrderStatus
    {
        /// <summary>
        /// None
        /// </summary>
        [Description("None")]
        None = 0,

        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        UnPay = 1,

        /// <summary>
        /// 已支付
        /// </summary>
        [Description("已支付")]
        Payed = 2,

        /// <summary>
        /// 生成中
        /// </summary>
        [Description("生成中")]
        OnCreate = 3,

        /// <summary>
        /// 部分生成订单
        /// </summary>
        [Description("部分生成订单")]
        PartCompleted = 4,

        /// <summary>
        /// 已生成订单
        /// </summary>
        [Description("已生成订单")]
        Completed = 5,

        /// <summary>
        /// 生成订单失败
        /// </summary>
        [Description("生成订单失败")]
        CompleteFail = 97,

        /// <summary>
        /// 已取消(用户取消)
        /// </summary>
        [Description("已取消")]
        CancelByUser = 98,

        /// <summary>
        /// 已取消(超时系统取消)
        /// </summary>
        [Description("已取消")]
        CancelBySystem = 99,
    }
}
