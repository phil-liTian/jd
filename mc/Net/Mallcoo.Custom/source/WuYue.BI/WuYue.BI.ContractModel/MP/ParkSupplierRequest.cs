using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.MP
{
    public class AddParkSupplierRequest : RequestModel
    {
        public long ID { get; set; }
        public string SupplierName { get; set; }
    }

    public class GetParkSupplierRequest : RequestModel
    {
        public long ID { get; set; }
    }
    public class GetParkSupplierListRequest : PageRequestModel
    {

    }
}
