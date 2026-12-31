using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.MemberPro.Taskz.Service.HostWeb.Controllers
{
    /// <summary>
    /// 兑换码相关
    /// </summary>
    [Route("RedeemCode")]
    [ApiController]
    public class RedeemCodeController : ControllerBase
    {
        private readonly RedeemCodeTaskService redeemCodeTaskService;
        public RedeemCodeController(RedeemCodeTaskService redeemCodeTaskService)
        {
            this.redeemCodeTaskService = redeemCodeTaskService;
        }
        /// <summary>
        /// 兑换码自动修复补全任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RedeemAutoFix")]
        public async Task<JobResponse> RedeemAutoFix()
        {
            return await redeemCodeTaskService.RedeemAutoFix();
        }

        /// <summary>
        /// 兑换码自动生成Task
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RedeemCodeGenerate")]
        public async Task<JobResponse> RedeemCodeGenerate()
        {
            return await redeemCodeTaskService.RedeemCodeGenerate();
        }

        /// <summary>
        /// 兑换码自动过期任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("RedeemCodeDetailExpire")]
        public async Task<JobResponse> RedeemCodeDetailExpire()
        {
            return await redeemCodeTaskService.RedeemCodeDetailExpire();
        }
    }
}
