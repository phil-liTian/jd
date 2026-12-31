using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request
{
    public class PickUpStartRemindMessageRequest : RequestBase
    {
        /// <summary>
        /// 订单di
        /// </summary>
        public long orderid { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderno { get; set; }
        /// <summary>
        /// 待提货商品
        /// </summary>
        public string productname { get; set; }
        /// <summary>
        /// 可提货时间
        /// </summary>
        public string pickuptime { get; set; }
        /// <summary>
        /// 自提点
        /// </summary>
        public string pickupaddress { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid { get; set; }

        public PickUpStartRemindMessageRequest()
        {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "pickupstartremind";
        }
    }
}
