using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Dev.Param;
using Mc.OpenPlatform.ClientApp.Service.Dev;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;


namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Dev.Controllers.V1
{
    /// <summary>
    /// 开发者 访问量很少，一年才100次左右
    /// </summary>
    [Route("Dev/v1")]
    public class DevController:BaseController
    {
        #region 初始化

        /// <summary>
        /// 开发者服务
        /// </summary>
        private static DevService devService = new DevService();

        #endregion


        [HttpPost]
        [Route("Get/AppList")]
        public async Task<APIResponse<List<AppModel>>> GetAppList([FromBody]GetAppListParam param)
        {
            if (param == null || (param.MallID.HasValue && param.MallID.Value<=0))
                return ResponseBuilder.Create<List<AppModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<AppModel>>(ClientCode.BasicInfoIsNull);

            var result = await devService.GetAppList(basicInfo.DevID,param.MallID);

            return result;
        }


    }


}
