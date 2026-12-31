using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 执行退款
    /// </summary>
    public  class AuditRefundRequest:BaseMallIDRequest
    {
        /// <summary>
        /// 退款单id
        /// </summary>
        public long RefundId { get; set; }
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorId { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 状态
        /// 1:审核通过
        /// -1：审核不通过
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string OperationDesc { get; set; }
    }
}
