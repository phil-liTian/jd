using Mc.CardVoucher.TS.Service;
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
    /// 券转赠Controller
    /// </summary>
    [Route("Donation/v1")]
    public class DonationController : BaseApiController
    {
        #region 领取转赠接口后续流程处理任务
        /// <summary>
        /// 领取转赠接口后续流程处理任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ReceiveDonation/FollowUp")]
        public async Task<JobResponse<string>> ReceiveDonationFollowUp(JobRequestString request)
        {
            return await DonationService.GetInstance.ReceiveDonationFollowUp(request);
        }
        #endregion
    }
}