using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel
{
    public class BaseBIAPIRequest : RequestModel
    {
        public string Action { get; set; }
        public long MallID { get; set; }
        public List<long> MallIDs { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string DateType { get; set; }
    }
}
