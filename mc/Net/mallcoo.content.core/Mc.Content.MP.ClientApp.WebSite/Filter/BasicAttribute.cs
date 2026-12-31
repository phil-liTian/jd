using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Util;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Mc.Mall.SharedRepository;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Content.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BasicAttribute : ActionFilterAttribute
    {


        public BasicAttribute()
        {
            Order = 11;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            var control = filterContext.Controller as BaseController;
            var ViewBag = control.ViewBag;



            string strArea = string.Empty;
            /* if (filterContext.RouteData.DataTokens.ContainsKey("area"))
             {
                 foreach (var dict in filterContext.RouteData.DataTokens)
                 {
                     if (dict.Key == "area")
                     {
                         strArea = dict.Value.ToString();//TODO 以后需要进行校验是否多层级area域的时候是否需要进行值累加，例如：MMall/MMall
                     }
                 }
             }*/
            if(filterContext.RouteData.Values["area"] != null)
            {
                strArea = filterContext.RouteData.Values["area"].ToString();
            }

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();
            string its = request.Query["__its"];

            if (string.IsNullOrEmpty(strArea))
            {
                ViewBag.url = string.Format("/{0}/{1}", controller, action);
                CommonBLL.CurrentSiteID = 12;
            }
            else
            {
                ViewBag.url = string.Format("/{0}/{1}/{2}", strArea, controller, action);

                CommonBLL.CurrentSiteID = strArea.ToLower().Equals("sales") ? 21 : 12;//判断SiteID
            }

            //处理同一路由不同页面的问题
            if (its != null)
            {
                if (string.IsNullOrEmpty(strArea))
                {
                    ViewBag.url = string.Format("/{0}/{1}?__its={2}", controller, action, Convert.ToInt32(its));
                }
                else
                {
                    ViewBag.url = string.Format("/{0}/{1}/{2}?__its={3}", strArea, controller, action, Convert.ToInt32(its));
                }
            }
            ViewBag.theme = control.Identity.IsMallPlatform ? "default" : "dark";

            var _groupID = request.Query["groupID"];
            ViewBag.groupID = _groupID;

            //获取商场ID
            ViewBag.mallID = control.Identity.MallID;
            //获取商家ID
            ViewBag.shopID = control.Identity.ShopID;

            base.OnActionExecuting(filterContext);
        }
    }
}
