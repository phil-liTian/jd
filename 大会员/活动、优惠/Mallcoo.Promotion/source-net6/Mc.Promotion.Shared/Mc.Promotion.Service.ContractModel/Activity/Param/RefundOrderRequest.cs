using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel.Activity
{
    /// <summary>
    /// 申请退单入参
    /// </summary>
    public class RefundOrderRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
    }
}
