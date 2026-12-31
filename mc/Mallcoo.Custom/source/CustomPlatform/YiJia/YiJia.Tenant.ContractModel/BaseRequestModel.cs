using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel
{
    public class BaseRequestModel : RequestModel
    {
        public string StartDate { get; set; }
        public DateTime StartDateTime
        {
            get
            {
                return DateTime.Parse(StartDate);
            }
        }
        public string EndDate { get; set; }

        public DateTime EndDateTime
        {
            get
            {
                return DateTime.Parse(EndDate);
            }
        }
    }
}
