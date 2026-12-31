using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酒鬼酒定制相关
    /// </summary>
    [RoutePrefix("Custom")]
    public class CustomController : BaseController
    {

        /// <summary>
        /// 定制活动数据统计任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Activity/Statistics")]
        [RedisLock(expireTime: 60)]
        public JobResponse ActivityStatistics()
        {
            var result = new JobResponse();
            try
            {
                CustomStatisticsTaskService.GetInstance.StatisticsJob();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }
            return result;
        }

        /// <summary>
        /// 续费单超时未支付取消任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ReorderOrder/UnPayTask")]
        [RedisLock(expireTime: 60)]
        public JobResponse ReorderOrderUnPayTask()
        {
            var result = new JobResponse();
            try
            {
                RenewOrderUnPayTaskService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }
            return result;

        }

        /// <summary>
        /// 网格占用与解除任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Grid/Task")]
        [RedisLock(expireTime: 60)]
        public async Task<JobResponse> GridTask()
        {
            var result = new JobResponse();
            try
            {
                await GridTaskService.GetInstance.Job();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }
            return result;

        }

        /// <summary>
        /// 移库单状态变更任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("TransferStatus/ChangeTask")]
        [RedisLock(expireTime: 60)]
        public JobResponse TransferStatusJob()
        {
            return TransferStatusTaskService.GetInstance.TransferStatusJob();
        }

        /// <summary>
        /// 主题模板统计任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("CustomTitle/UsedStats")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> TitleStatsTask()
        {
            return CustomTitleUsedStatsService.GetInstance.Job();
        }

        /// <summary>
        /// 储存到期提醒
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Cellar/Expire/Notify")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> CellarExpire()
        {
            return WineCellarNotifyTaskService.GetInstance.Job();
        }


        /// <summary>
        /// 拉新活动任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Staff/LaXin/Task")]
        [RedisLock(expireTime: 60)]
        public async Task<JobResponse<string>> StaffLaXinTask()
        {
            return await LaXinTaskService.GetInstance.Job();
        }

        /// <summary>
        /// 拉新活动分享奖励任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Staff/LaXin/PushAward")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> StaffLaXinPushAwardJob()
        {
            return LaXinTaskService.GetInstance.PushAwardJob();
        }

        /// <summary>
        /// 获取定制单来源
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/OrderSource/Get")]
        public JobResponse<string> GetCustomOrderSource() {
            return CustomUserSourceService.GetInstance.Job();
        }

        /// <summary>
        /// 获取定制单占用经销商库存
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Order/AgentStock/Get")]
        public JobResponse<string> GetAgentStock() {
            return CustomUserSourceService.GetInstance.GetAgentStock();
        }
    }
}
