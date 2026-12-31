using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Request
{
    /// <summary>
    /// 订单确认收货
    /// </summary>
    public class OrderConfirmReceiptRequest:RequestBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 确认时间
        /// </summary>
        public string ReceiptTime { get; set; }

        /// <summary>
        /// 收货方式;枚举 1手动 2 自动
        /// </summary>
        public int ReceiptType { get; set; }
    }
}
