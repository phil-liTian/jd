using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.other
{
    /// <summary>
    /// 订阅消息类型
    /// </summary>
    public enum SubMessageType
    {
        // 商品类型 1 - 100

        /// <summary>
        /// 价格变更
        /// </summary>
        PRICE_CHANGE = 1,

        /// <summary>
        /// 上下架变更
        /// </summary>
        STATE_CHANGE = 2,

        /// <summary>
        /// 商品基础信息变更
        /// </summary>
        PRODUCT_BASE_UPDATE = 3,

        /// <summary>
        /// 商品不再售卖
        /// </summary>
        PRODUCT_OFF = 4,

        // 订单类型 101 - 200
        /// <summary>
        /// 充值结果
        /// </summary>
        ORDER_RECHARGE_RESULT = 101,

        /// <summary>
        /// 退单结果
        /// </summary>
        ORDER_REFUND_RESULT=201,
    }
}
