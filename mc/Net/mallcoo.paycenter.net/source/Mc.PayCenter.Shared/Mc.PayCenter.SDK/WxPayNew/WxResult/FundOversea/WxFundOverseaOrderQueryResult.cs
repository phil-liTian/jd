using Mc.PayCenter.SDK.WxPayNew.WxResult;

namespace Mc.PayCenter.SDK.WxPayNew
{

    /// <summary>
    /// 资金出境查询结果
    /// </summary>
    public class WxFundOverseaOrderQueryResult : WxPayNewBaseResult
    {
        /// <summary>
        ///商户出境单号
        /// </summary>
        public string out_order_id { get; set; }

        /// <summary>
        ///二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 微信出境单号
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        ///出境结果,ACCEPT：已受理  SUCCESS：出境成功 FAIL：出境失败
        /// </summary>
        public string result { get; set; }

        /// <summary>
        ///出境失败的原因当result为FAIL时，会出现此字段，标明出境失败原因，如果是SYSTEM_ERROR可以重新发起重试
        /// </summary>
        public string fail_reason { get; set; }

        /// <summary>
        /// 请求出境人民币金额，单位为分
        /// </summary>
        public long amount { get; set; }

        /// <summary>
        ///真实出境外币金额
        /// </summary>
        public long foreign_amount { get; set; }
        /// <summary>
        /// 外币币种
        /// </summary>
        public string foreign_currency { get; set; }

        /// <summary>
        /// 汇率
        /// </summary>
        public long rate { get; set; }

        /// <summary>
        ///购汇时间
        /// </summary>
        public string exchange_rate_time { get; set; }

        /// <summary>
        /// 预计购汇时间
        /// </summary>
        public string estimate_exchange_rate_time { get; set; }

        /// <summary>
        ///真实出境人民币金额
        /// </summary>
        public long departure_amount { get; set; }
        /// <summary>
        /// 手续费人民币金额
        /// </summary>
        public long fee { get; set; }

        /// <summary>
        /// 手续费承担商户号
        /// </summary>
        public string charge_mchid { get; set; }


        /// <summary>
        /// 手续费承担账户
        /// </summary>
        public string charge_account_type { get; set; }
    }
}
