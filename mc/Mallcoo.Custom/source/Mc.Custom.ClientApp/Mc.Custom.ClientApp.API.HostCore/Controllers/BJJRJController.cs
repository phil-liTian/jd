using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.BJJRJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class BJJRJController : BaseApiController
    {
        public async Task<BJJRJOpenOrBindingMallCardResponse> OpenOrBindingMallCard(BJJRJOpenOrBindingMallCardRequest request)
        {
            return await BJJRJService.OpenOrBindingMallCard(request);
        }
    }
}
