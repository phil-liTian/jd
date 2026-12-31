using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request.Custom
{
    /// <summary>
    /// 转库成功
    /// </summary>
    public class TransferSuccessMessageRequest : RequestBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderno { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string productname { get; set; }

        /// <summary>
        /// 储存方式
        /// </summary>
        public string depositname { get; set; }

        /// <summary>
        /// 储存时间
        /// </summary>
        public string transferdate { get; set; }

        public TransferSuccessMessageRequest()
        {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "transfer_success";
        }
    }
}
