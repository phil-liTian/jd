using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Log;
using Mc.Incentive.ClientApp.Service.Log;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ErrorController : BaseApiController
    {
        /// <summary>
        /// 满赠详情页-立即参与的要求验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LappResponse> Save(SaveParam request)
        {
            LappResponse response = await JsLogService.GetInstance.Save(request);
            return response;
        }
    }
}