using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.UnionPay
{
    public class GetPayMemberConfigRequest : RequestModel, ISearchKey
    {
        public long? MallID { get; set; }
        public string MctCode { get; set; }
        public string GetSearchKey()
        {
            if (MallID.HasValue)
            {
                return $"mid:{MallID}";
            }
            else
            {
                return $"MctCode:{MctCode}";
            }
        }
    }
}
