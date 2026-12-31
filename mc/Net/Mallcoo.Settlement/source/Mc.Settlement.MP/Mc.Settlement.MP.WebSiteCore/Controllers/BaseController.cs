using System.Text.Encodings.Web;
using System.Web;
using Ganss.XSS;
using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.Settlement.MP.WebSite.Filter;
using Mc.Settlement.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;

namespace Mc.Settlement.MP.WebSite.Controllers
{
    [CheckLogin]
    [Basic]
    //[TracingLog]
    public class BaseController : Controller, IAuthorize
    {
        public virtual JsonResult JsonSuccess(string msg = "操作成功", object obj = null)
        {
            return Json(new { Code = 200, data = obj, msg = msg });
        }

        public virtual JsonResult JsonError(string msg = "操作失败", int code = 400, object obj = null)
        {
            return Json(new { Code = code, data = obj, msg = msg });
        }
        public IdentityContext Identity { get; set; }
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public override Task OnActionExecutionAsync(ActionExecutingContext filterContext, ActionExecutionDelegate next)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss
            var sanitizer = new HtmlSanitizer();
            var pageIgnoreKeys = new string[] { "strPageItemList", "resListData", "rowResListData", "bottomResListData", "htmlListData", "remark" };

            //判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            //if (filterContext.ActionDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any() || filterContext.ActionDescriptor.ControllerDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any())
            //{
            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            var ctrlName = "";
            var actionName = "";
            ctrlName = filterContext.RouteData?.Values?["controller"]?.ToString() ?? string.Empty;
            actionName = filterContext.RouteData?.Values?["action"]?.ToString() ?? string.Empty;

            var htmlEncoder = filterContext.HttpContext.RequestServices.GetService<HtmlEncoder>();
            foreach (var item in filterContext.ActionArguments)
            {
                //TODO：这里为屈博支付宝配置页面有两项配置不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "PayConfig" && actionName == "SaveAlipayConfig" && (item.Key == "privatekeywap" || item.Key == "publickeywap"))
                {
                    continue;
                }

                //TODO：优惠活动详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Promotion" && actionName == "DoMallPromEdit" && (item.Key == "strArticle" || item.Key == "pact" || item.Key == "wxContent"))
                {
                    continue;
                }

                //TODO：优惠活动详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Activity" && actionName == "DoActivityEdit" && (item.Key == "strArticle" || item.Key == "pact" || item.Key == "wxContent"))
                {
                    continue;
                }

                //TODO：商场编辑商场详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Mall" && actionName == "BasicSettingEdit" && item.Key == "Desc")
                {
                    continue;
                }

                //TODO：商家编辑商家详情富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Shop" && actionName == "DoEdit" && item.Key == "Desc")
                {
                    continue;
                }
                //商家编辑商家详情名称和别名不能使用XSS过滤，有+号的场景
                if (ctrlName == "Shop" && actionName == "DoEdit" && item.Key == "formInfo")
                {
                    continue;
                }
                //商户列表的查询关键字存在加号的情况
                if (ctrlName == "Shop" && actionName == "ListView" && item.Key == "keyword")
                {
                    continue;
                }

                //TODO：公告新闻富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "News" && actionName == "PostNews" && item.Key == "pContent")
                {
                    continue;
                }

                //TODO：商场高级配置用户协议富文本框不能使用XSS过滤，所以有啦以下代码
                if (ctrlName == "Mall" && actionName == "PostMallConfig" && item.Key == "useragreementcontent")
                {
                    continue;
                }

                //选择商户详情的查询关键字存在加号的情况
                if (ctrlName == "Picks" && actionName == "ActivityListView" && item.Key == "keyword")
                {
                    continue;
                }

                //微信底部菜单
                if (ctrlName == "Weixin" && (actionName == "DoMenuSave" && item.Key == "buttonList"))
                {
                    continue;
                }
                if (ctrlName == "Weixin" && ((actionName == "DoKeywordsSave" || actionName == "DoDefaultReplySave" || actionName == "DoSalutatorysSave") && item.Key == "text"))
                {
                    continue;
                }


                if (ctrlName == "Page" && (actionName == "PageDoEdit" || actionName == "PageDoPublish") && pageIgnoreKeys.Contains(item.Key))
                {
                    continue;
                }

                if (item.Value is System.String)
                {
                    paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(htmlEncoder.Encode(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(item.Value as string))))));
                }
            }
            foreach (var item in paraDic)
            {
                filterContext.ActionArguments.Remove(item.Key);
                filterContext.ActionArguments.Add(item.Key, item.Value);
            }
            //}
            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string area = filterContext.RouteData.DataTokens.Keys.Contains("area") ? filterContext.RouteData.DataTokens["area"].ToString() : "";
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();

            #region 消息中心后台跨域调用多图文页面
            if (action.ToLower() == "doarticletemplateget")
            {
                string origin = request.HttpContext.GetServerVariable("HTTP_ORIGIN");

                string[] allows = new string[] { "msg.mp", "ims.mp" };
                var isAllow = false;
                foreach (var allow in allows)
                {
                    if (origin.Contains(allow))
                    {
                        isAllow = true;
                        break;
                    }
                }
                if (isAllow && CommonBLL.IsMPOrigin(origin))
                {
                    response.Headers.TryAdd("Access-Control-Allow-Origin", origin);
                    response.Headers.TryAdd("Access-Control-Allow-Credentials", "true");
                }
            }
            #endregion

            string its = request.Query.TryGetValue("__its");
            if (!string.IsNullOrEmpty(area))
            {
                ViewBag.currentPagesUrl = area + "/";
            }
            ViewBag.currentPagesUrl += string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (its != null)
            {
                ViewBag.currentPagesUrl += string.Format("{0}/{1}?__its={2}", controller, action, int.TryParse(its, out var _its) ? _its : 0);
            }
            #endregion

            return base.OnActionExecutionAsync(filterContext, next);
        }

    }
}