using System.Text.Encodings.Web;
using Mallcoo.AspNetCore.MP;
using Mc.Incentive.MP.WebSite.Filters;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.Incentive.MP.WebSite.Controllers
{
    //[AsyncTimeout(15000)]
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, IAuthorize
    {
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public IdentityContext Identity
        {
            get;
            set;
        }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long MGroupID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int its { get; set; }

        public override async Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss

            //判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            if (filterContext.HasMarkerAttribute<ValidateInputAttribute>())
            {
                var htmlEncoder = filterContext.HttpContext.RequestServices.GetService<HtmlEncoder>();
                Dictionary<string, string> paraDic = new Dictionary<string, string>();
                foreach (var item in filterContext.ActionArguments)
                {
                    if (item.Value is System.String)
                    {
                        paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : System.Web.HttpUtility.HtmlDecode(htmlEncoder.Encode(System.Web.HttpUtility.HtmlDecode(System.Web.HttpUtility.UrlDecode(item.Value as string))))));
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
            string area = filterContext.RouteData.Values["areas"]?.ToString().Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(area))
            {
                area += "/";
            }
            string controller = filterContext.RouteData.Values["controller"].ToString().Trim();
            string action = filterContext.RouteData.Values["action"].ToString().Trim();
            string __its = request.Query["__its"];

            ViewBag.currentPagesUrl = string.Format("{2}{0}/{1}", controller, action, area);
            //处理同一路由不同页面的问题
            if (__its != null)
            {
                its = Convert.ToInt32(__its);
                ViewBag.currentPagesUrl = string.Format("{3}{0}/{1}?__its={2}", controller, action, its, area);
            }
            else
            {
                __its = request.Query["lotteryType"];
                if (__its != null)
                {
                    its = Convert.ToInt32(__its);
                    ViewBag.currentPagesUrl = string.Format("{3}{0}/{1}?lotteryType={2}", controller, action, its, area);
                }
            }

            #endregion

            MallID = request.TryGetValue("mallID") != null ? Convert.ToInt64(request.TryGetValue("mallID", "0").Trim()) : 0;
            ShopID = request.TryGetValue("shopID") != null ? Convert.ToInt64(request.TryGetValue("shopID", "0").Trim()) : 0;
            long mgroupID = 0;
            MGroupID = request.TryGetValue("mgroupID") != null && long.TryParse(request.TryGetValue("mgroupID").Trim(), out mgroupID) ? mgroupID : 0;
            ViewBag.mallID = MallID;
            ViewBag.shopID = ShopID;
            ViewBag.mGroupID = MGroupID;
            ViewBag.its = its;
            ViewBag.groupID = request.TryGetValue("groupID") != null ? Convert.ToInt64(request.TryGetValue("groupID", "0").Trim()) : 0;

            await base.OnActionExecutionAsync(filterContext, next);
        }
    }
}