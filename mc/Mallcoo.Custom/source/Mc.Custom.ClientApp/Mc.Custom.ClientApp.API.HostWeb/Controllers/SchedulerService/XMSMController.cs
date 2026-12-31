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

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class XMSMController : BaseController<XMSMService>
    {
        public async Task<ResponseModel> MerchantSynchJob()
        {
            return await DoService(baseBusiness.MerchantSynchJob);
        }
    }
}
