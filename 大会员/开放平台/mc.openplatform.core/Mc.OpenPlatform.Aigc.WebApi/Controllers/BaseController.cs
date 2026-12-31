using Mc.OpenPlatform.Aigc.WebApi.Core;
using Mc.OpenPlatform.Client.Auth.Models.DTO;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.Aigc.WebApi.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [ApiController]
    public class BaseController : Controller
    {
        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <returns></returns>

        [Route("GetBasicInfo")]
        public new CheckAPIAuthority GetBasicInfo()
        {
            CheckAPIAuthority checkAPIAuthority = null;
            object configValue = ViewData[nameof(WebConfig.BasicInfo)];
            if (configValue == null)
            {
                return null;
            }

            if (configValue is Authority)
            {
                var authority = (Authority)configValue;
                checkAPIAuthority = ModelConverter.ConvertObject<Authority, CheckAPIAuthority>(authority);
            }
            else
            {
                checkAPIAuthority = (CheckAPIAuthority)configValue;
            }

            return checkAPIAuthority;
        }
    }
}
