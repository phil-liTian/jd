using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.BatchCustom
{
    /// <summary>
    /// 团单相关事件
    /// </summary>
    public enum BCOrderEvent
    {
        /// <summary>
        /// 订单生成
        /// </summary>
        Created=10,

        /// <summary>
        /// 订单取消
        /// </summary>
        Cancel=20,

        /// <summary>
        /// 支付成功
        /// </summary>
        Payed=30,

        /// <summary>
        /// 申请退款
        /// </summary>
        Refund=40,
    }
}
