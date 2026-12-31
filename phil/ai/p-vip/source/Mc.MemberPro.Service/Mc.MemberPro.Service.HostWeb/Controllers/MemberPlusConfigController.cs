using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Service.HostCore.Core;
using Mc.MemberPro.Service.Member;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.MemberPro.Service.HostCore.Controllers
{
    /// <summary>
    /// 付费会员相关配置 Controller
    /// </summary>
    [Route("MemberPlus/Config/v1")]
    public class MemberPlusConfigController : BaseApiController
    {
        private readonly MemberPlusConfigService memberPlusConfigService;

        public MemberPlusConfigController(MemberPlusConfigService memberPlusConfigService)
        {
            this.memberPlusConfigService = memberPlusConfigService;
        }

        #region 获取指定商场的付费会员相关配置信息
        /// <summary>
        /// 获取指定商场的付费会员相关配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetConfig/ByMallID")]
        public async Task<ResponseModel<GetConfigByMallIDModel>> GetConfigByMallID(GetConfigByMallIDRequest request)
        {
            return await memberPlusConfigService.GetConfigByMallID(request, WebConfig.PluginNo);
        }
        #endregion
    }
}