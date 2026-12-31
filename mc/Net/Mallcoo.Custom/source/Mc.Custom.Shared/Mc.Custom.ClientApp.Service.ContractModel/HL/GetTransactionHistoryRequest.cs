using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetTransactionHistoryRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public int PhoneCountryCode { get; set; } = 86;//国家电话代码
        public string MobileNumber { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public int Status { get; set; }
        public int QueryScope { get; set; }
        public long PageIndex { get; set; }
        public long PageSize { get; set; }
        public string OrderField { get; set; }
        public string OrderType { get; set; }
    }
}
