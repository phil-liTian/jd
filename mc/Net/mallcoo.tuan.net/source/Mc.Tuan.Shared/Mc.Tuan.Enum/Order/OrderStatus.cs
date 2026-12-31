using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 订单状态
    /// </summary>
    /// <remarks>
    /// 增加、修改状态时请务必检查支付逻辑
    /// </remarks>
    public enum OrderStatus
    {
        /// <summary>
        /// 初始化（c端显示：待支付）
        /// </summary>
        [Description("初始化")]
        Init = 0,
        /// <summary>
        /// 创建成功（c端显示：待支付）
        /// </summary>
        [Description("待支付")]
        Created = 10,
        /// <summary>
        /// 用户取消订单
        /// </summary>
        [Description("已取消")]
        UserCanceled = 20,
        /// <summary>
        /// 支付过期(c端显示：订单关闭)
        /// </summary>
        [Description("已过期")]
        Expire = 30,
        /// <summary>
        /// 支付成功（c端显示：已支付）
        /// </summary>
        [Description("已支付")]
        Payed = 40,
        /// <summary>
        /// 等待发货
        /// </summary>
        [Description("等待发货")]
        WaitDelivery = 50,
        /// <summary>
        /// 已完成（c端显示：已支付）
        /// </summary>
        [Description("已完成")]
        Deliveried = 60,
        /// <summary>
        /// 发货失败（c端显示：订单关闭）
        /// </summary>
        [Description("发货失败")]
        DeliveryFailed = 61,

        /// <summary>
        /// 发券中（mp端显示,C端不显示）
        /// </summary>
        [Description("发券中")]
        Delivering = 62,
        /// <summary>
        /// 部分发券
        /// </summary>
        [Description("部分发券")]
        Partial = 63,

        /// <summary>
        /// 积分抵扣失败（c端显示：订单关闭）
        /// </summary>
        [Description("积分抵扣失败")]
        ScoreDeductFailed = 70,
        /// <summary>
        /// 拼团已过期（c端显示：订单关闭）
        /// </summary>
        [Description("拼团已过期")]
        GroupExpire = 80,
        /// <summary>
        /// 开团有效期已过
        /// </summary>
        [Description("开团有效期已过")]
        OpenGroupExpire = 90,

        /// <summary>
        ///支付中(现金已支付，积分扣款中)
        /// </summary>
        [Description("支付中")]
        Paying = 100,

    }
}
