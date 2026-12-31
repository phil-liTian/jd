using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Request
{
    public class MyBlessRequest : RequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 我的祝福类型
        /// </summary>
        public MyBlessType MyBlessType { get; set; }
        /// <summary>
        /// 页数
        /// </summary>
        public int PI { get; set; }
        /// <summary>
        ///页size
        /// </summary>
        public int PS { get; set; }

    }
}