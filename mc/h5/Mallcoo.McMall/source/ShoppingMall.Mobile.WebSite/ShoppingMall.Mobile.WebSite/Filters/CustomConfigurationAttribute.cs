using ShoppingMall.Mobile.WebSite.Controllers;
using ShoppingMall.Mobile.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class CustomConfigurationAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var baseController = (filterContext.Controller as BaseController);
            string midStr = !string.IsNullOrWhiteSpace(filterContext.RouteData.Values[WebSiteCommon.mid_name].ToString()) ? filterContext.RouteData.Values[WebSiteCommon.mid_name].ToString() : baseController.Request[WebSiteCommon.mid_name].ToString();
            long mid = 0;
            if (!string.IsNullOrWhiteSpace(midStr))
            {
                if (long.TryParse(midStr, out mid))
                {
                    HttpContextData.MallID = mid;
                }
                else
                {
                    filterContext.Result = baseController.RedirectError();
                    return;
                }
            }

            Mallcoo.Lib.Enum.DataSource dataSource = Mallcoo.Lib.Enum.DataSource.Web;
            if (!HttpContextData.DataSource.HasValue)
            {
                var _type = baseController.Request.QueryString[WebSiteCommon.type_name];

                if (!string.IsNullOrEmpty(_type) && System.Enum.TryParse<Mallcoo.Lib.Enum.DataSource>(_type, true, out dataSource))
                {
                }
                else
                {
                    dataSource = baseController.Request.IsFromMp() ? Mallcoo.Lib.Enum.DataSource.Weixin : Mallcoo.Lib.Enum.DataSource.Web;
                }

                HttpContextData.DataSource = dataSource;
            }

            WebSiteCommon.SetDefaultParams();

            base.OnActionExecuting(filterContext);
        }
    }
}
