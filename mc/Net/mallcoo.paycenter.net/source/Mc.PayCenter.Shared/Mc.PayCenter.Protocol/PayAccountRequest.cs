using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付账户请求参数
    /// </summary>
    public class PayAccountRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderNo;
        }
    }
}
