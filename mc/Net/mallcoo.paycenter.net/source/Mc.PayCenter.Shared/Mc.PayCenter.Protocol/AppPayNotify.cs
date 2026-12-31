using System;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付中心通知APP参数
    /// </summary>
    public class AppPayNotify:RequestModel,ISearchKey
    {
        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PaymentTime { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 支付渠道
        /// 1微信公众号支付
        /// 2支付宝收银台支付
        /// 3微信APP支付
        /// 4支付宝APP支付
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 购买者用户ID（第三方）
        /// </summary>
        public string Buyer { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return PayOrderId;
        }
    }
}
