using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    /// <summary>
    /// 退款
    /// </summary>
    public class RefundOrderRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 后台用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 后台用户名称
        /// </summary>
        public string UserName { get;set; }
        /// <summary>
        /// 订单ID集合
        /// </summary>
        public List<long> OrderIDList { get; set; }
    }
}