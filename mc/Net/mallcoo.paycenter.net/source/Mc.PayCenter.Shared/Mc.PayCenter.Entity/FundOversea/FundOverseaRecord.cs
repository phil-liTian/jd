using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity.FundOversea
{
    /// <summary>
    /// 出境记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaRecord : IEntity<string>
    {
        /// <summary>
        /// 支付中心出境记录主键
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 支付中心出境订单主键
        /// </summary>
        public string FundOverseaOrderId { get; set; }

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
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 店铺Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        ///商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 商品的名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 手续费承担商户号
        /// </summary>
        public string ChargeMchNo { get; set; }
        /// <summary>
        /// 手续费承担账户：基本账户或者手续费账户
        /// </summary>
        public string ChargeAccountType { get; set; }
        /// <summary>
        /// 业务
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 请求出境人民币金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 真正出境的人民币金额，单位：分，如果是二级商户承担手续费且非收支分离，该金额=请求出境金额-手续费，否则该金额=请求出境金额
        /// </summary>
        public long DepartureAmount { get; set; }

        /// <summary>
        /// 资金出境手续费人民币金额，单位：分
        /// </summary>
        public long Fee { get; set; }
        /// <summary>
        /// 汇率，标价币种与支付币种的兑换比例乘以10的8次方即为此值，例如美元兑换人民币的比例为6.5，则rate=650000000
        /// </summary>
        public long Rate { get; set; }
        /// <summary>
        /// 外币币种
        /// </summary>
        public CurrencyType ForeignCurrency { get; set; }
        /// <summary>
        /// 真实出境外币金额
        /// </summary>
        public long ForeignAmount { get; set; }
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExchangeRateTime { get; set; }

        /// <summary>
        /// 预计购汇时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EstimateExchangeRateTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
