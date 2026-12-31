using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.Order
{
    /// <summary>
    /// 付费会员提交订单 回参DTO
    /// </summary>
    public class OrderSubmitModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
    }
}
