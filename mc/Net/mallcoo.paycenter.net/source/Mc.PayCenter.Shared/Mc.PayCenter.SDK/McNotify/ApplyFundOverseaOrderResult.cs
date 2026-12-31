using Mc.PayCenter.Enum;

namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// 渠道出境结果
    /// </summary>
    public class ApplyFundOverseaOrderResult
    {
        /// <summary>
        /// 结果状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        /// 渠道出境单号
        /// </summary>
        public string OrderId { get; set; }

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
        /// 外币币种
        /// </summary>
        public CurrencyType ForeignCurrency { get; set; }
    }
}
