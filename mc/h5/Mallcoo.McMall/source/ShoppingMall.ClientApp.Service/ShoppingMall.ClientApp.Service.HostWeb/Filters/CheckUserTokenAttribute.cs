using ShoppingMall.ClientApp.Service.HostWeb.Controllers;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CheckUserTokenAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckUserTokenAttribute()
           :base()
        {
            IsThrowException = true;
        }
        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="actionContext"></param>
        //public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext actionContext)
        //{
        //    if (actionContext.ControllerContext.Controller is BaseApiController)
        //    {
        //        var controller = actionContext.ControllerContext.Controller as BaseApiController;
        //        controller.GetUID();

        //        //actionContext.ActionArguments.Add("", "");
        //    }
        //    base.OnActionExecuting(actionContext);
        //}
        public bool IsThrowException { get; set; }
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            if (actionContext.ControllerContext.Controller is Controllers.BaseApiController)
            {
                var controller = actionContext.ControllerContext.Controller as Controllers.BaseApiController;
                var res = Mc.ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByToken(controller.Token, controller.ProjectType);

                if (res.Data > 0)
                {
                    HttpContentData.SetUID(actionContext.Request, res.Data);
                }
                else if (IsThrowException)
                {
                    throw new MustLoginException();
                }
                else if (!IsThrowException) {
                    HttpContentData.SetUID(actionContext.Request,0);
                }
            }
            base.OnActionExecuting(actionContext);
        }
    }
}
