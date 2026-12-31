using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.PaymentOrder
{
    public class PaymentOrderModel
    {
        public string Id { get; set; }
        public string CombineOrderId { get; set; }
        public string OrderNo;
        public string Channel { get; set; }
        public string TransactionId { get; set; }
        public bool IsSubsidy { get; set; }
        public bool IsSharing { get; set; }
        /// <summary>
        /// 是否需要冻结
        /// </summary>
        public bool IsNeedFreeze { get; set; }
        public string ExtensionString { get; set; }
        public decimal Amount { get; set; }
        public decimal RefundableAmonut { get; set; }
        public double SubsidyAmount { get; set; }
        public string AppName { get; set; }
        public string AccountName { get; set; }
        public string FreezeStateDesc { get; set; }
        public string PayStateDesc { get; set; }
        public string CreateTime { get; set; }
        public string PaymentTime { get; set; }
        public bool HasRefund { get; set; }
        public bool ShowShareOrder { get; set; }
        /// <summary>
        /// 支付渠道收款账号
        /// </summary>
        public string PayeeAccount { get; set; }
        /// <summary>
        /// 是否需要资金出境
        /// </summary>
        public bool IsNeedFundOversea { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; }
    }
}