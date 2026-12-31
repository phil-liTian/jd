using Raven.Rpc.IContractModel;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response
{
    public class GetBlessRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 祝福唯一Code
        /// </summary>
        public string BlessCode { get; set; }
    }
}