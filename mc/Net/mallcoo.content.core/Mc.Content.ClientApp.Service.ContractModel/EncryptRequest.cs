using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class EncryptRequest : RequestModel
    {
        /// <summary>
        /// 加密后的参数，前端把json参数加密后传到后端，通过解析成Json后再转换成原参数
        /// </summary>
        public String Data { get; set; }
    }
}
