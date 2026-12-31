using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MeiTuan.ContractModel
{
    public class AppKeyRequest : RequestModel
    {
        public long MallID { get; set; }
    }
}
