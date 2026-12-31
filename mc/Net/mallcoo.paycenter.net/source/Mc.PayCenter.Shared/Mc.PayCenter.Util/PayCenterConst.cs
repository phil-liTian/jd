using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 支付中心常量
    /// </summary>
    public struct PayCenterConst
    {
        /// <summary>
        /// 支付单前辍
        /// </summary>
        public const string PayOrderPre = "PO";

        /// <summary>
        /// 支付合单前缀
        /// </summary>
        public const string CombineOrderPre = "CO";

        /// <summary>
        /// 提现订单
        /// </summary>
        public const string WithdrawOrderPre = "WO";

        /// <summary>
        /// 分账完结订单前缀
        /// </summary>
        public const string ShareOrderPre = "SO";

        /// <summary>
        /// 分账订单前缀
        /// </summary>
        public const string ShareProfitOrderPre = "SPO";
        /// <summary>
        /// 分账回退订单前缀
        /// </summary>
        public const string ShareReturnOrderPre = "SPRO";

        /// <summary>
        /// 分账订单流水前缀
        /// </summary>
        public const string ShareProfitFlowOrderPre = "SPFO";

        /// <summary>
        /// 补差订单前缀
        /// </summary>
        public const string SubsidyOrderPre = "SUO";

        /// <summary>
        /// 补差订单流水前缀
        /// </summary>
        public const string SubsidyProfitFlowOrderPre = "SUFO";

        /// <summary>
        /// 补差回退订单号
        /// </summary>
        public const string SubsidyReturnOrderPre = "SRO";

        /// <summary>
        /// 退款单前辍
        /// </summary>
        public const string RefundOrderPre = "RO";
        /// <summary>
        /// 支付单自增键
        /// </summary>
        public const string PayOrderIncKey = "pc_payment_order";
        /// <summary>
        /// 退款单自增键
        /// </summary>
        public const string RefundOrderIncKey = "pc_refund_order";
        /// <summary>
        /// 拉卡拉订单自增键
        /// </summary>
        public const string LakalaPayIncKey = "lakala_pay";
        /// <summary>
        /// 拉卡拉退单自增键
        /// </summary>
        public const string LakalaRefundIncKey = "lakala_refund";
        /// <summary>
        /// 支付单流水前辍
        /// </summary>
        public const string PayOrderFlowPre = "POF";

        /// <summary>
        /// 报关单前辍
        /// </summary>
        public const string CustomDeclareOrderPre = "CDO";

        /// <summary>
        /// 报关单流水前辍
        /// </summary>
        public const string CustomDeclareOrderFlowPre = "CDFO";


        /// <summary>
        /// 资金出境记录前辍
        /// </summary>
        public const string FundOverseaRecordPre = "FOR";
        /// <summary>
        /// 资金出境单前辍
        /// </summary>
        public const string FundOverseaOrderPre = "FO";
    }
}
