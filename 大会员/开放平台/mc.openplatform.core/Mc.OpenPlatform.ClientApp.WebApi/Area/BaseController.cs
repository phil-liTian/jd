using Mc.OpenPlatform.Client.Auth.Controllers;
using Mc.OpenPlatform.Client.Auth.Models.DTO;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [ApiController]
    public class BaseController : Controller//OpenAuthController
    {

        #region 获取基础信息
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

        /// <summary>
        /// 挂起一会儿(100ms为单位)
        /// </summary>

        [Route("HangMoment")]
        public void HangMoment(int num = 5)
        {
            int msUnit = 100;
            DateTime startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < msUnit * num)
            {
                //To do nothing ,just hang there...
            }
        }

        #endregion

    }
}
