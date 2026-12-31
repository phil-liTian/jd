using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request
{
    public class RefundApproveMessageRequest : RequestBase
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
        /// 退款金额
        /// </summary>
        public string price { get; set; }
        /// <summary>
        /// 申请时间
        /// </summary>
        public string applytime { get; set; }
        /// <summary>
        /// 审核时间
        /// </summary>
        public string approvetime { get; set; }

        public RefundApproveMessageRequest()
        {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "refundapprove";
        }
    }
}
