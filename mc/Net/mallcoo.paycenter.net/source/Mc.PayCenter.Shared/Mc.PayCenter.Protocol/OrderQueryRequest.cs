using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付单或退款单查询参数
    /// </summary>
    public class OrderQueryRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付单号或退款单号
        /// </summary>
        public string OrderNo { get; set; }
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
