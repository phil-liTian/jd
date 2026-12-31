using Mallcoo.PMS.Client;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Controllers;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using System.Reflection;

namespace ShoppingMall.CMS.WebSite.Filters
{

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class CheckGroupAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controller = filterContext.Controller as BaseController;

            if (controller!.GroupID <= 0)
            {
                RedirecError(filterContext, controller);
                return;
            }
            var url = filterContext.HttpContext.Request?.Path.Value?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(url) && !url.Contains("/pcl/"))
            {
                RedirecError(filterContext, controller);
                return;
            }
            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// 跳转错误
        /// </summary>
        /// <param name="filterContext"></param>
        /// <param name="controller"></param>
        private void RedirecError(ActionExecutingContext filterContext, BaseController controller)
        {
            bool IsAjax = filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (!IsAjax)
            {
                filterContext.Result = controller.RedirectError();
                return;
            }
            var result = new Result();
            result.Code = CodeEnum.PermissionDenied;
            result.Message = "无操作权限";

            System.Web.HttpContext.Current.Response.ContentType = "application/json";
            System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(result));
            System.Web.HttpContext.Current.Response.End();
            filterContext.Result = new EmptyResult();
        }
    }
}
