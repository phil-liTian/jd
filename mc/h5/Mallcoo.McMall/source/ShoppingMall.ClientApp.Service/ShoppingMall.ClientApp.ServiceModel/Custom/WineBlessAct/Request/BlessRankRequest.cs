using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Request
{
    public class BlessRankRequest : RequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 祝福榜类型
        /// </summary>
        public WineBlessRankType WineBlessRankType { get; set; }
    }
}