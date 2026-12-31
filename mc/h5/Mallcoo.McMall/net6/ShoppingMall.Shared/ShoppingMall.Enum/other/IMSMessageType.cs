using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// ims 消息队列推送类型
    /// </summary>
    public enum IMSMessageType
    {
        /// <summary>
        /// 自提成功 队列推送
        /// </summary>
        PickUpSuccessed=1,

        /// <summary>
        /// 发货成功 队列推送
        /// </summary>
        OrderSendSuccess=2,

        /// <summary>
        /// 用户地址变更 通知
        /// </summary>
        UserAddressChange=4,

        /// <summary>
        /// 订单受理
        /// </summary>
        OrderAccept= 5,

        /// <summary>
        /// 订单确认收货
        /// </summary>
        OrderConfirmReceipt = 6,
    }
}
