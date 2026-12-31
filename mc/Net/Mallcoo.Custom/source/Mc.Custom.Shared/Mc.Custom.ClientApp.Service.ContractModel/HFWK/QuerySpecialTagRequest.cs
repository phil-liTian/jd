using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HFWK
{
    public class QuerySpecialTagRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
