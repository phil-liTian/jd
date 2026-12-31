using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MallCard
{
    public class GetMallCardGradeChangeRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
}
