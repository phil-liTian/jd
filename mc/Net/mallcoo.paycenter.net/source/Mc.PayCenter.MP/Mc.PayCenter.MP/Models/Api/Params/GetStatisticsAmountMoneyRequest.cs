using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.Api.Params
{

    /// <summary>
    /// 获取统计金额请求参数
    /// </summary>
    public class GetStatisticsAmountMoneyRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PayState PayState { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 支付开始时间
        /// </summary>
        public DateTime? StartPaymentTime { get; set; }

        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime? EndPaymentTime { get; set; }

        /// <summary>
        /// 支付开始时间
        /// </summary>
        public DateTime? StartPaymentTime2 { get; set; }

        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime? EndPaymentTime2 { get; set; }
        /// <summary>
        /// 第三方单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 支付合单号
        /// </summary>
        public string CombineOrderId { get; set; }

        /// <summary>
        /// 收款方信息
        /// </summary>
        public string Payee { get; set; }

        /// <summary>
        /// 支付渠道收款账号
        /// </summary>
        public string PayeeAccount { get; set; }
    }
}