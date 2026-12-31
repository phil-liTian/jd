using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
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
    /// <summary>
    /// 付费会员信息 controller
    /// </summary>
    [Route("MemberPlus/info/v1")]
    public class MemberPlusInfoController : BaseApiController
    {
        private MemberPlusInfoService memberPlusInfoService;
        public MemberPlusInfoController(MemberPlusInfoService memberPlusInfoService)
        {
            this.memberPlusInfoService = memberPlusInfoService;
        }

        #region 获取某个用户的付费会员信息/获取指定用户是否为付费会员
        /// <summary>
        /// 获取某个用户的付费会员信息/获取指定用户是否为付费会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("GetInfo/ByUID")]
        [HttpPost]
        public async Task<ResponseModel<GetInfoByUIDModel>> GetInfoByUID(GetInfoByUIDRequest request)
        {
            return await memberPlusInfoService.GetInfoByUID(request);
        }
        #endregion
    }
}
