using Raven.Rpc.IContractModel;
using System;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Request
{
    public class SendBlessRequest : RequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 祝福发起人昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 祝福语
        /// </summary>
        public string BlessMsg { get; set; }
        /// <summary>
        /// 祝福接受人昵称
        /// </summary>
        public string AcceptNickName { get; set; }
    }
}