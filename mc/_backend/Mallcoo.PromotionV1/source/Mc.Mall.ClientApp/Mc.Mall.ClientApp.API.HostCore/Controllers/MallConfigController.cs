using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    public class MallConfigController : BaseApiController
    {
        static MallConfigService mcService = new MallConfigService();

        [HttpPost]
        public Task<GetMallConfigResponse> GetByMallID(GetMallConfigRequest request)
        {
            return mcService.GetByMallID(request);
        }
    }
}
