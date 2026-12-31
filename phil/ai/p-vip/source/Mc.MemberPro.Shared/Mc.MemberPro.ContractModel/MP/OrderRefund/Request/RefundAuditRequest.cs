using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 退款单审核 接口入参
    /// </summary>
    public class RefundAuditRequest : BaseRequest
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
        /// 退款单编号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 审核通过（true：通过，false：驳回）
        /// </summary>
        public bool AuditPass { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string AuditRejectReason { get; set; }
    }
}
