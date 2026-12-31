using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 全局配置（为了微信网页支付，临时处理，到时候会删掉）
    /// </summary>
    public class GlobalConfig_ls_Attribute : ActionFilterAttribute
    {
        public GlobalConfig_ls_Attribute(int order = 1)
        {
            Order = order;
        }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var controller = filterContext.RouteData.Values["controller"];
            if (controller != null && controller.ToString().ToUpper() == "TEST") return;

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
                    midStr = request["_mid"] ?? request["mid"];
                    filterContext.RouteData.Values.Add("mid", midStr);
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}