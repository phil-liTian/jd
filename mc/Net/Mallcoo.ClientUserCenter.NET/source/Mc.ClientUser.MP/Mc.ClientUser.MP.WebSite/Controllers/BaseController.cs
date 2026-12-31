using Mallcoo.AspNetCore.MP;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MongoDB.Repository;
using Nest;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Dml.Diagram;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    /// <summary>
    /// BaseController 登录后Controller基类
    /// </summary>
    //[Mc.MPUserIdentity.AuthService.Client.Mvc.CheckToken("")]
    [CheckLogin]
    [Basic]
    //[TracingLog]
    //[OperateLog]
    public class BaseController : Controller, IAuthorize
    {
        public IdentityContext Identity { get; set; }

        public ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore,

        };

        /// <summary>
        /// 返回JsonResult
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected JsonResult JsonResult(object data)
        {
            return Json(data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss

            //判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            //if (filterContext.ActionDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any() || filterContext.ActionDescriptor.ControllerDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any())
            //{
            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            var controllerName = filterContext.RouteData?.Values?["controller"]?.ToString() ?? string.Empty;
            var actionName = filterContext.RouteData?.Values?["action"]?.ToString() ?? string.Empty;
            foreach (var item in filterContext.ActionArguments)
            {
                //TODO：这里会员权益页面配置不能使用XSS过滤
                if (controllerName == "Member" && actionName == "DoEditMemberPrivilege" && item.Key == "detailList")
                {
                    continue;
                }
                if (controllerName == "Checkin" && actionName == "DoEdit" && item.Key == "checkinActivityRemark")
                {
                    continue;
                }
                if (controllerName == "MallCard" && actionName == "SaveCardConfig")
                {
                    continue;
                }
                if (controllerName == "Agreement" && actionName == "DoUserAgreementSave" && item.Key == "agreementContent" && item.Key == "agreementDiyContent")
					{
                    continue;
                }
                if (controllerName == "Member" && actionName == "PostCardEdit")
                {
                    continue;
                }
                if (controllerName == "OutSource" && actionName == "DoMcRVShopRuleConfig")
                {
                    continue;
                }
                if (controllerName == "OutSource" && actionName == "DoMcRVMallRuleConfig" && item.Key == "postData")
                {
                    continue;
                }
                if (controllerName == "AliPay" && actionName == "AliPayCRMConfigDoEdit")
                {
                    continue;
                }
                if (controllerName == "Member" && actionName == "MallMemberListView" && item.Key == "mobile")
                {
                    continue;
                }
                if (controllerName == "Member" && actionName == "ExportMallMembersByCondition" && item.Key == "mobile")
                {
                    continue;
                }
                if (controllerName == "Member" && actionName == "UserListView" && item.Key == "mobile")
                {
                    continue;
                }
                if (controllerName == "Member" && actionName == "ExportUserByCondition" && item.Key == "mobile")
                {
                    continue;
                }
                if (controllerName == "Consume" && actionName == "UserHistoryListView" && item.Key == "shopName")
                {
                    continue;
                }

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
            //}
            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();
            string its = request.Query.TryGetValue("__its");

            ViewBag.currentPagesUrl = string.Format("{0}/{1}", controller, action);
            //处理同一路由不同页面的问题
            if (!string.IsNullOrWhiteSpace(its))
            {
                ViewBag.currentPagesUrl = string.Format("{0}/{1}?__its={2}", controller, action, Convert.ToInt32(its));
            }
            else
            {
                its = request.Query.TryGetValue("lotteryType");
                if (!string.IsNullOrWhiteSpace(its))
                {
                    ViewBag.currentPagesUrl = string.Format("{0}/{1}?lotteryType={2}", controller, action, Convert.ToInt32(its));
                }
            }

            #endregion
        }

        public virtual JsonResult JsonSuccess(string msg = "操作成功!", object obj = null)
        {
            return JsonResult(new { success = true, msg = msg, data = obj });
        }
        public virtual JsonResult JsonError(string msg = "操作失败!", object obj = null)
        {
            return JsonResult(new { success = false, msg = msg, data = obj });
        }

    }
}