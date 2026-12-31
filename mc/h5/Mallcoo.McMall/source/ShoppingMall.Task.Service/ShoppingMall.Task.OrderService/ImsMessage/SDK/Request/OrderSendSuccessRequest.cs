using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Request
{
    /// <summary>
    /// 订单发货成功推送IMS 消息模板
    /// </summary>
    public class OrderSendSuccessRequest: RequestBase
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        
        /// <summary>
        /// 发货时间
        /// </summary>
        public string SendTime { get; set; }
    }
}
