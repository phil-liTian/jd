using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.McNotify
{
    public class FundOverseaOrderQueryResult
    {
        /// <summary>
        /// 结果状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        /// 渠道出境单号
        /// </summary>
        public string ChannelOrderId { get; set; }

        /// <summary>
        /// 出境结果
        /// </summary>
        public string Result { get; set; }

        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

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
        public string ForeignCurrency { get; set; }
        /// <summary>
        /// 真实出境外币金额
        /// </summary>
        public long ForeignAmount { get; set; }
        /// <summary>
        /// 真实出境人民币金额
        /// </summary>
        public long DepartureAmount { get; set; }

        /// <summary>
        /// 手续费承担商户号
        /// </summary>
        public string ChargeMchNo { get; set; }

        /// <summary>
        /// 购汇时间
        /// </summary>
        public DateTime ExchangeRateTime { get; set; }

        /// <summary>
        /// 预计购汇时间
        /// </summary>
        public DateTime EstimateExchangeRateTime { get; set; }

        /// <summary>
        /// 手续费承担账户
        /// </summary>
        public string ChargeAccountType { get; set; }

    }
}
