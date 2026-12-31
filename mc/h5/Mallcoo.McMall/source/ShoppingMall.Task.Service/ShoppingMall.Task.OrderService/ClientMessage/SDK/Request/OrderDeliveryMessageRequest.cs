using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request
{
    /// <summary>
    /// 发货
    /// </summary>
    public class OrderDeliveryMessageRequest : RequestBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid { get; set; }
        /// <summary>
        /// 订单id
        /// </summary>
        public long orderid { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderno { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string productname { get; set; }
        /// <summary>
        /// 下单时间
        /// </summary>
        public string ordertime { get; set; }
        /// <summary>
        /// 发货时间
        /// </summary>
        public string deliverytime { get; set; }

        public OrderDeliveryMessageRequest()
        {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "orderdelivery";
        }
    }
}
