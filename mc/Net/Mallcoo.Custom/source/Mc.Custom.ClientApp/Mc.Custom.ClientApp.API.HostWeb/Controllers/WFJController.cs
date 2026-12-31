using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.WFJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class WFJController : BaseApiController
    {

        /// <summary>
        /// 获取unionid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetUnionId(UnionIdRequest request)
        {
            return await WFJService.GetUnionId(request);
        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetBaseUserInfo(UnionIdRequest request)
        {
            return await WFJService.GetBaseUserInfo(request);
        }
    }
}
