
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Controllers;
using Mc.Mall.MP.WebSite.Util;
using Mc.MPUserIdentity.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class BasicAttribute : ActionFilterAttribute
    {

        private MallRepo mallrepo = RepositoryContainer.Resolve<MallRepo>();
        private ShopRepo shopRepo = RepositoryContainer.Resolve<ShopRepo>();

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

            ViewBag.shopID = control.Identity.ShopID;
            ViewBag.mallID = control.Identity.MallID;
            ViewBag.mgroupID = control.Identity.GroupID;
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
                ViewBag.url = string.Format("/{0}/{1}", controller, action);
            }
            else
            {
                ViewBag.url = string.Format("/{0}/{1}/{2}", strArea, controller, action);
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

            var _groupID = request.QueryString["groupID"];
            ViewBag.groupID = _groupID;


            base.OnActionExecuting(filterContext);
        }

    }
}
