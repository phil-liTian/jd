using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    public class UpdatePayentardRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        public string SuperCard { get; set; }
        public string PaymentCardExpiredDate { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
}
