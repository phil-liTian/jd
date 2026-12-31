using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.ClientApp.API.ContractModel
{
    /// <summary>
    /// 支付回调参数模型
    /// </summary>
    public class CallBackRequestModel:RequestModel
    {
        /// <summary>
        /// 通知字符串
        /// </summary>
        public string NotifyStr { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
}
