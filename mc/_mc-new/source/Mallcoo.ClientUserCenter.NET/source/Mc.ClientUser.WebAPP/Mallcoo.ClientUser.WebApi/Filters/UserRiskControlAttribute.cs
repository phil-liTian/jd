
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.Util;
using Mc.MessageCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using RabbitMQ.Client.Framing.Impl;
using System.Reflection;

namespace Mc.ClientUser.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class UserRiskControlAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 是否使用组件
        /// </summary>
        public bool UseComponent { get; set; }

        /// <summary>
        /// 拦截点  1 注册 2登录
        /// </summary>
        public int InterceptPoint { get; set; }

        public UserRiskControlAttribute(int InterceptPoint)
        {
            UseComponent = false;
            this.InterceptPoint = InterceptPoint;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var mallID = filterContext.HttpContext.Request.TryGetValue("mallid");
            var mobile = filterContext.HttpContext.Request.TryGetValue("mobile");
            var snstypeStr = filterContext.HttpContext.Request.TryGetValue("snstype");

            #region 尝试从body中获取参数

            try
            {
                var paramss = filterContext.ActionDescriptor.Parameters;
                if (paramss.Count > 0)
                {
                    object parameterInfo = filterContext.ActionArguments[paramss[0].Name];
                    var itemType = paramss[0].ParameterType;
                    PropertyInfo[] infos = itemType.GetProperties();
                    if (string.IsNullOrEmpty(mallID))
                    {
                        var info = infos.FirstOrDefault(x => x.Name.ToLower() == "mallid");
                        if (info != null)
                        {
                            mallID = parameterInfo.GetType().GetProperty(info.Name).GetValue(parameterInfo).ToString();
                        }
                    }
                    if (string.IsNullOrEmpty(mobile))
                    {
                        var info = infos.FirstOrDefault(x => x.Name.ToLower() == "mobile");
                        if (info != null)
                        {
                            mobile = parameterInfo.GetType().GetProperty(info.Name).GetValue(parameterInfo).ToString();
                        }
                    }
                    if (string.IsNullOrEmpty(snstypeStr))
                    {
                        var info = infos.FirstOrDefault(x => x.Name.ToLower() == "snstype");
                        if (info != null)
                        {
                            snstypeStr = parameterInfo.GetType().GetProperty(info.Name).GetValue(parameterInfo).ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("黑名单拦截失败,转换参数失败：" + ex);
                return;
            }
            #endregion

            long mid = 0;
            bool b = long.TryParse(mallID, out mid);
            if (string.IsNullOrEmpty(mallID) || mid == 0 || !b)
            {
                //mallid不存在，无法判断
                return;
            }
            if (string.IsNullOrEmpty(mobile))
            {
                //mobile不存在，无法判断
                return;
            }
            if(InterceptPoint!=1 && InterceptPoint != 2)
            {
                //必须指定InterceptPoint才能进行拦截，明确标记为注册拦截或者登录拦截
                return;
            }
           
            int snstype = 0;
            bool c = int.TryParse(snstypeStr, out snstype);

            if (InterceptPoint == 1)
            {
                UserRiskControlUtil.InterceptRegister(mid, mobile, snstype, UseComponent);
            }
            else if (InterceptPoint == 2)
            {

                UserRiskControlUtil.InterceptRegister(mid, mobile, snstype, UseComponent);
            }

            base.OnActionExecuting(filterContext);
        }
    }
}