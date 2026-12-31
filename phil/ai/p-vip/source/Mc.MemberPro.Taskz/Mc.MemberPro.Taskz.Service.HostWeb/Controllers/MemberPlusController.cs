using Mc.HF.ContractModels;
using Mc.MemberPro.Taskz.Service.HostWeb.Core;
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
    /// 付费会员相关任务
    /// </summary>
    [ApiController]
    [Route("MemberPlus")]
    public class MemberPlusController : ControllerBase
    {
        private MemberPlusTaskService memberPlusTaskService;

        private MemberPlusDelayService memberPlusDelayService;

        public MemberPlusController(MemberPlusTaskService memberPlusTaskService, MemberPlusDelayService memberPlusDelayService)
        {
            this.memberPlusTaskService = memberPlusTaskService;
            this.memberPlusDelayService = memberPlusDelayService;
        }
        /// <summary>
        /// 付费会员过期前提醒任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("BeAboutToExpirePush")]
        public async Task<JobResponse> BeAboutToExpirePush()
        {
            var time = TimeSpan.FromSeconds(ConfigHelper.MemberPlus_BeAboutToExpire_Time);
            return await memberPlusTaskService.BeAboutToExpirePush(time.TotalSeconds);
        }

        /// <summary>
        /// 付费会员自动过期任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("MemberPlusExpire")]
        public async Task<JobResponse> MemberPlusExpire()
        {
            return await memberPlusTaskService.MemberPlusExpire();
        }


        /// <summary>
        /// 付费会员 状态变更通知任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("PushStatusChangeNotify")]
        public async Task<JobResponse> PushStatusChangeNotify()
        {
            return await memberPlusTaskService.PushStatusChangeNotify();
        }

        /// <summary>
        /// 付费会员生效任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("TakeEffect")]
        public async Task<JobResponse<string>> TakeEffect()
        {
            return await memberPlusDelayService.TakeEffect();
        }

        /// <summary>
        /// 付费会员 状态变更延迟通知任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("DelayPushStatusNotify")]
        public async Task<JobResponse<string>> DelayPushStatusNotify()
        {
            return await memberPlusTaskService.DelayPushStatusNotify();
        }
    }
}
