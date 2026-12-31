using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class GetPayTokenRequest: RequestModel
    {
        /// <summary>
        /// Api地址
        /// </summary>
        public string Url;

        /// <summary>
        /// 请求参数
        /// </summary>
        public string Param { get; set; } 
    }
}
