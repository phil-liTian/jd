using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YDG
{
    public class GetPayConfigRequest: RequestModel
    {
        public long MallID { get; set; }
        public long type { get; set; }
    }
}
