using ShoppingMall.ContractModel.ShoppingService.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request
{
    public class PickUpOrderMessageRequest : RequestBase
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
        /// 下单时间
        /// </summary>
        public string ordertime { get; set; }
        /// <summary>
        /// 商品名称 最多显示三个，多的加“等”
        /// </summary>
        public string productname { get; set; }
        /// <summary>
        /// 截止提货时间 格式 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string pickupexptime { get; set; }
        /// <summary>
        /// 自提点
        /// </summary>
        public string pickupaddress { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid { get; set; }

        public PickUpOrderMessageRequest()
        {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "pickuporder";
        }

    }
}
