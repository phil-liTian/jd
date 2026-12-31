using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class VerSionModel
    {
        /// <summary>
        /// 版本
        /// </summary>
        public VerSionNumber VerSion { get; set; }
    }

    public class GetVerSionRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    public class GetVerSionResponse : ResponseModel<VerSionModel>
    {

    }
}
