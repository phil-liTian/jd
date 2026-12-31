using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    public class IsPassIdCheckResponse : ResponseModel<IsPassIdCheck>
    {

    }
    public class IsPassIdCheck
    {
        public bool IsPass { get; set; }
        public string Name { get; set; }
        public string IdNo { get; set; }
    }
}
