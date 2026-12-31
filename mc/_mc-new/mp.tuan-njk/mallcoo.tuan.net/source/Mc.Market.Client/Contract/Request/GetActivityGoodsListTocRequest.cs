using Raven.Rpc.IContractModel;

namespace Mc.Market.Client.Contract.Request
{
    /// <summary>
    /// 根据商品列表查询相关商品营销信息
    /// </summary>
    public class GetActivityGoodsListTocRequest : RequestModel
    {
        /// <summary>
        /// 业务类型团购传1
        /// </summary>
        public int businessType { get; set; }
        /// <summary>
        /// 商品集合id
        /// </summary>
        public List<long> goodsIdList { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long mallId { get; set; }
    }
}
