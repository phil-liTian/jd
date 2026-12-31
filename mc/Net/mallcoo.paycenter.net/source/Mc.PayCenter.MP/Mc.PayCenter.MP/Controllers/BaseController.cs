using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.PayCenter.Config;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Encodings.Web;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        /// <summary>
        ///
        /// </summary>
        public IdentityContext Identity { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public int its { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 异常页面
        /// </summary>
        /// <returns></returns>
        public ActionResult RedirectError()
        {
            return Redirect(string.Format("/Err/Error"));
        }

        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }

        protected async Task<Dictionary<long, string>> AccountTypeDic(int appid = 0)
        {
            var accountDic = new Dictionary<long, string>
            {
                //{-1, AccountType.Mallcoo.Description() },
                //{-2, AccountType.Project.Description() },
                {-3, AccountType.Mall.Description() },
                {-4, AccountType.MallApp.Description() }
            };
            var rules = await GlobalAppContext.ServiceProvider.GetRequiredService<RouteConfigService>().GetAll(appid);
            if (rules != null && rules.Count > 0)
            {
                accountDic.Add((int)AccountType.Customer, AccountType.Customer.Description());
            }
            //rules.ForEach(a => accountDic.Add(a.ID, a.RuleName));
            return accountDic;
        }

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

            MallID = request.TryGetValue("mallID") != null ? Convert.ToInt64(request.TryGetValue("mallID", "0").Trim()) : 0;
            ShopID = request.TryGetValue("shopID") != null ? Convert.ToInt64(request.TryGetValue("shopID", "0").Trim()) : 0;
            ViewBag.mallID = MallID;
            ViewBag.shopID = ShopID;
            ViewBag.its = its;
            ViewBag.groupID = request.TryGetValue("groupID") != null ? Convert.ToInt64(request.TryGetValue("groupID", "0").Trim()) : 0;
            //ViewBag.appID = Identity?.MallID > 0 ? 5 : 4;
            await base.OnActionExecutionAsync(filterContext, next);
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            if (ConfigContainer.Instance.Enviroment == "2")
            {
                if (filterContext != null && filterContext.Exception != null)
                {
                    if (filterContext.Exception is McPayMpException)
                    {
                        filterContext.Result = new RedirectResult("/Err/Error?msg=" + filterContext.Exception.Message);
                    }
                    else
                    {
                        filterContext.Result = new RedirectResult("/Err/Error?msg=系统错误，请稍后再试");
                    }
                    filterContext.ExceptionHandled = true;
                    filterContext.HttpContext.Response.Clear();
                    filterContext.HttpContext.Response.StatusCode = 500;
                }
            }
            base.OnActionExecuted(filterContext);
        }
    }
}