using System.Web;
using Mallcoo.AspNetCore.MP;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Filters;
using Mc.Mall.Entity;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    //[Raven.AspNet.MvcExtensions.Tracing.Tracing]
    //[Raven.AspNet.MvcExtensions.Tracing.NotToLog]
    // TODO: [AsyncTimeout(15000)]
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 集团ID（TODO：临时处理）
        /// </summary>
        public long MGroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 当前登录用户
        /// </summary>
        /// <returns></returns>
        public CMSUserSModel currentUser { get; set; }

        /// <summary>
        /// 卡券系统配置信息
        /// </summary>
        public CouponConfig couponConfig { get; set; }

        /// <summary>
        /// 商场配置信息
        /// </summary>
        public MallConfig mallConfig { get; set; }

        private static CouponConfigService ccService = new CouponConfigService();
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 类型
        /// </summary>
        public int its { get; set; }

        public IdentityContext Identity
        {
            get;
            set;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 集团层
            ViewBag.mgroupID = MGroupID = !string.IsNullOrWhiteSpace(request.TryGetValue("mgroupID")) ? Convert.ToInt64(request.TryGetValue("mgroupID").Trim()) : 0;
            if (MGroupID > 0)
            {
                ViewBag.IsGroup = 1;
            }
            #endregion

            #region 全局过滤AntiXss

            //判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            if (filterContext.HasMarkerAttribute<ValidateInputAttribute>())
            {
                Dictionary<string, string> paraDic = new Dictionary<string, string>();
                foreach (var item in filterContext.ActionArguments)
                {
                    if (item.Value is System.String)
                    {
                        paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(Microsoft.Security.Application.Sanitizer.GetSafeHtmlFragment(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(item.Value as string))))));
                    }
                }
                foreach (var item in paraDic)
                {
                    filterContext.ActionArguments.Remove(item.Key);
                    filterContext.ActionArguments.Add(item.Key, item.Value);
                }
            }

            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString().Trim();
            string action = filterContext.RouteData.Values["action"].ToString().Trim();
            string __its = request.Query["__its"];

            ViewBag.currentPagesUrl = string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (__its != null)
            {
                its = Convert.ToInt32(__its);
                ViewBag.currentPagesUrl = string.Format("{0}/{1}?__its={2}", controller, action, its);
            }
            else
            {
                __its = request.Query["lotteryType"];
                if (__its != null)
                {
                    its = Convert.ToInt32(__its);
                    ViewBag.currentPagesUrl = string.Format("{0}/{1}?lotteryType={2}", controller, action, its);
                }
            }

            #endregion

            MallID = !string.IsNullOrWhiteSpace(request.TryGetValue("mallID")) ? Convert.ToInt64(request.TryGetValue("mallID").Trim()) : 0;
            ShopID = !string.IsNullOrWhiteSpace(request.TryGetValue("shopID")) ? Convert.ToInt64(request.TryGetValue("shopID").Trim()) : 0;
            ViewBag.mallID = MallID;
            ViewBag.shopID = ShopID;
            ViewBag.its = its;
            ViewBag.groupID = !string.IsNullOrWhiteSpace(request.TryGetValue("groupID")) ? Convert.ToInt64(request.TryGetValue("groupID").Trim()) : 0;

            mallConfig = cmsService.GetMallConfig(MallID);
            if (mallConfig == null)
            {
                mallConfig = new MallConfig();
                mallConfig.HasPasswordForVerify = false;
            }

            ViewBag.IsPwdForVerify = mallConfig.HasPasswordForVerify;
            //ViewBag.IsWXCoupon = couponConfig.IsWXCoupon;
            ViewBag.IsWXCoupon = false;


            base.OnActionExecuting(filterContext);
        }
    }
}