using Mc.HF.ContractModels;
using Newtonsoft.Json;
using ShoppingMall.Task.OrderService;
using System;
using System.Net.Http;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ShoppingMall.Task.Service.HostWeb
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
        public RedisLockAttribute(int expireTime=20)
        {
            _expireTime = expireTime;
        }

        public override void OnActionExecuting(HttpActionContext filterContext)
        {
            string lockKey = filterContext.Request.RequestUri.AbsolutePath.ToLower();
           
            bool locked = RedisService.GetInstance.LockTake(lockKey, prefix, _expireTime);
            //没有获取到锁，直接返回结果
            string tradeId = Loger.GetInstance.TraceId();
            if (!locked)
            {
                Loger.GetInstance.LogInfo($"{filterContext.Request.RequestUri.AbsolutePath}：redis锁中...", tradeId);
                filterContext.Response = new System.Net.Http.HttpResponseMessage()
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = new StringContent(JsonConvert.SerializeObject(new JobResponse()), Encoding.GetEncoding("UTF-8"), "application/json"),
                };
            }
            else
            {
                Loger.GetInstance.LogInfo($"{filterContext.Request.RequestUri.AbsolutePath}——开始执行", tradeId);
            }
            base.OnActionExecuting(filterContext);
        }

        public override void OnActionExecuted(HttpActionExecutedContext filterContext)
        {
            string lockKey = filterContext.Request.RequestUri.AbsolutePath.ToLower();
            RedisService.GetInstance.LockRelease(lockKey, prefix);
            string tradeId = Loger.GetInstance.TraceId();
            Loger.GetInstance.LogInfo($"{filterContext.Request.RequestUri.AbsolutePath}——结束执行", tradeId);
            base.OnActionExecuted(filterContext);
        }


    }
}