using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 退款单传输对象
    /// </summary>
    public class RefundOrderDto
    {
        /// <summary>
        /// 退款单号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 退款现金
        /// </summary>
        public decimal Cash { get; set; }
        /// <summary>
        /// 退还积分
        /// </summary>
        public decimal Score { get; set; }
        /// <summary>
        /// 申请退款时间戳
        /// </summary>
        public long ApplyTimestamp { get; set; }
        /// <summary>
        /// 退款审核时间戳
        /// </summary>
        public long AuditTimestamp { get; set; }
        /// <summary>
        /// 退款时间戳
        /// </summary>
        public long RefundTimestamp { get; set; }
        /// <summary>
        /// 用户撤销时间戳
        /// </summary>
        public long UserCancelTimestamp { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public OrderRefundStatus RefundStatus { get; set; }
        /// <summary>
        /// 退款理由
        /// </summary>
        public string RefundReason { get; set; }
        /// <summary>
        /// 退款流程
        /// </summary>
        public OrderRefundFlow RefundFlow { get; set; }
        /// <summary>
        /// 退款渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 手动退款渠道
        /// </summary>
        public string ManualRefundChannel { get; set; }
        /// <summary>
        /// 手动退款时间戳
        /// </summary>
        public long ManualRefundTimestamp { get; set; }
    }
}
