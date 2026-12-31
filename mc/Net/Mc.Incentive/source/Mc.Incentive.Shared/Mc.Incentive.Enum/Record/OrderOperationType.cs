using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 订单操作类型
    /// </summary>
    [Description("订单操作类型")]
    public enum OrderOperationType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 下单|1
        /// </summary>
        [Description("下单")]
        PlaceAnOrder = 1,

        /// <summary>
        /// 下单失败|2
        /// </summary>
        [Description("下单失败")]
        PlaceAnOrderFail = 2,

        /// <summary>
        /// 发放赠品|3
        /// </summary>
        [Description("发放赠品")]
        SendGift = 3,

        /// <summary>
        /// 更改订单总的发送状态|4
        /// </summary>
        [Description("更改订单总的发送状态")]
        OrderSendStateChange = 4,

        /// <summary>
        /// 退单|5
        /// </summary>
        [Description("退单")]
        QuitAnOrder = 5,

        /// <summary>
        /// 取消退单|6
        /// </summary>
        [Description("取消退单")]
        CancelQuitOrder = 6,
    }
}
