using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Models
{
    public class SearchManualRefundOrderModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public int MallID { get; set; }
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 手动退款处理状态
        /// </summary>
        public ManualRefundState DisposeState { get; set; }
        /// <summary>
        /// 退款单ID
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// 第三方单号
        /// </summary>
        public string TransactionId { get; set; }
    }
}
