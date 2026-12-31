using Mc.MemberPro.ContractModel.ClientApp.General;
using Mc.MemberPro.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.MemberPro.ClientApp.Service.General;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 验证码 
    /// </summary>
    public class VCodeController : BaseApiController
    {
        private readonly VCodeService vCodeService;
        public VCodeController(VCodeService vCodeService)
        {
            this.vCodeService = vCodeService;
        }
        #region 获取一个验证码
        /// <summary>
        /// 获取一个图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<GetVCodeModel>> GetVCode(GetVCodeRequest request)
        {
            return await vCodeService.GetVCode(request);
        }
        #endregion

        #region 验证验证码
        /// <summary>
        /// 验证验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CheckVCode(CheckVCodeRequest request)
        {
            return await vCodeService.CheckVCode(request);
        }
        #endregion
    }
}