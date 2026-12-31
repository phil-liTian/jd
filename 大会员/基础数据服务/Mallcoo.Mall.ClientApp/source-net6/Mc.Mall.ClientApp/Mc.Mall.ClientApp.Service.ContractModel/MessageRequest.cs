using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 轻应用消息处理参数模型
    /// </summary>
    public class MessageRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
    }
}
