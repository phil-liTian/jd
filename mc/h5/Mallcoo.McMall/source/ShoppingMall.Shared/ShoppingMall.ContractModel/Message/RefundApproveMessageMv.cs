using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message
{
    /// <summary>
    /// 确认退货
    /// </summary>
    public class RefundApproveMessageMv
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public long ReturnOrderID { get; set; }
        /// <summary>
        /// 订单Id
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订单单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 退款积分
        /// </summary>
        public decimal Point { get; set; }
        /// <summary>
        /// 退款申请时间
        /// </summary>
        public string ApplyTime { get; set; }
        /// <summary>
        /// 审核时间
        /// </summary>
        public string Time { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
    }
}
