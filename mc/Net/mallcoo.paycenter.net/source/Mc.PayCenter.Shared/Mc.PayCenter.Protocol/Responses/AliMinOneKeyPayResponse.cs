namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 支付宝小程序一键支付响应数据（仅供车场使用）
    /// 在支付单响应数据（PayOrderResponse）的基础上，附加支付宝小程序预下单完成后的相关字段
    /// </summary>
    public class AliMinOneKeyPayResponse : PayOrderResponse
    {
        /// <summary>
        /// 支付宝交易号（trade_no），小程序端用于唤起收银台
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 支付宝小程序支付参数（等同于 TradeNo）
        /// </summary>
        public string Sn { get; set; }

        /// <summary>
        /// 支付单流水号
        /// </summary>
        public string PayOrderFlowId { get; set; }

        /// <summary>
        /// 支付完成跳转链接
        /// </summary>
        public string OrderResultUrl { get; set; }
    }
}