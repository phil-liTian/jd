using Mc.Content.MP.WebSite.Filters;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Content.MP.WebSite.Util;
using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Mc.Content.MP.WebSite.Controllers
{
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, IAuthorize
    {
        private static ShopRepo shopRepo = new ShopRepo();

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

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            #region 全局过滤AntiXss
            var descriptor = (ControllerActionDescriptor)filterContext.ActionDescriptor;
            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            foreach (var item in filterContext.ActionArguments)
            {
                //TODO：这里为屈博支付宝配置页面有两项配置不能使用XSS过滤，所以有啦以下代码
                if (descriptor.ControllerName == "PayConfig" && descriptor.ActionName == "SaveAlipayConfig" && (item.Key == "privatekeywap" || item.Key == "publickeywap"))
                {
                    continue;
                }

                if (item.Value is System.String)
                {
                    paraDic.Add(item.Key, (string.IsNullOrEmpty(item.Value as string) ? string.Empty : HttpUtility.HtmlDecode(item.Value as string))); //Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(HttpUtility.HtmlDecode(HttpUtility.UrlDecode()))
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

            string controller = filterContext.RouteData.Values["controller"].ToString();
            string action = filterContext.RouteData.Values["action"].ToString();
            try
            {
                if (controller!=null&&controller.ToLower() == "common")
                {
                    string origin = request.Headers["Origin"];
                    if(!string.IsNullOrEmpty(origin)) 
                    { 
                        if(origin.Replace("-t", "").Replace("-p", "").IndexOf("mp-bms.saas.cmsk1979.com") >= 0)
                        {
                            response.Headers.Add("Access-Control-Allow-Origin", origin);
                            response.Headers.Add("Access-Control-Allow-Credentials", "true");
                        }
                    }
                }
            }
            catch
            {

            }
            #endregion
        }



        /// <summary>
        /// 返回JsonResult
        /// </summary>
        /// <param name="data"></param>
        /// <param name="behavior"></param>
        /// <returns></returns>
        protected JsonResult JsonResult(object data)
        {
            return Json(data);
        }

        public virtual JsonResult JsonSuccess(string msg = "操作成功", object obj = null)
        {
            return Json(new { Code = 200, data = obj, msg = msg });
        }

        public virtual JsonResult JsonError(string msg = "操作失败", int code = 400, object obj = null)
        {
            return Json(new { Code = code, data = obj, msg = msg });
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