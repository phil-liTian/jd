using Mc.PayCenter.Enum.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.FundOversea
{
    public class FundOverseaRecordDTO
    {
        public string ID { get; set; }

        /// <summary>
        /// 业务出境订单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }
        /// <summary>
        /// 渠道出境单号
        /// </summary>
        public string ChannelFundOverseaOrderId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PaymentOrderId { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付渠道订单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 资金出境状态
        /// </summary>
        public FundOverseaOrderState Status { get; set; }
        /// <summary>
        /// 出境结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 出境失败的原因
        /// </summary>
        public string FailReason { get; set; }
        /// <summary>
        /// 购汇时间
        /// </summary>
        public DateTime ExchangeRateTime { get; set; }

        /// <summary>
        /// 预计购汇时间
        /// </summary>
        public DateTime EstimateExchangeRateTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 变更时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}