using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.Identity;
using Mc.OpenPlatform.Service.Identity;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using Mc.OpenPlatform.Service.WebApi.Controllers;

namespace Mc.OpenPlatform.Service.WebApi.Area.Identity.Controllers.V1
{
    /// <summary>
    /// 开放平台-认证、鉴权
    /// </summary>
    [Route("Identity/v1")]
    public class IdentityController : BaseController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CheckOpenAuth")]
        public async Task<ResponseModel<CheckAPIAuthority>> CheckOpenAuth(CheckOpenAuthParam request)
        {
            var response = await IdentityService.GetInstance.CheckOpenAuth(request);

            return response;
        }


    }

}
