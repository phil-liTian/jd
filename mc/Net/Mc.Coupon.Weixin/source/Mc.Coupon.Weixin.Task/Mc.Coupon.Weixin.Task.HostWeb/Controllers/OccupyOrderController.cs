using Mc.Coupon.Weixin.Task.Service.OccupyOrderTask;
using Mc.HF.ContractModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.Task.HostWeb.Controllers
{
    /// <summary>
    /// 占用单
    /// </summary>
    [RoutePrefix("OccupyOrder")]
    public class OccupyOrderController : BaseApiController
    {
        private static OccupyOrderService occupyService => new OccupyOrderService();

        /// <summary>
        /// 处理占用单
        /// </summary>
        /// <returns></returns>
        [Route("ExcuteOccupy")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> ExcuteOccupy()
        {
            await occupyService.ExcuteJobLock();

            return JobResponse.Ok(null, "触发完成");
        }

        /// <summary>
        /// 处理失败的占用单
        /// </summary>
        /// <returns></returns>
        [Route("ExcuteFailOccupy")]
        [HttpPost]
        public async System.Threading.Tasks.Task<JobResponse<string>> ExcuteFailOccupy()
        {
            await occupyService.ExcuteFaildJobLock();

            return JobResponse.Ok(null, "触发完成");
        }
    }
}