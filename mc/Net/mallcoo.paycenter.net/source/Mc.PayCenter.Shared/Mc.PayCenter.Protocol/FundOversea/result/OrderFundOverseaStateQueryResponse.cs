using Mc.PayCenter.Enum.FundOversea;
using System;

namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 订单出境状态查询
    /// </summary>
    public class OrderFundOverseaStateQueryResponse
    {
        /// <summary>
        /// 业务出境单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }

        /// <summary>
        /// 支付中心出境单号
        /// </summary>
        public string PayFundOverseaOrderId { get; set; }

        /// <summary>
        /// 渠道出境单号
        /// </summary>
        public string ChannelFundOverseaOrderId { get; set; }

        /// <summary>
        /// 出境状态：1、未出境 2、已受理 3、出境成功 4、出境失败
        /// </summary>
        public FundOverseaOrderState FundOverseaState { get; set; }

        /// <summary>
        /// 出境失败原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// 需要出境的人民币金额，单位：分
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 真实出境的外币金额，单位：该币种最小计价单位，当result为SUCCESS时有这个字段
        /// </summary>
        public int ForeignAmount { get; set; }

        /// <summary>
        /// 出境的目标币种，由商户在资金出境申请接口传入
        /// </summary>
        public string ForeignCurrency { get; set; }

        /// <summary>
        /// 汇率,当result为SUCCESS时有这个字段，标价币种与支付币种的兑换比例乘以10的8次方即为此值，例如美元兑换人民币的比例为6.5，则rate=650000000
        /// </summary>
        public int Rate { get; set; }

        /// <summary>
        /// 购汇时间,当result为SUCCESS时有这个字段
        /// </summary>
        public DateTime ExchangeRateTime { get; set; }

        /// <summary>
        /// 预计购汇时间,当result为ACCEPT时可能有这个字段，以实际结果为准
        /// </summary>
        public DateTime EstinmateExchangeRateTime { get; set; }

        /// <summary>
        /// 真正出境的人民币金额，单位：分，如果是二级商户承担手续费且非收支分离，该金额=请求出境金额-手续费，否则该金额=请求出境金额
        /// </summary>
        public int DepartureAmount { get; set; }

        /// <summary>
        /// 手续费人民币金额,，单位：分
        /// </summary>
        public int Fee { get; set; }

        /// <summary>
        /// 手续费承担商户号
        /// </summary>
        public string ChargeMchNo { get; set; }

        /// <summary>
        /// 手续费承担账户
        /// </summary>
        public string ChargeAccountType { get; set; }
    }
}
