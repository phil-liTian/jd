using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 申请退款接口入参
    /// </summary>
    public class ApplyRefundRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundPrice { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundReason { get; set; }

        /// <summary>
        /// 作废发放权益ID集合
        /// </summary>
        public List<long> PrivilegeIDList { get; set; }
    }
}
