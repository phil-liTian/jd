using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.IMS
{
    /// <summary>
    /// 订单确认收货
    /// </summary>
    public class OrderConfirmReceiptMv
    {
        public OrderConfirmReceiptMv()
        {
        }

        public OrderConfirmReceiptMv(long mallID, long shopID, long userID, string orderNo, decimal totalPrice, string receiptTime, int receiptType)
        {
            MallID = mallID;
            ShopID = shopID;
            UserID = userID;
            OrderNo = orderNo;
            TotalPrice = totalPrice;
            ReceiptTime = receiptTime;
            ReceiptType = receiptType;
        }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        public long UserID { get; set; }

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
