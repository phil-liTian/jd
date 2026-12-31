using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.AppStore.ClientApp.WebSite.Controllers;

namespace Mc.AppStore.ClientApp.WebSite.Filters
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
            var ViewBag = filterContext.Controller.ViewBag;

            var control = filterContext.Controller as BaseController;


            string strArea = string.Empty;
            if (filterContext.RouteData.DataTokens.ContainsKey("area"))
            {
                foreach (var dict in filterContext.RouteData.DataTokens)
                {
                    if (dict.Key == "area")
                    {
                        strArea = dict.Value.ToString();//TODO 以后需要进行校验是否多层级area域的时候是否需要进行值累加，例如：MMall/MMall
                    }
                }
            }

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();
            string its = request.QueryString["__its"];

            if (string.IsNullOrEmpty(strArea))
            {
                ViewBag.url = string.Format("{0}/{1}", controller, action);
            }
            else
            {
                ViewBag.url = string.Format("{0}/{1}/{2}", strArea, controller, action);
            }

            //处理同一路由不同页面的问题
            if (its != null)
            {
                if (string.IsNullOrEmpty(strArea))
                {
                    ViewBag.url = string.Format("{0}/{1}?__its={2}", controller, action, Convert.ToInt32(its));
                }
                else
                {
                    ViewBag.url = string.Format("{0}/{1}/{2}?__its={3}", strArea, controller, action, Convert.ToInt32(its));
                }
            }
            var _groupID = request.QueryString["groupID"];
            ViewBag.groupID = _groupID;
            // 用户信息
            if (control.Identity != null && control.Identity.CMSUser != null)
            {
                ViewBag.User = control.Identity.CMSUser;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}