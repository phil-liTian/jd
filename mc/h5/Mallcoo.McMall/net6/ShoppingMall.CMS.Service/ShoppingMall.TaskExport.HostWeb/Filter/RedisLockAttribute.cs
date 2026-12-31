using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShoppingMall.CMS.Business.Core;

namespace ShoppingMall.TaskExport.HostWeb.Filter
{
    /// <summary>
    /// redis锁
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class RedisLockAttribute : ActionFilterAttribute
    {
        private int _expireTime { get; set; }

        private readonly string prefix = "export";

        public RedisLockAttribute()
        {

        }
        public RedisLockAttribute(int expireTime = 20)
        {
            _expireTime = expireTime;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string lockKey = context.HttpContext.Request.Path.Value.ToLower();

            bool locked = RedisService.GetInstance.LockTake(lockKey, prefix, _expireTime);
            //没有获取到锁，直接返回结果
            string tradeId = LogUtil.GetInstance.GetTraceId();
            if (!locked)
            {
                LogUtil.GetInstance.LogInfo($"{context.HttpContext.Request.Path}：redis锁中...", tradeId);
                context.Result = new JsonResult(JobResponse.Ok(null, "redis锁中"));
            }
            else
            {
                LogUtil.GetInstance.LogInfo($"{context.HttpContext.Request.Path}——开始执行", tradeId);
            }
            base.OnActionExecuting(context);
        }


        public override void OnActionExecuted(ActionExecutedContext context)
        {
            string lockKey = context.HttpContext.Request.Path.Value.ToLower();
            RedisService.GetInstance.LockRelease(lockKey, prefix);
            string tradeId = LogUtil.GetInstance.GetTraceId();
            LogUtil.GetInstance.LogInfo($"{context.HttpContext.Request.Path}——结束执行", tradeId);
            base.OnActionExecuted(context);
        }


    }
}
