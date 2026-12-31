using Mc.Invite.MP.WebSite.Filters;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.Invite.MP.WebSite.Util;
using Mc.Invite.MP.Business;
using System.Threading;

namespace Mc.Invite.MP.WebSite.Controllers
{
    [CheckLogin]
    [Basic]
    public class BaseController : Controller, IAuthorize
    {

        public BaseBusiness ControllBasebusiness { get; protected set; }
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
            //if (filterContext.ActionDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any() || filterContext.ActionDescriptor.ControllerDescriptor.GetCustomAttributes(typeof(ValidateInputAttribute), true).Any())
            //{
            Dictionary<string, string> paraDic = new Dictionary<string, string>();
            foreach (var item in filterContext.ActionParameters)
            {
                //TODO：这里为屈博支付宝配置页面有两项配置不能使用XSS过滤，所以有啦以下代码
                if (filterContext.ActionDescriptor.ControllerDescriptor.ControllerName == "PayConfig" && filterContext.ActionDescriptor.ActionName == "SaveAlipayConfig" && (item.Key == "privatekeywap" || item.Key == "publickeywap"))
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
                filterContext.ActionParameters.Remove(item.Key);
                filterContext.ActionParameters.Add(item.Key, item.Value);
            }
            //}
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
                //filterContext.Result = Json(new { success = false, err = "异常：" + filterContext.Exception.ToString() }, JsonRequestBehavior.AllowGet);
                //filterContext.ExceptionHandled = true;
                if (CommonBLL.IsPublished.ToLower() == "true")
                {
                    CommonBLL.GotoError(url: "https://mp.mallcoo.cn/error.html");
                }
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



        /// <summary>
        /// 判断隐私字段权限
        /// </summary>
        /// <param name="permission"></param>
        /// <param name="type">1：列表，2导出</param>
        /// <returns></returns>
        public bool CheckDataPermission(DataPermissionList permission, int? type = 1)
        {
            if (Identity.CMSUser.ID > 0
        && Identity.CMSUser.DataPermission != null
        && Identity.CMSUser.DataPermission.IsSensitiveFieldControl
        && Identity.CMSUser.DataPermission.SensitiveFieldNameList != null && Identity.CMSUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                if ((type == 1 && Identity.CMSUser.DataPermission.IsSensitiveFieldQuery) || (type == 2 && Identity.CMSUser.DataPermission.IsSensitiveFieldExport))
                {
                    if (Identity.CMSUser.DataPermission.SensitiveFieldNameList.Contains(permission.ToString()))
                    {
                        return true;
                    }
                }

            }
            return false;
        }

        /// <summary>
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// 手机号：ReplaceWithSpecialChars(sc.Mobile,3,4,isReplace:true)
        // 姓名： ReplaceWithSpecialChars(userinfo.UserName, 1, 0, isReplace: true)
        //身份证号：ReplaceWithSpecialChars(userinfo.IDNum, 3, 4, isReplace: true)
        //地址：ReplaceWithSpecialChars(userinfo.Address, 3, 0, isReplace: true)
        //Email：ReplaceWithSpecialChars(userinfo.Email, 3, endEmailIndex, isReplace: true)
        //车牌号：ReplaceWithSpecialChars(userinfo.CarNO, 3, 1, isReplace: true)
        //：ReplaceWithSpecialChars(userinfo.NickName, 1, 0, isReplace: true)

        /// <returns></returns>
        public string ReplaceWithSpecialChars(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }



    }
    public class BaseController<T> : BaseController where T : BaseBusiness, new()
    {
        protected static Dictionary<string, object> cache = new Dictionary<string, object>();

        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <param name="key">缓存key</param>
        /// <param name="action">如果没有缓存时能否获取到数据的函数</param>
        /// <param name="timeSpace">缓存保留时长</param>
        /// <returns></returns>
        protected async Task<object> getCache(string key, Func<Task<object>> action = null, int timeSpace = 10 * 60 * 1000)
        {
            if (cache.ContainsKey(key))
            {
                return cache[key];
            }
            else
            {
                Task<object> To = action?.Invoke();
                if (To != null)
                {
                    object o = await To;
                    if (o != null)
                    {
                        cache.Add(key, o);
                        Task.Run(() =>
                        {
                            Thread.Sleep(timeSpace);
                            cache.Remove(key);
                        });
                        return o;
                    }
                }
                return null;
            }
        }

        protected T baseBusiness { get; private set; }
        public BaseController()
        {
            ControllBasebusiness = new T();
            baseBusiness = ControllBasebusiness as T;
        }
    }
}