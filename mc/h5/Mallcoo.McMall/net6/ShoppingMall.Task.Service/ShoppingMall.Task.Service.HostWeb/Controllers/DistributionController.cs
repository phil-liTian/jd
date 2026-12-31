using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.Service.HostWeb.Filter;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分销相关
    /// </summary>
    [Route("Distribution")]
    public class DistributionController : BaseController
    {
        /// <summary>
        /// 佣金调整任务，用于退款退佣金
        /// </summary>
        /// <returns></returns>
        [HttpPost("DisAdjust")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> DisAdjust()
        {
            try
            {
                DistributionService.GetInstance.DisAdjust();
            }
            catch (Exception ex)
            {
                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 创建分销数据
        /// </summary>
        /// <returns></returns>
        [HttpPost("DisCreate")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> DisCreate()
        {
            try
            {
                DistributionService.GetInstance.DisCreate();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 分销佣金解冻
        /// </summary>
        /// <returns></returns>
        [HttpPost("DisRelase")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> DisRelase()
        {
            Loger.GetInstance.LogInfo($"DisRelase：进入中...{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}", Loger.GetInstance.GetTraceId());
            try
            {
                DistributionService.GetInstance.DisRelase();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 分销Relase数据补偿
        /// </summary>
        /// <returns></returns>
        [HttpPost("DisMakeUp")]
        [RedisLock(expireTime: 60)]
        public JobResponse<string> DisMakeUp()
        {
            try
            {
                DistributionService.GetInstance.DisMakeUp(5);
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        /// <summary>
        /// 分销客户用户信息补全
        /// </summary>
        /// <returns></returns>
        [HttpPost("DisUserInfoMakeUp")]
        [RedisLock(expireTime: 60)]
        public JobResponse DisUserInfoMakeUp()
        {
            DistributionService.DisUserInfoMakeUp();
            return new JobResponse();
        }
    }
}
