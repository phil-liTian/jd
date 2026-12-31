using Raven.Rpc.IContractModel;

namespace Mc.Market.Client.Contract
{
    /// <summary>
    /// 验证单个营销活动商品请求参数
    /// </summary>
    public class ActivityGoodsCheckRequest : RequestModel
    {
        /// <summary>
        /// 业务类型,团购传1
        /// </summary>
        public int businessType { get; set; }

        /// <summary>
        /// 商品id
        /// </summary>
        public long goodsId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallId { get; set; }
    }
}
