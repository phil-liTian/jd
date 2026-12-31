using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 订阅消息节点枚举
    /// </summary>
    public enum SubscribeMsgNodeType
    {
        /// <summary>
        /// 去支付
        /// </summary>
        Order_Pay=1,

        /// <summary>
        /// 提交申请退款、提交申请售后
        /// </summary>
        Apply_Refund = 2,

        /// <summary>
        /// 开售提醒
        /// </summary>
        Sale_Remind=3,

        /// <summary>
        /// 拼团订单去支付
        /// </summary>
        GroupOrder_Pay=4,


        /// <summary>
        /// 定制单去支付
        /// </summary>
        Custom_Pay=50,

        /// <summary>
        /// 转库
        /// </summary>
        Warehouser_Transfer = 51,
    }
}
