using Raven.Rpc.IContractModel;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Request
{
    public class AcceptdBlessRequest : RequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 祝福唯一Code
        /// </summary>
        public string BlessCode { get; set; }
    }
}