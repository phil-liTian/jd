using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.YXCMEGA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class YXCMEGAController : BaseController<YXCMEGAService>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MemberGradeChangeDataSync()
        {
            //await baseBusiness.ProjectDataSync();
            //return new ResponseModel();
            return await DoService(baseBusiness.MemberGradeChangeDataSync);
        }
    }
}