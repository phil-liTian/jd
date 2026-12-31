using Mc.Custom.MP.WebSite.Filters;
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
using Mc.Custom.MP.WebSite.Util;
using Mc.Custom.MP.Business;
using System.Threading;
using Mc.Custom.MP.Repository.Logs;
using Mc.Custom.Enum.Logs;
using Mc.Coupon.API.ClientCode;
using Mc.Mall.Service.ContractModel;

namespace Mc.Custom.MP.WebSite.Controllers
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

        /// <summary>
        /// 检查是否有管理的权限-MallIDs，内部用户入参不存在有效MallID时返回null，其他用户则与可管理MallIDs求并集后返回(null或无效入参会变成空集合)，
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        protected virtual IEnumerable<long> CheckMallIDs(IEnumerable<long> mallIds)
        {
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
            {
                if (mallIds.Count() == 1 && mallIds.First() == 0)
                {
                    return null;
                }
                return mallIds;
            }
            else
            {
                if (Identity.CMSUser.MallIDList == null)
                {
                    return new List<long>();
                }
                if (mallIds == null)
                {
                    return Identity.CMSUser.MallIDList;
                }
                else
                {
                    return Identity.CMSUser.MallIDList.Intersect(mallIds);
                }
            }
        }

        /// <summary>
        /// 获取集团商场列表
        /// </summary>
        /// <param name="groupId">集团ID</param>
        /// <param name="isFilterIdentity">是否只返回有管理权限的</param>
        /// <param name="mallIds">过滤指定MallIDs</param>
        /// <returns></returns>
        protected virtual async Task<IEnumerable<MallInfoSimpleModel>> GetGroupMallList(long groupId, bool isFilterIdentity = true, IEnumerable<long> mallIds = null)
        {
            IEnumerable<MallInfoSimpleModel> resultMallList;
            //获取集团商场
            var mallList = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new Mall.Service.ContractModel.GetGroupMallRequest()
            {
                GroupID = groupId
            });
            if (mallList.Code != 1)
            {
                return null;
            }
            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
            {
                resultMallList = mallList.Data.List;
            }
            else
            {
                if (Identity.CMSUser.MallIDList == null)
                {
                    return null;
                }
                resultMallList = mallList.Data.List.Where(o => Identity.CMSUser.MallIDList.Contains(o.MallID));
            }
            if (mallIds != null)
            {
                var _mallIds = CheckMallIDs(mallIds);
                resultMallList = resultMallList.Where(o => _mallIds.Contains(o.MallID));
            }

            return resultMallList;
        }

        protected override void OnException(ExceptionContext filterContext)
        {
            if (filterContext.Exception is System.Web.HttpRequestValidationException)
            {
                filterContext.Result = Json(new { success = false, err = "操作失败，不允许输入脚本！" });
                filterContext.ExceptionHandled = true;
            }
            else if (filterContext.Exception is Models.Exceptions.MallPermissionException)
            {
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    System.Web.HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
                    System.Web.HttpContext.Current.Response.Write(JsonConvert.SerializeObject(new { success = false, msg = filterContext.Exception.Message }));
                    System.Web.HttpContext.Current.Response.End();
                }
                else
                {
                    CommonBLL.GotoError(1);
                }
            }
            else
            {
                //filterContext.Result = Json(new { success = false, err = "异常：" + filterContext.Exception.ToString() }, JsonRequestBehavior.AllowGet);
                //filterContext.ExceptionHandled = true;
                new Task(async () =>
                {
                    await Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest
                    {
                        Exception = filterContext.Exception.StackTrace,
                        Type = (int)BusinessLogType.CustomMP,
                        TypeName = BusinessLogType.CustomMP.GetDesc()
                    });
                }).Start();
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
        /// 返回Json
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected ActionResult JsonByJSONNET(object data)
        {
            return Content(JsonConvert.SerializeObject(data, new JsonSerializerSettings { DateFormatString = "yyyy-MM-dd HH:mm:ss" }), "application/json");
        }

        /// <summary>
        /// 返回Json
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected ActionResult JsonByJSONNET(object data, JsonSerializerSettings serializerSettings)
        {
            return Content(JsonConvert.SerializeObject(data, serializerSettings), "application/json");
        }

        protected ActionResult ParamErrorResponse
        {
            get
            {
                return Json(Models.ResponseModel.ParamErrorResponse, JsonRequestBehavior.AllowGet);
            }
        }
        protected ActionResult PermissionErrorResponse
        {
            get
            {
                return Json(Models.ResponseModel.PermissionErrorResponse, JsonRequestBehavior.AllowGet);
            }
        }
        protected ActionResult SuccessResponse
        {
            get
            {
                return Json(Models.ResponseModel.SuccessResponse, JsonRequestBehavior.AllowGet);
            }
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
        /// 无商场权限
        /// </summary>
        public void ThrowMallPermissionException()
        {
            throw new Models.Exceptions.MallPermissionException();
        }

        public void SetCurrentUserToBusiness<T>(T business) where T : BaseBusiness
        {
            business.CurrentUser = new User()
            {
                UserId = Identity.CMSUser.ID,
                UserName = Identity.CMSUser.Name,
                MallName = Identity.CMSUser.MallName,
                NickName = Identity.CMSUser.NickName,
                RealName = Identity.CMSUser.RealName,
                Mobile = Identity.CMSUser.Mobile,
                Company = Identity.CMSUser.Company,
                IdentityType = (int)Identity.CMSUser.IdentityType,
                Email = Identity.CMSUser.Email,
                AuthType = Identity.CMSUser.AuthType,
                MallIDList = Identity.CMSUser.MallIDList,
            };
        }

        /// <summary>
        /// 判断隐私字段权限
        /// </summary>
        /// <param name="permission">隐私字段</param>
        /// <param name="type">1：列表，2：导出</param>
        /// <returns></returns>
        public bool CheckDataPermission(Util.DataPermissionList permission, int? type = 1)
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
        /// <param name="value">原字符串</param>
        /// <param name="startLen">保留前缀长度</param>
        /// <param name="endLen">保留后缀长度</param>
        /// <param name="specialChar">替换字符</param>
        /// <param name="isReplace">是否替换（true=脱敏）</param>
        // 手机号：ReplaceWithSpecialChars(sc.Mobile,3,4,isReplace:true)
        // 姓名： ReplaceWithSpecialChars(userinfo.UserName, 1, 0, isReplace: true)
        // 身份证号：ReplaceWithSpecialChars(userinfo.IDNum, 3, 4, isReplace: true)
        // 地址：ReplaceWithSpecialChars(userinfo.Address, 3, 0, isReplace: true)
        // <returns></returns>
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
