using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分销相关
    /// </summary>
    [RoutePrefix("Distribution")]
    public class DistributionController : BaseController
    {
        /// <summary>
        /// 佣金调整任务，用于退款退佣金
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("DisAdjust")]
        [RedisLock(expireTime: 60)]
        public JobResponse DisAdjust() {
            DistributionService.GetInstance.DisAdjust();
            return new JobResponse();
        }

        /// <summary>
        /// 创建分销数据
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("DisCreate")]
        [RedisLock(expireTime: 60)]
        public JobResponse DisCreate() {
            System.Threading.Tasks.Task.Factory.StartNew(DistributionService.GetInstance.DisCreate);
            return new JobResponse();
        }

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("DisRelase")]
        [RedisLock(expireTime: 60)]
        public JobResponse DisRelase() {
            Loger.GetInstance.LogInfo($"DisRelase：进入中...{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}", Loger.GetInstance.GetTraceId());
            DistributionService.GetInstance.DisRelase();
            return new JobResponse();
        }

        /// <summary>
        /// 分销Relase数据补偿
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("DisMakeUp")]
        [RedisLock(expireTime: 60)]
        public JobResponse DisMakeUp() {
            DistributionService.GetInstance.DisMakeUp(5);
            return new JobResponse();
        }

        /// <summary>
        /// 分销客户用户信息补全
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("DisUserInfoMakeUp")]
        [RedisLock(expireTime: 60)]
        public JobResponse DisUserInfoMakeUp()
        {
            DistributionService.DisUserInfoMakeUp();
            return new JobResponse();
        }
    }
}
