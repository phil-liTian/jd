using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class GetOpenIdRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        public string GetSearchKey()
        {
            return $"{Code}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetOpenIdResponse : ResponseModel<string>
    {

    }
}
