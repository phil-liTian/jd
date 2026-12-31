using Mc.Coupon.Weixin.Task.Service.DownloadTask;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.Task.HostWeb.Controllers
{
    /// <summary>
    /// 下载
    /// </summary>
    [RoutePrefix("Download")]
    public class DownloadController : BaseApiController
    {
        private static DownloadTaskService downloadService => new DownloadTaskService();

        /// <summary>
        /// 下载券使用明细任务
        /// </summary>
        /// <returns></returns>
        [Route("CouponUseDetail")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> CouponUseDetail()
        {
            //异步处理
            System.Threading.Tasks.Task.Run(async () =>
            {
                await downloadService.ExcuteDownloadLock();
            });

            return JobResponse.Ok(null, "触发完成");
        }
    }
}