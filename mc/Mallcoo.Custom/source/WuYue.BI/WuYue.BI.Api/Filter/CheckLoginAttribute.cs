using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using WuYue.BI.Api.Controllers;

namespace WuYue.BI.Api.Filter
{
    /// <summary>
    /// 用户登陆权限验证
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckLoginAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckLoginAttribute()
            : base()
        {

        }

        /// <summary>
        /// 权限验证
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            //if (!actionContext.Request.Headers.Contains("mp-session"))
            //{
            //    var cookies = actionContext.Request.Headers.GetCookies();
            //    if (cookies != null && cookies.Count > 0)
            //    {
            //        var sessionCookie = cookies[0].Cookies.FirstOrDefault(o => o.Name == "mp_session");
            //        if (sessionCookie != null)
            //        {
            //            actionContext.Request.Headers.Add("mp-session", sessionCookie.Value);
            //        }
            //    }
            //}
            //验证用户登录状态
            bool isLogin = WebSiteAuthByHeader.IsLogin();
            if (!isLogin)
            {
                ////内网免登录接口
                //var lanNoAuthActionFilter = actionContext.ActionDescriptor.GetCustomAttributes<LanNoAuthAttribute>(false);
                //if (lanNoAuthActionFilter.Count == 1)
                //{
                //    base.OnActionExecuting(actionContext);
                //}
                //else
                //{
                actionContext.Response = actionContext.Request.CreateResponse(new WuYue.BI.ContractModel.ResponseModel
                {
                    Code = -101,
                    Message = "登陆失效"
                });
                //}
            }
            if (actionContext.ControllerContext.Controller is BaseApiController)
            {
                var controller = actionContext.ControllerContext.Controller as BaseApiController;
                controller.Token = HttpContextData.Token;
                controller.CMSUser = WebSiteAuth.GetLoginUser();
                if (controller.CMSUser == null)
                {
                    ////内网免登录接口
                    //var lanNoAuthActionFilter = actionContext.ActionDescriptor.GetCustomAttributes<LanNoAuthAttribute>(false);
                    //if (lanNoAuthActionFilter.Count == 1)
                    //{
                    //    base.OnActionExecuting(actionContext);
                    //}
                    //else
                    //{

                    actionContext.Response = actionContext.Request.CreateResponse(new WuYue.BI.ContractModel.ResponseModel
                    {
                        Code = -101,
                        Message = "登陆失效"
                    });
                    //}
                }
#if DEBUG
                //controller.CMSUser.IdentityType = Mc.MPUserIdentity.Enum.CMSUserType.GroupMallUser;
                //controller.CMSUser.MallIDList = new List<long>() { 10653, 10654 };
#endif
            }
            base.OnActionExecuting(actionContext);
        }
    }
}