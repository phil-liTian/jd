using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class InterfaceModel
    {
        public bool isNormal { get; set; } = false;

        public string parkTel { get; set; }
    }
    public class GetInterfaceRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long parkID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{parkID}";
        }
    }

    public class GetInterfaceResponse : ResponseModel<InterfaceModel>
    {

    }
}
