
using Mc.Content.MG.ClientApp.WebSite.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mallcoo.AspNetCore.MP;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Content.MG.ClientApp.WebSite.Filters
{ 

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BasicAttribute : CheckLoginBaseAttribute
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
            if (filterContext.RouteData.Values["area"] != null)
            {
                strArea = filterContext.RouteData.Values["area"].ToString();
            }

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();
            string its = request.Query["__its"];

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
          


            base.OnActionExecuting(filterContext);
        }
    }
}
