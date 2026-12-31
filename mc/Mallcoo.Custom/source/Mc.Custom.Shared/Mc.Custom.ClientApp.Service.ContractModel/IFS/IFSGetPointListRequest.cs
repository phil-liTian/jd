using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.IFS
{
    public class IFSGetPointListRequest : RequestModel, ISearchKey
    {
        public long mid { get; set; }
        public long uid { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{mid},uid:{uid}";
        }
    }
}
