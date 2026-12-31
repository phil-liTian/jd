using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.FXDC
{
    public class JudgeMemberRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
    }
}
