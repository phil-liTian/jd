using Mc.OpenPlatform.Service.ContractModel;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.Entity;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Mc.OpenPlatform.Service.WebApi.Controllers;
using Mc.OpenPlatform.MP.Service.Basic;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic;
using Mc.OpenPlatform.MP.Code;

namespace Mc.Openplatform.Service.WebApi.Area.Custom.Controllers
{
    [Route("App")]
    public class AppController : BaseController
    {
        private readonly AppService _appService;

        public AppController()
        {
            _appService = new AppService();
        }

        /// <summary>
        /// 获取简化的App信息
        /// </summary>
        /// <param name="appId">应用ID</param>
        /// <returns>简化的App信息</returns>
        [HttpPost("GetApp")]
        public async Task<MPResponse<GetAppByAPPIDModel>> GetApp(string appId)
        {
            var param = new GetAppByAPPIDParam
            {
                APPID = appId
            };

            return await _appService.GetSimpleAppByAPPID(param);
        }
    }
}
