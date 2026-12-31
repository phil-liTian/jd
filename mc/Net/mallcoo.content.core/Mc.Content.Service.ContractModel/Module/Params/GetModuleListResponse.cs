using Mc.Content.Service.ContractModel.Module.Model;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Module.Params
{
    /// <summary>
    /// 服务模块列表返回
    /// </summary>
    public class GetModuleListResponse : ResponseModel<List<ServiceModuleModel>>
    {

    }
}