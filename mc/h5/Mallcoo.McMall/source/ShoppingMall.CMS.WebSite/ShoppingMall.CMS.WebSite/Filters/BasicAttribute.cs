using Mc.MPUserIdentity.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Controllers;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Filters
{
    /// <summary>
    /// 基本过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
    public class BasicAttribute : ActionFilterAttribute
    {
        public BasicAttribute()
        {
            Order = 11;
        }

        /// <summary>
        /// ViewBag
        /// </summary>
        public dynamic ViewBag { get; set; }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            var ViewBag = filterContext.Controller.ViewBag;

            var controller = filterContext.Controller as BaseController;

            //获得当前URL的Controller和Action
            string controller1 = filterContext.RouteData.Values["controller"].ToString().ToLower();
            string action1 = filterContext.RouteData.Values["action"].ToString().ToLower();
            bool IsPCLLogin = false;

            if (action1 == "ticket" && controller1 == "weixin")
            {
                return;
            }
            //判断用户是否登录
            if (controller.CurrentCMSUser == null)
            {
                string rawUrl = request.RawUrl;
                var callbackUrl = WebConfig.LoginUrl + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + filterContext.HttpContext.Request.RawUrl.Substring(1));
                filterContext.Result = new RedirectResult(callbackUrl);
            }
            else
            {
                ViewBag.identityType = (int)controller.CurrentCMSUser.IdentityType;
                ViewBag.userID = controller.CurrentCMSUser.ID;
                ViewBag.userName = controller.CurrentCMSUser.NickName;

                var tok = System.Web.HttpContext.Current.User.Identity.Name;
                if (!string.IsNullOrEmpty(tok))
                {
                    WebSiteCommon.SetToken(tok);
                    WebSiteCommon.SetDefaultParams();
                }

                var isAjax = request.IsAjaxRequest();

                //判断是否为公共商品库登录
                IsPCLLogin = request.RawUrl.ToString().Split('/').ToArray().Contains("PCL", StringComparer.OrdinalIgnoreCase);

                long.TryParse(request["mallID"], out long mallID);
                long.TryParse(request["shopID"], out long shopID);
                //long mallID = Convert.ToInt64(request["mallID"]);
                //long shopID = Convert.ToInt64(request["shopID"]);
                ViewBag.mallID = mallID;
                ViewBag.shopID = shopID;

                ///商户或者商城登陆
                if ((mallID > 0 || shopID > 0) && shopID != WebConfig.VirtulShopID)
                {
                    ///商城登陆
                    if (mallID > 0)
                    {
                        controller.IsMallUser = true;
                        ViewBag.IsMallUser = true;
                        if (controller.CheckMallPermission(mallID))
                        {
                            var mallCompact = MallShopClient.GetMallCompact(mallID);
                            if (mallCompact != null)
                            {
                                ViewBag.mallName = controller.MallName = mallCompact.Name;
                            }
                        }
                        else
                        {
                            filterContext.Result = controller.RedirectError();
                            return;

                        }
                    }

                    ///商户登陆
                    if (shopID > 0)
                    {
                        controller.IsShopUser = true;
                        ViewBag.IsShopUser = true;
                        if (controller.CheckShopPermission(shopID))
                        {
                            var shopCompact = MallShopClient.GetShopCompact(shopID);
                            ViewBag.shopName = controller.ShopName = shopCompact.Name;
                            //获取mallID
                            mallID = shopCompact.MallID;
                            ViewBag.mallID = mallID;
                            ViewBag.ShopCode = shopCompact.ShopCode;

                            //商户协议配置
                            MallAgreementSetting(ViewBag, mallID, shopID);
                        }
                        else
                        {
                            filterContext.Result = controller.RedirectError();
                            return;
                        }
                    }
                }

                ///默认登陆
                else
                {
                    var currentUser = controller.CurrentCMSUser;
                    if (currentUser.IdentityType == CMSUserType.MallUser && currentUser.MallIDList.Count > 0)
                    {
                        ViewBag.mallID = mallID = currentUser.MallIDList[0];
                        var mallCompact = MallShopClient.GetMallCompact(mallID);
                        if (mallCompact != null)
                        {
                            ViewBag.mallName = controller.MallName = mallCompact.Name;
                        }
                        controller.IsMallUser = true;
                        ViewBag.IsMallUser = true;
                    }
                    else if (currentUser.IdentityType == CMSUserType.ShopUser && currentUser.ShopIDList.Count > 0)
                    {
                        ViewBag.shopID = shopID = currentUser.ShopIDList[0];
                        var shopCompact = MallShopClient.GetShopCompact(shopID);
                        if (shopCompact != null)
                        {
                            ViewBag.shopName = controller.ShopName = shopCompact.Name;
                            //获取mallID
                            mallID = shopCompact.MallID; ViewBag.mallID = mallID;
                        }
                        controller.IsShopUser = true;
                        ViewBag.IsShopUser = true;
                    }
                    else if (currentUser.IdentityType == CMSUserType.GroupMallUser && currentUser.MallIDList.Count > 0)
                    {

                    }
                    else if (currentUser.IdentityType == CMSUserType.GroupShopUser && currentUser.ShopIDList.Count > 0)
                    {

                    }
                    else
                    {
                        ViewBag.mallName = currentUser.NickName;
                    }
                }

                ///公共商品库登陆
                if (IsPCLLogin == true)
                {
                    controller.IsPCLUser = true;

                    ViewBag.mallName = "公共商品库";

                    ViewBag.shopID = shopID = WebConfig.VirtulShopID;
                    ViewBag.shopName = controller.ShopName = WebConfig.VirtulShopName;

                }

                controller.MallID = mallID;
                controller.ShopID = shopID;
            }


            #region （菜单选中)
            //获得当前URL的Controller和Action
            string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            string actionName = filterContext.ActionDescriptor.ActionName;

            ViewBag.url = string.Format("/{0}/{1}", controllerName, actionName);
            if (IsPCLLogin == true)
                ViewBag.url = string.Format("/{0}/{1}", "PCL/" + controllerName, actionName);

            ViewBag.theme = IsPCLLogin ? "pcl" : controller.IsMallUser ? "default" : "darkblue";

            ViewBag.IsPCL = IsPCLLogin ? 1 : 0;

            ViewBag.pclMiddleUrl = ViewBag.IsPCL != 1 ? string.Empty : "/PCL";
            #endregion

            //if (ViewBag.IsPCL != 1 && controller.MallID <= 0) { filterContext.Result = controller.RedirectError(); }

            base.OnActionExecuting(filterContext);
        }

        private void MallAgreementSetting(dynamic viewBag, long mallID, long shopID)
        {
            //TODO：MemoryCache在多台部署会有问题，之后优化成用redis存储

            //#region
            //var cacheKey = mallID + "_agreenment";
            //var cache = System.Runtime.Caching.MemoryCache.Default;
            //var cacheValue = cache.Get(cacheKey) as Entity.Agreement.MallAgreement;
            //if (cacheValue == null)
            //{
            //    var result = CMSAPIClient._client.Get<Result<Entity.Agreement.MallAgreement>>(CMSAPIUrlConfig.AmInfo_Get + "?mallId=" + mallID);
            //    cacheValue = result.Data;
            //    //注：null做缓存会报错
            //    if (cacheValue == null) { cacheValue = new Entity.Agreement.MallAgreement(); }
            //    cache.AddOrGetExisting(cacheKey, cacheValue, DateTime.UtcNow.AddHours(3));
            //}
            //#endregion

            var result = CMSAPIClient._client.Get<Result<Entity.Agreement.MallAgreement>>(CMSAPIUrlConfig.AmInfo_Get + "?mallId=" + mallID);
            Entity.Agreement.MallAgreement cacheValue = result.Data;
            if (cacheValue == null)
            {
                cacheValue = new Entity.Agreement.MallAgreement();
            }

            viewBag.MallAgreement = cacheValue;///商场协议
            viewBag.IsAgreed = cacheValue.ID > 0 ? 0 : 1;//是否已经同意（1：同意，0：不同意）（商场没配置过协议也属于同意）
            if (cacheValue != null && cacheValue.Records != null && cacheValue.Records.Count > 0)
            {
                var info = cacheValue.Records.FirstOrDefault(o => o.ShopId == shopID);
                viewBag.IsAgreed = info != null ? 1 : 0;
            }
        }
    }
}
