using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YL
{
    public class YLQRPointRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string From { get; set; }
        public string Token { get; set; }
    }
}
