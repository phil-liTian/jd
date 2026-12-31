using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using ShoppingMall.Task.OrderService;
using System.Text;

namespace ShoppingMall.Task.Service.HostWeb.Filter
{
    /// <summary>
    /// redis锁
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class RedisLockAttribute : ActionFilterAttribute
    {
        private int _expireTime { get; set; }

        private readonly string prefix = "shopping_def";

        public RedisLockAttribute()
        {

        }
        public RedisLockAttribute(int expireTime = 20)
        {
            _expireTime = expireTime;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //string lockKey = context.HttpContext.Request.Path.Value.ToLower();

            //bool locked = RedisService.GetInstance.LockTake(lockKey, prefix, _expireTime);
            ////没有获取到锁，直接返回结果
            //string tradeId = Loger.GetInstance.TraceId();
            //if (!locked)
            //{
            //    Loger.GetInstance.LogInfo($"{context.HttpContext.Request.Path}：redis锁中...", tradeId);
            //    context.Result = new JsonResult(new JobResponse());
            //}
            //else
            //{
            //    Loger.GetInstance.LogInfo($"{context.HttpContext.Request.Path}——开始执行", tradeId);
            //}
            base.OnActionExecuting(context);
        }


        public override void OnActionExecuted(ActionExecutedContext context)
        {
            //string lockKey = context.HttpContext.Request.Path.Value.ToLower();
            //RedisService.GetInstance.LockRelease(lockKey, prefix);
            //string tradeId = Loger.GetInstance.TraceId();
            //Loger.GetInstance.LogInfo($"{context.HttpContext.Request.Path}——结束执行", tradeId);
            base.OnActionExecuted(context);
        }


    }
}
