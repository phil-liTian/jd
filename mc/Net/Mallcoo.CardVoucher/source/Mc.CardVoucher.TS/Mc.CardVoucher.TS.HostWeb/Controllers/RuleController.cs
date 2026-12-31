using Mc.CardVoucher.TS.Service.TaskR;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.CardVoucher.TS.HostWeb.Controllers
{
    /// <summary>
    /// 券模板Controller
    /// </summary>
    [Route("Rule/v1")]
    public class RuleController : BaseApiController
    {
        /// <summary>
        /// 券模板变更适用商场任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCoupon/FollowUp")]
        public async Task<JobResponse<string>> RuleEditJoinPart()
        {
            return await RuleEditJoinPartService.GetInstance.Start();
        }
    }
}