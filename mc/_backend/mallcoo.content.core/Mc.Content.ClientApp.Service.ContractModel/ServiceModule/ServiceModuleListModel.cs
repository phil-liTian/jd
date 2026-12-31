using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class ServiceModuleListModel
    {
        public List<ServiceModuleDetailModel> List;
    }

    public class ServiceModuleListResponse : ResponseModel<ServiceModuleListModel>
    {

    }

    public class ServiceModuleListRequest: RequestModel
    {
        public long MallID { get; set; }
    }
}
