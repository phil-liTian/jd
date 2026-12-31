using Mc.Custom.ClientApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// IGC
    /// </summary>
    public class IGCController : BaseApiController
    {
        /// <summary>
        /// IGC各等级会员报表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CardMembershipLevelJob(BaseRequest request)
        {
            await IGCService.CardMembershipLevelJob();
            return new ResponseModel() { };
        }
    }
}