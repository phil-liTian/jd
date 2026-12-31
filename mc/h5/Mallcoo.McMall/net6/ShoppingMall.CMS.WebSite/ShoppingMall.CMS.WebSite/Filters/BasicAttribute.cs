using Mc.MPUserIdentity.Enum;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Web;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.BusinessModel;
using NPOI.SS.Formula.Functions;
using ShoppingMall.CMS.WebSite.Controllers;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;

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
        public override async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            var _controller = filterContext.Controller as Controller;
            var ViewBag = _controller?.ViewBag;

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
                string rawUrl = request.Path + request.QueryString;
                var callbackUrl = WebConfig.LoginUrl + "?callbackUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain + rawUrl.Substring(1));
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

                var isAjax = request.Headers["X-Requested-With"] == "XMLHttpRequest";
                //string rawUrl = request.Path + request.QueryString;
                long.TryParse(request.Query["mallID"], out long mallID);
                long.TryParse(request.Query["mgroupID"], out long groupID);
                long.TryParse(request.Query["shopID"], out long shopID);
                // 读取表单参数
                var formParams = filterContext.HttpContext.Request.HasFormContentType ? await filterContext.HttpContext.Request.ReadFormAsync() : null;
                if (formParams != null && mallID == 0 && shopID == 0 && groupID==0)
                {
                    formParams.TryGetValue("mallID", out var _mallID);
                    formParams.TryGetValue("shopID", out var _shopID);
                    formParams.TryGetValue("groupID", out var _groupID);
                    long.TryParse(_mallID.ToString(), out mallID);
                    long.TryParse(_shopID.ToString(), out shopID);
                    long.TryParse(_groupID.ToString(), out groupID);
                }
                //判断是否为公共商品库登录
                IsPCLLogin = request.Path.Value.Split('/').Contains("PCL", StringComparer.OrdinalIgnoreCase);

                ViewBag.mallID = mallID;
                ViewBag.groupID = groupID;
                ViewBag.shopID = shopID;

                //集团登录
                if (groupID > 0)
                {
                    controller.IsGroupUser = true;
                    ViewBag.IsGroupUser = true;
                    if (controller.CheckGroupPermission(groupID))
                    {
                        var groupConfig = MallShopClient.GetGroupName(groupID);
                        ViewBag.groupName = controller.GroupName = groupConfig.GroupName;
                        shopID=ViewBag.shopID = groupConfig.GroupShopID;
                        ViewBag.shopName = groupConfig.GroupShopName;
                    }
                    else
                    {
                        filterContext.Result = controller.RedirectError();
                        return;

                    }
                }
                ///商户或者商城登陆
                else if ((mallID > 0 || shopID > 0) && shopID != WebConfig.VirtulShopID)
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
                            //ViewBag.MallAgreement = "";
                            //ViewBag.IsAgreed = 0;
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
                    else if (currentUser.IdentityType == CMSUserType.GroupMallUser && currentUser.GroupIDList.Count > 0)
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
                if (IsPCLLogin == true &&groupID==0)
                {
                    controller.IsPCLUser = true;

                    ViewBag.mallName = "公共商品库";

                    ViewBag.shopID = shopID = WebConfig.VirtulShopID;
                    ViewBag.shopName = controller.ShopName = WebConfig.VirtulShopName;

                }
                if (groupID > 0)
                {
                    ViewBag.mallName = ViewBag.groupName + "公共商品库";

                    //ViewBag.shopID = shopID = WebConfig.VirtulShopID;
                    //ViewBag.shopName = controller.ShopName = WebConfig.VirtulShopName;
                }

                controller.MallID = mallID;
                controller.ShopID = shopID;
                controller.GroupID = groupID;
            }


            #region （菜单选中)
            //获得当前URL的Controller和Action
            //string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            //string actionName = filterContext.ActionDescriptor.ActionName;

            // 获取控制器名称
            var controllerName = filterContext.ActionDescriptor.RouteValues["controller"];

            // 获取操作名称
            var actionName = filterContext.ActionDescriptor.RouteValues["action"];

            ViewBag.url = string.Format("/{0}/{1}", controllerName, actionName);
            if (IsPCLLogin == true)
                ViewBag.url = string.Format("/{0}/{1}", "PCL/" + controllerName, actionName);

            ViewBag.theme = IsPCLLogin ? "pcl" : controller.IsMallUser ? "default" : "darkblue";

            ViewBag.IsPCL = IsPCLLogin ? 1 : 0;

            ViewBag.pclMiddleUrl = ViewBag.IsPCL != 1 ? string.Empty : "/PCL";
            #endregion

            //if (ViewBag.IsPCL != 1 && controller.MallID <= 0) { filterContext.Result = controller.RedirectError(); }

            //base.OnActionExecuting(filterContext);
            await next(); // 调用下一个中间件或操作
        }

        private async Task<string> ReadRequestBodyAsync(Microsoft.AspNetCore.Http.HttpRequest request)
        {
            request.Body.Position = 0; // 重置请求体流的位置，以便后续中间件可以读取
            using (var reader = new StreamReader(request.Body, leaveOpen: true))
            {
                var body = await reader.ReadToEndAsync();
                request.Body.Position = 0; // 再次重置请求体流的位置
                return body;
            }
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
    public class RequestData
    {
        public long MallID { get; set; }
        public long ShopID { get; set; }
    }
}
