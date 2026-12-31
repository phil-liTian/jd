using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.XMJZ;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class XMJZFreezeMembersController : BaseController<XMJZFreezeMembersService>
    {

        public async Task<Service.ContractModel.ResponseModel> MQFreezeMembers(MQBonusLimitRequestSub request)
        {
            return await GetResult(baseBusiness.MQFreezeMembers, request);
        }
    }
}
