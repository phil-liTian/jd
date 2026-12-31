using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付回调请求参数
    /// </summary>
    public class CallBackRequest : RequestModel
    {
        /// <summary>
        /// 支付通知字符串
        /// </summary>
        public string NotifyStr { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
}
