using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YYWL
{
    public class RealNameRequest : BusinessSourceModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        public string IDCard { get; set; }
        public string Name { get; set; }
    }
}
