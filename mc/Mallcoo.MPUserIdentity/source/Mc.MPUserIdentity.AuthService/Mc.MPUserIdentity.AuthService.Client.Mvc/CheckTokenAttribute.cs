using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Mc.MPUserIdentity.AuthService.Client.Mvc
{
    /// <summary>
    /// 
    /// </summary>
    public class CheckTokenAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 登录地址
        /// </summary>
        public string LoginUrl { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 当前域
        /// </summary>
        public string CurrentDomain { get; set; }
        /// <summary>
        /// 错误地址页
        /// </summary>
        public string ErrorUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool EnableAuthorization { get; set; }

        /// <summary>
        /// 检查是否第一次登录(已去掉，在登录时已过滤)
        /// </summary>
        public bool CheckFirstLogin { get; set; }

        /// <summary>
        /// 跳转的商场ID
        /// </summary>
        public long SelMallID { get; set; }

        /// <summary>
        /// 是否ajax调用
        /// </summary>
        private bool IsAjax { get; set; }

        private string param_mallId { get; set; }
        private string param_mallGroupId { get; set; }
        private string param_shopId { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="loginUrl"></param>
        /// <param name="currentDomain">当前站点域</param>
        /// <param name="callbackUrl"></param>
        /// <param name="enableAuthorization"></param>
        /// <param name="order"></param>
        /// <param name="checkFirstLogin"></param>
        public CheckTokenAttribute(string loginUrl, string currentDomain, string callbackUrl = null, bool enableAuthorization = false, int order = 10, bool checkFirstLogin = false, string errurl = "")
        {
            Order = order;
            this.LoginUrl = loginUrl;
            this.CurrentDomain = currentDomain;
            this.CallbackUrl = callbackUrl;
            this.EnableAuthorization = enableAuthorization;
            this.CheckFirstLogin = checkFirstLogin;
            this.ErrorUrl = errurl;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 第三方认证
            try
            {
                if (InnerAuth.Auth(filterContext))
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }
            }
            catch { }
            #endregion

            IsAjax = filterContext.HttpContext.Request.IsAjaxRequest();

            //验证用户登录状态
            bool isLogin = WebSiteAuth.IsLogin();
            if (!isLogin)
            {
                if (IsAjax)
                {
                    JsonDataResult result = new JsonDataResult();
                    result.Code = (int)CodeEnum.UserTokenError;
                    result.Message = "请先登录MP后台";
                    filterContext.Result = result;
                }
                else
                {
                    GetLoginRedirect(filterContext);
                }
            }
            else if (EnableAuthorization)
            {
                var authorize = filterContext.Controller as IAuthorize;
                if (authorize != null)
                {
                    var request = filterContext.HttpContext.Request;
                    GetParamFromContext(filterContext);

                    if (!string.IsNullOrEmpty(param_mallId))
                    {
                        long selmid = 0;
                        if (long.TryParse(param_mallId, out selmid))
                        {
                            SelMallID = selmid;
                        }
                    }
                    //Init参数  是否验证维保   是否验证商场平台
                    bool isjudge = true, isjudgeMall = true;
                    //判断Action是否加了忽略上产验证的特性
                    var ignoreCheckMall = filterContext.ActionDescriptor.IsDefined(typeof(IgnoreCheckMallAttribute), true);

                    #region 之前做过忽略的控制器方法，现在先加上，待所有控制器方法接入IgnoreMallShopAttribute可删除
                    var IgnoreControllerAction = new Dictionary<string, List<string>>();
                    IgnoreControllerAction.Add("mall", new List<string> { "malltips", "updatemallstatus" });
                    IgnoreControllerAction.Add("mallregapply", new List<string> { "saveauditinfo" });
                    IgnoreControllerAction.Add("maintenance", new List<string> { "list", "listview" });
                    IgnoreControllerAction.Add("shop", new List<string> { "updateshopstatus", "editv2" });
                    IgnoreControllerAction.Add("authconfig", new List<string> { "postedit" });
                    var controllerName = filterContext.RouteData.Values["controller"].ToString().ToLower();
                    var actionName = filterContext.RouteData.Values["action"].ToString().ToLower();
                    var ignoreControllerAndAction = IgnoreControllerAction.Keys.Contains(controllerName) && IgnoreControllerAction[controllerName].Contains(actionName);
                    #endregion

                    if (ignoreCheckMall || ignoreControllerAndAction)
                    {
                        //特殊controller和action不验证商场权限
                        isjudge = false;
                        isjudgeMall = false;
                    }
                    if (!string.IsNullOrWhiteSpace(param_mallGroupId))
                    {
                        //判定为集团层，不验证商场权限
                        long mgroupID = 0;
                        long.TryParse(param_mallGroupId, out mgroupID);
                        if (mgroupID > 0)
                        {
                            isjudge = false;
                            isjudgeMall = false;
                        }
                    }
                    Auth.Authorizer.Init(authorize, param_mallGroupId, param_mallId, param_shopId, GetErrorRedirect, filterContext, RedirectMallErrorAction, RedirectShopErrorAction, RedirectMallMaintenanceAction, isJudge: isjudge, isJudgeMall: isjudgeMall, loginInRedirectAct: GetLoginRedirect);

                    #region 为维保验证添加参数
                    try
                    {
                        if (authorize.Identity.CMSUser.IdentityType != Enum.CMSUserType.InnerUser)
                        {
                            //内部用户不添加参数，不校验维保
                            request.Headers.Add("Mallcoo-MallID", authorize.Identity.MallID.ToString());
                            request.Headers.Add("Mallcoo-GroupID", param_mallGroupId);
                            var projectParam = request.Headers["Mallcoo-BI-ProjectID"];
                            if (string.IsNullOrWhiteSpace(projectParam))
                            {
                                //BI1.0 和 IMS的入参规则
                                object obj;
                                filterContext.ActionParameters.TryGetValue("projectID", out obj);
                                if (obj != null) projectParam = obj.ToString();
                            }
                            if (!string.IsNullOrWhiteSpace(projectParam))
                            {
                                request.Headers.Add("Mallcoo-ProjectID", projectParam);
                            }
                        }

                    }
                    catch { }
                    #endregion

                }
            }


            base.OnActionExecuting(filterContext);
        }
        private void GetParamFromContext(ActionExecutingContext filterContext)
        {
            try
            {
                var request = filterContext.HttpContext.Request;
                param_mallGroupId = request["mgroupID"];
                param_mallId = request["mallID"];
                param_shopId = request["shopID"];
                if (filterContext.ActionParameters.Count > 0)
                {
                    var bosyParam = filterContext.ActionParameters.FirstOrDefault().Value;
                    var bosyStr = JsonConvert.SerializeObject(bosyParam);
                    var commonBody = JsonConvert.DeserializeObject<CommonBody>(bosyStr.ToLower());
                    if (commonBody != null)
                    {
                        if (string.IsNullOrEmpty(param_mallGroupId) && !string.IsNullOrEmpty(commonBody.mallgroupid))
                        {
                            param_mallGroupId = commonBody.mallgroupid;
                        }
                        if (string.IsNullOrEmpty(param_mallId) && !string.IsNullOrEmpty(commonBody.mallid))
                        {
                            param_mallId = commonBody.mallid;
                        }
                        if (string.IsNullOrEmpty(param_shopId) && !string.IsNullOrEmpty(commonBody.shopid))
                        {
                            param_shopId = commonBody.shopid;
                        }
                    }

                }

            }
            catch (Exception)
            {
            }
        }
        /// <summary>
        /// 跳转到登录
        /// </summary>
        /// <param name="filterContext"></param>
        /// <returns></returns>
        private void GetLoginRedirect(object filterContext)
        {
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Url.PathAndQuery.Substring(1);
            }
            else
            {
                currCallbackUrl = CallbackUrl;
            }

            var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(LoginUrl, paramDict));
        }

        /// <summary>
        /// 跳转到修改密码
        /// </summary>
        /// <param name="filterContext"></param>
        private void GetModifyPWDRedirect(object filterContext)
        {
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Url.PathAndQuery.Substring(1);
            }
            else
            {
                currCallbackUrl = CallbackUrl;
            }

            var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(LoginUrl + "Home/PasswordChange", paramDict));
        }


        /// <summary>
        /// 跳转到错误页面
        /// </summary>
        /// <param name="filterContext"></param>
        /// <returns></returns>
        private void GetErrorRedirect(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = (int)CodeEnum.Error,
                    Message = "对不起，用户已失效或该页面您无权限访问"
                };
                return;
            }
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Url.PathAndQuery.Substring(1);
            }
            else
            {
                currCallbackUrl = CallbackUrl;
            }
            var toUrl = LoginUrl;
            //跳转到错误也地址
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                toUrl = ErrorUrl;
            }
            else
            {
                if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp-t.mallcoo.cn/Home/PermissionError";
                }
                else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp-p.mallcoo.cn/Home/PermissionError";
                }
                else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp.mallcoo.cn/Home/PermissionError";
                }
            }
            var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(toUrl, paramDict));
        }

        /// <summary>
        /// 跳转到错误页面【商场无效】
        /// </summary>
        /// <param name="filterContext"></param>
        /// <returns></returns>
        private void RedirectMallErrorAction(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = (int)CodeEnum.Error,
                    Message = "您的系统已被冻结,请立即联系您的客户经理"
                };
                return;
            }
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Url.PathAndQuery.Substring(1);
            }
            else
            {
                currCallbackUrl = CallbackUrl;
            }
            var toUrl = LoginUrl;
            //跳转到错误也地址
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                toUrl = ErrorUrl;
            }
            else
            {
                if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp-t.mallcoo.cn/Home/MallError";
                }
                else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp-p.mallcoo.cn/Home/MallError";
                }
                else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp.mallcoo.cn/Home/MallError";
                }
            }

            var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(toUrl, paramDict));
        }

        /// <summary>
        /// 商家无效
        /// </summary>
        /// <param name="filterContext"></param>
        private void RedirectShopErrorAction(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = (int)CodeEnum.Error,
                    Message = "对不起，该商家已冻结或已删除"
                };
                return;
            }
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Url.PathAndQuery.Substring(1);
            }
            else
            {
                currCallbackUrl = CallbackUrl;
            }
            var toUrl = LoginUrl;
            //跳转到错误也地址
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                toUrl = ErrorUrl;
            }
            else
            {
                if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp-t.mallcoo.cn/Home/ShopError";
                }
                else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp-p.mallcoo.cn/Home/ShopError";
                }
                else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                {
                    toUrl = "https://pmsn.mp.mallcoo.cn/Home/ShopError";
                }
            }

            var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(toUrl, paramDict));
        }

        /// <summary>
        /// 维保信息
        /// </summary>
        /// <param name="filterContext"></param>
        private void RedirectMallMaintenanceAction(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = (int)CodeEnum.Error,
                    Message = "您的系统维保服务已到期,请立即联系客户经理续保"
                };
                return;
            }
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Url.PathAndQuery.Substring(1);
            }
            else
            {
                currCallbackUrl = CallbackUrl;
            }
            var toUrl = LoginUrl;
            //跳转到错误也地址
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                toUrl = ErrorUrl;
            }
            else
            {
                if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
                {
                    toUrl = "https://mp-t.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
                }
                else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                {
                    toUrl = "https://mp-p.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
                }
                else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                {
                    toUrl = "https://mp.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
                }
            }

            var paramDict = new Dictionary<string, string>
            {
                //{"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

            ((ActionExecutingContext)filterContext).Result = new RedirectResult(toUrl);
        }

    }
}
