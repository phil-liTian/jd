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
using WuYue.WeChat.API.Controllers;

namespace WuYue.WeChat.API.Filter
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

            //验证用户登录状态
            bool isLogin = WebSiteAuthByHeader.IsLogin();
            if (!isLogin)
            {
                actionContext.Response = actionContext.Request.CreateResponse(new WuYue.WeChat.ContractModel.ResponseModel
                {
                    Code = -101,
                    Message = "登陆失效"
                });
            }
            if (actionContext.ControllerContext.Controller is BaseAPIController)
            {
                var controller = actionContext.ControllerContext.Controller as BaseAPIController;
                controller.Token = HttpContextData.Token;
                controller.CMSUser = WebSiteAuth.GetLoginUser();
                if (controller.CMSUser == null)
                {
                    actionContext.Response = actionContext.Request.CreateResponse(new WuYue.WeChat.ContractModel.ResponseModel
                    {
                        Code = -101,
                        Message = "登陆失效"
                    });
                }
            }
            base.OnActionExecuting(actionContext);
        }
    }
}