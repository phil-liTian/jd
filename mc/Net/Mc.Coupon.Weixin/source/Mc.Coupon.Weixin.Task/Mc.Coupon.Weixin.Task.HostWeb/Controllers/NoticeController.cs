using Mc.Coupon.Weixin.Task.Service.UseNotice;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.Task.HostWeb.Controllers
{
    /// <summary>
    /// 通知
    /// </summary>
    [RoutePrefix("Notice")]
    public class NoticeController : BaseApiController
    {
        /// <summary>
        /// 核销原始数据通知第三方任务
        /// </summary>
        /// <returns></returns>
        [Route("UseNoticeThrid")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> UseNoticeThrid()
        {
            await UseNoticeTaskService.GetInstance.StartLock();

            return JobResponse.Ok(null, "触发完成");
        }
    }
}