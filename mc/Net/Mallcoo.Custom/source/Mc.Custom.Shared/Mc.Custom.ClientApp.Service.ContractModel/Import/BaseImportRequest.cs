using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Import
{
    public class BaseImportRequest : RequestModel, ISearchKey
    {
        public long ID { get; set; }

        public string GetSearchKey()
        {
            return ID.ToString();
        }
    }
}
