using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 后台手动给用户退款
    /// </summary>
    public class RefundByHandReuqest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 订单明细Id
        /// </summary>
        public long OrderDetailId { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int Qty { get; set; }
    }
}
