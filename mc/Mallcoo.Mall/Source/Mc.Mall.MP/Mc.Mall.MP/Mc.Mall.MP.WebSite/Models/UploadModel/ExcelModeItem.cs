using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// excel数据
    /// </summary>
    public class ExcelModeItem
    {
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayCenterOrderID { get; set; }
        /// <summary>
        /// 需要退款金额
        /// </summary>
        public decimal Amount { get; set; }
    }
}