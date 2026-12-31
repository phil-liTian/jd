using Raven.Rpc.IContractModel;

namespace Mc.Market.Client.Contract
{
    /// <summary>
    /// 下单请求参数
    /// </summary>
    public class CreateOrderRequest : RequestModel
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

        /// <summary>
        /// 第三方传入的订单ID
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long userId { get; set; }

        /// <summary>
        /// 下单数量
        /// </summary>
        public long goodsCount { get; set; }
    }
}
