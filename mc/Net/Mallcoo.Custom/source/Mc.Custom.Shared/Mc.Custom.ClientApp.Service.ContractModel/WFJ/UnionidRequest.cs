using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WFJ
{
    public  class UnionIdRequest : RequestModel
    {
        public long MallID { get; set; }

        public string Code { get; set; }
    }
}
