using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.AppStore.ClientApp.WebSite.Filters;
using Mc.AppStore.ClientApp.WebSite.Util;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.ContractModel;

namespace Mc.AppStore.ClientApp.WebSite.Controllers
{

    [Basic]
    //[CheckLogin]
    public class BaseController : Controller, MPUserIdentity.AuthService.Client.Auth.IAuthorize
    {

        /// <summary>
        /// 序列化设置
        /// </summary>
        protected static readonly JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };


        public CMSUserSModel CurrentUser { get; set; }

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
            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            foreach (var item in filterContext.ActionParameters)
            {
                if (item.Value is System.String)
                {
                    paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(item.Value as string))); 
                }
            }
            foreach (var item in paraDic)
            {
                filterContext.ActionParameters.Remove(item.Key);
                filterContext.ActionParameters.Add(item.Key, item.Value);
            }
            #endregion

            #region 获取当前页面URL【统一菜单必加代码】

            //获得当前URL的Controller和Action
            ViewBag.CallbackUrl = WebConfig.SiteDomain_Current+ filterContext.HttpContext.Request.Url.PathAndQuery;
            ViewBag.User = CurrentUser = WebSiteAuth.GetLoginUser();
            #endregion

            ViewBag.visitorId = CurrentUser != null ? CurrentUser.ID : 0;
            ViewBag.userName = CurrentUser != null ? CurrentUser.Name : "";
            ViewBag.userType = CurrentUser != null ? CurrentUser.IdentityType : 0;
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
                if (CommonBLL.IsPublished.ToLower() == "true")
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