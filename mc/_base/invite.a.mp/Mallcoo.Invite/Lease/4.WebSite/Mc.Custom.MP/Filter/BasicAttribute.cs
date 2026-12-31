using Mc.Custom.MP.Util;
using Mc.Custom.MP.WebSite.Controllers;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Filters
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
            string area = "";
            if (filterContext.RouteData.Values["area"]!=null)
            {
                area = filterContext.RouteData.Values["area"].ToString() ?? "";
            }
            string its = control.its;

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
            ViewBag.theme = control.Identity.IsMallPlatform ? "default" : "dark";

            //获取商场ID
            ViewBag.mallID = control.Identity.MallID;
            //获取商家ID
            ViewBag.shopID = control.Identity.ShopID;

            if (control != null && area == "OAM")
            {
                var cmsUser = control.Identity.CMSUser;
                ViewBag.Platform = request.Query["_platform"];
                ViewBag.QueryType = request.Query["_type"];
                // 判断是否有权限
                if (cmsUser != null)
                {
                    //判断是否是商户、连锁商户、商场的用户 （暂时不支持 连锁商场）
                    if (cmsUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.MallUser || cmsUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || cmsUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.GroupShopUser)
                    {
                        var cmsUserType = cmsUser.IdentityType;
                        ViewBag.CmsUserType = (int)cmsUserType;
                        ViewBag.MallID = control.Identity.MallID > 0 ? control.Identity.MallID : control.Identity.CMSUser.MallIDList[0];
                        ViewBag.MallName = !string.IsNullOrWhiteSpace(control.Identity.MallName) ? control.Identity.MallName : control.Identity.CMSUser.MallName;
                        if (cmsUser.ShopIDList.Count > 0)
                        {
                            ViewBag.ShopIDList = cmsUser.ShopIDList;
                        }
                        ViewBag.ShopID = control.ShopID;
                        ViewBag.ShopName = cmsUser.ShopName;
                        ViewBag.UserID = control.Identity.CMSUser.ID;
                        ViewBag.UserName = control.Identity.CMSUser.Name;
                        ViewBag.Mobile = control.Identity.CMSUser.Mobile;
                    }
                    else
                    {
                        //权限提示页
                        filterContext.Result = new RedirectResult(WebConfig.SiteDomain_Current + string.Format("oam/Permission/NoPermission?type=2&msg={0}", HttpUtility.UrlEncode("你无权访问该页面！")));
                        return;
                    }
                }
                else
                {
                    //如果user为null，则跳转至登录页。
                    filterContext.Result = new RedirectResult(WebConfig.SiteDomain_MGJ + "Login?tp=2&callbackUrl=" + HttpUtility.UrlEncode(request.GetAbsoluteUri()));
                }
            }


            base.OnActionExecuting(filterContext);
        }
    }
}
