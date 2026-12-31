using Mc.Coupon.Weixin.MP.WebSite.Filters;
using Mc.Coupon.Weixin.MP.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.Enum;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Coupon.Weixin.MP.WebSite.Controllers
{
    /// <summary>
    /// BaseController
    /// </summary>
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {
        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        /// <summary>
        /// 用户身份信息
        /// </summary>
        public IdentityContext Identity { get; set; }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss

            //判断MVC的方法或控制器是否关闭XSS验证，如果关闭XSS验证则需要进行入参AntiXss过滤
            if (filterContext.ActionDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any() || filterContext.ActionDescriptor.ControllerDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any())
            {
                Dictionary<string, string> paraDic = new Dictionary<string, string>();
                foreach (var item in filterContext.ActionParameters)
                {
                    if (item.Value is System.String)
                    {
                        paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(HttpUtility.HtmlDecode(HttpUtility.UrlDecode(item.Value as string))))));
                    }
                }
                foreach (var item in paraDic)
                {
                    filterContext.ActionParameters.Remove(item.Key);
                    filterContext.ActionParameters.Add(item.Key, item.Value);
                }
            }

            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();

            #endregion
        }

        protected override void OnException(ExceptionContext filterContext)
        {
            if (filterContext.Exception is System.Web.HttpRequestValidationException)
            {
                filterContext.Result = Json(new { success = false, err = "操作失败，不允许输入脚本！" });
                filterContext.ExceptionHandled = true;
            }
            else
            {
                if (WebConfig.EnvironmentType == "2")
                    CommonBLL.Goto500Error();
            }
            base.OnException(filterContext);
        }



        /// <summary>
        /// 返回JsonResult
        /// </summary>
        /// <param name="data"></param>
        /// <param name="behavior"></param>
        /// <returns></returns>
        protected JsonResult JsonResult(object data, JsonRequestBehavior behavior = JsonRequestBehavior.AllowGet)
        {
            return Json(data, behavior);
        }

        /// <summary>
        /// 判断当前用户是否有权限操作相应商场
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public bool CheckMallPermission(long? mallID)
        {
            var flag = false;

            if (mallID.HasValue)
            {
                flag = Identity.CMSUser.IdentityType == CMSUserType.InnerUser
                    || Identity.CMSUser.MallIDList.Contains(mallID.Value);
            }

            return flag;
        }


    }
}