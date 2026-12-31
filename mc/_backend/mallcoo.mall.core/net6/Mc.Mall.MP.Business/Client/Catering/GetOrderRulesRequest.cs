using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Catering.ClientApp.Service.ContractModel
{
    public class GetOrderRulesRequest : RequestModel
    {
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
    }
}
