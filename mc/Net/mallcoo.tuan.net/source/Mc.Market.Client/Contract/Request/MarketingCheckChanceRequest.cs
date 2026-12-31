using Raven.Rpc.IContractModel;

namespace Mc.Market.Client.Contract.Request
{
    public class MarketingCheckChanceRequest : RequestModel
    {
        public long MallId { get; set; }
        public int BusinessType { get; set; }
        public long GoodsId { get; set; }
        public long UserId { get; set; }
    }
}
