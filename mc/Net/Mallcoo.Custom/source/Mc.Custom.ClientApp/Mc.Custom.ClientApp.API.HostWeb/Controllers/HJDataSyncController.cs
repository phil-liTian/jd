using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.HeJing;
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
    /// 合景更新会员信息
    /// </summary>
    public class HJDataSyncController : BaseController<HJDataSyncService>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MemberDataSync()
        {
            //await baseBusiness.MemberDataSync();
            //return new ResponseModel();
            return await DoService(baseBusiness.MemberDataSync);
        }
    }
}