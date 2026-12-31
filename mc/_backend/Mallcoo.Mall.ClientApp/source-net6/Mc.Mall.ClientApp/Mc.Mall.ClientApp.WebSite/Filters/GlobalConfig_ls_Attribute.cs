using Mallcoo.Extensions;
using Mc.Mall.ClientApp.WebSite.Util;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;

namespace Mc.Mall.ClientApp.WebSite.Filters
{
     /// <summary>
    /// 全局配置（为了微信网页支付，临时处理，到时候会删掉）
    /// </summary>
    public class GlobalConfig_ls_Attribute: ActionFilterAttribute
    {
        public GlobalConfig_ls_Attribute(int order = 1)
        {
            Order = order;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.Controller is Mobile.WebSite.Util.Controllers.BasicController)
            {
                var request = filterContext.HttpContext.Request;

                string midStr = null;
                if (filterContext.RouteData.Values.ContainsKey("mid"))
                {
                    midStr = filterContext.RouteData.Values["mid"].ToString();
                }
                if (string.IsNullOrWhiteSpace(midStr))
                {
                    //midStr = request["_mid"] ?? request["mid"];
                    midStr = request.Get("_mid").IsTruthy() ? request.Get("_mid") : request.Get("mid");
                    filterContext.RouteData.Values.Add("mid", midStr);
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
