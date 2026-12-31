using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.Park.Service.ContractModel
{
    public class ETCCallBackModel
    {
    }

    public class ETCCallBackRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 参数
        /// </summary>
        public string param { get; set; }

        /// <summary>
        public string GetSearchKey()
        {
            return $"{param}";
        }
    }
}
