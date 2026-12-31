using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class WitnessController : BaseApiController
    {
        private static WitnessService witnessService = new WitnessService();
        /// <summary>
        /// 见证者
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<long>> Next(WitnessRequest request)
        {
            var next = await witnessService.Next(request.MallID, UID);
            return new ResponseModel<long> { Data = next };
        }
    }
}
