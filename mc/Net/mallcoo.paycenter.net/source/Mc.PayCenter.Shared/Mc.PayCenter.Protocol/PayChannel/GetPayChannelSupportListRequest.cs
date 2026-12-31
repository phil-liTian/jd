using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{

    /// <summary>
    /// 获取支持得支付渠道列表
    /// </summary>
    public class GetPayChannelSupportListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场Id,默认查询商场当前支持的支付渠道，查询全部支付渠道请传0
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId > 0 ? MallId.ToString() : "";
        }
    }
}
