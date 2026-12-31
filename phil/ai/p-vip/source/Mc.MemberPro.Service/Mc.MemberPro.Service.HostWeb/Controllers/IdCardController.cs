using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Service.HostCore.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.MemberPro.Service.HostCore.Controllers
{
    [Route("IdCard/Operate/v1")]
    public class IdCardController : BaseApiController
    {
        private readonly IdCardService idCardService;

        public IdCardController(IdCardService idCardService)
        {
            this.idCardService = idCardService;
        }

        /// <summary>
        /// 
        /// </summary>
        [Route("CheckAuthentication")]
        [HttpPost]
        public async Task<ResponseModel<CheckIdCardAuthenticationModel>> CheckIdCardAuthentication(CheckIdCardAuthenticationRequest request)
        {
            return await idCardService.CheckIdCardAuthentication(request, WebConfig.IdCardAuthen_PerUserCount, WebConfig.IdCardAuthen_PerDayMallCount);
        }
    }
}
