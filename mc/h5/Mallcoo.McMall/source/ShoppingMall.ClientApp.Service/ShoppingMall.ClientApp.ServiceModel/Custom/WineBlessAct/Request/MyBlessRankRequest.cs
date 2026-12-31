using Raven.Rpc.IContractModel;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Request
{
    public class MyBlessRankRequest : RequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
    }
}