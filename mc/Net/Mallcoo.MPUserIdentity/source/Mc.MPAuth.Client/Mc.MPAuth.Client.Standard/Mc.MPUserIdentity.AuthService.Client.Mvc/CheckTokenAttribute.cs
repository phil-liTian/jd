using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.Code;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;
using System.Web;
using System.IO;
using Microsoft.AspNetCore.Http.Internal;
using Newtonsoft.Json;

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
        /// 
        /// </summary>
        /// <param name="enableAuthorization"></param>
        /// <param name="order"></param>
        public CheckTokenAttribute(bool enableAuthorization = true, int order = 10)
        {
            Order = order;
            this.EnableAuthorization = enableAuthorization;
        }

        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            IsAjax = filterContext.HttpContext.Request.IsAjaxRequest() || string.IsNullOrWhiteSpace(CallbackUrl);

            #region 第三方认证
            try
            {
                if (!IsAjax)
                {
                    if (InnerAuth.Auth(filterContext))
                    {
                        base.OnActionExecuting(filterContext);
                        return;
                    }
                }

            }
            catch { }
            #endregion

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

                    var queryMallID = request.Query.TryGetValue("mallID");
                    var queryGroupID = request.Query.TryGetValue("mgroupID");
                    var queryShopID = request.Query.TryGetValue("shopID");
                    if (IsAjax)
                    {
                        var body = GetParamFromBody(request);
                        if (body != null)
                        {
                            queryMallID = body.MallID.ToString();
                            queryGroupID = body.GroupID.ToString();
                            queryShopID = body.ShopID.ToString();
                        }
                    }

                    #region 获取跳转的商场  
                    if (!string.IsNullOrEmpty(queryMallID))
                    {
                        long selmid = 0;
                        if (long.TryParse(queryMallID, out selmid))
                        {
                            SelMallID = selmid;
                        }
                    }
                    #endregion

                    //Init参数  是否验证维保   是否验证商场平台
                    bool isjudge = true, isjudgeMall = true;
                    //判断Action是否加了忽略上产验证的特性
                    var ignoreCheckMall = filterContext.HttpContext.IsDefined(typeof(IgnoreCheckMallAttribute), true);

                    if (ignoreCheckMall)
                    {
                        //特殊controller和action不验证商场权限
                        isjudge = false;
                        isjudgeMall = false;
                    }

                    if (!string.IsNullOrWhiteSpace(queryGroupID))
                    {
                        //判定为集团层，不验证商场权限
                        long mgroupID = 0;
                        long.TryParse(queryGroupID, out mgroupID);
                        if (mgroupID > 0)
                        {
                            isjudge = false;
                            isjudgeMall = false;
                        }
                    }

                    Auth.Authorizer.Init(authorize, queryGroupID, queryMallID, queryShopID, GetErrorRedirect, filterContext, RedirectMallErrorAction, RedirectShopErrorAction, RedirectMallMaintenanceAction, isJudge: isjudge, isJudgeMall: isjudgeMall, loginInRedirectAct: GetLoginRedirect);
                    #region 为维保验证添加参数
                    try
                    {
                        //内部用户不添加参数，不校验维保
                        if (authorize.Identity.CMSUser.IdentityType != Enum.CMSUserType.InnerUser)
                        {
                            request.Headers.Add("Mallcoo-MallID", authorize.Identity.MallID.ToString());
                            if (!string.IsNullOrWhiteSpace(queryGroupID))
                            {
                                request.Headers.Add("Mallcoo-GroupID", queryGroupID);
                            }
                            var projectParam = request.Headers["Mallcoo-BI-ProjectID"];
                            if (string.IsNullOrWhiteSpace(projectParam))
                            {
                                //BI1.0 和 IMS的入参规则
                                object obj;
                                filterContext.ActionArguments.TryGetValue("projectID", out obj);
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

        /// <summary>
        /// 跳转到登录
        /// </summary>
        /// <param name="filterContext"></param>
        /// <returns></returns>
        private void GetLoginRedirect(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = (int)CodeEnum.UserTokenError,
                    Message = "请先登录MP后台"
                };
            }
            string currCallbackUrl = null;
            //回调地址
            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value.Substring(1);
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
            }
            else
            {
                string currCallbackUrl = null;
                //回调地址
                if (string.IsNullOrWhiteSpace(CallbackUrl))
                {
                    currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value.Substring(1);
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
                        toUrl = "http://pmsn.mp-t.mallcoo.cn/Home/PermissionError";
                    }
                    else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                    {
                        toUrl = "http://pmsn.mp-p.mallcoo.cn/Home/PermissionError";
                    }
                    else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                    {
                        toUrl = "http://pmsn.mp.mallcoo.cn/Home/PermissionError";
                    }
                }
                var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

                ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(toUrl, paramDict));
            }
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
                    Code = (int)CodeEnum.MallError,
                    Message = "您的系统已被冻结,请立即联系您的客户经理"
                };
            }
            else
            {
                string currCallbackUrl = null;
                //回调地址
                if (string.IsNullOrWhiteSpace(CallbackUrl))
                {
                    currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value.Substring(1);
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
                        toUrl = "http://pmsn.mp-t.mallcoo.cn/Home/MallError";
                    }
                    else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                    {
                        toUrl = "http://pmsn.mp-p.mallcoo.cn/Home/MallError";
                    }
                    else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                    {
                        toUrl = "http://pmsn.mp.mallcoo.cn/Home/MallError";
                    }
                }

                var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

                ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(toUrl, paramDict));
            }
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
                    Code = (int)CodeEnum.ShopError,
                    Message = "您的系统已被冻结,请立即联系您的客户经理"
                };
            }
            else
            {
                string currCallbackUrl = null;
                //回调地址
                if (string.IsNullOrWhiteSpace(CallbackUrl))
                {
                    currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value.Substring(1);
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
                        toUrl = "http://pmsn.mp-t.mallcoo.cn/Home/ShopError";
                    }
                    else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                    {
                        toUrl = "http://pmsn.mp-p.mallcoo.cn/Home/ShopError";
                    }
                    else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                    {
                        toUrl = "http://pmsn.mp.mallcoo.cn/Home/ShopError";
                    }
                }

                var paramDict = new Dictionary<string, string>
            {
                {"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
            };

                ((ActionExecutingContext)filterContext).Result = new RedirectResult(Common.AddUrlParams(toUrl, paramDict));
            }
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
                    Code = (int)CodeEnum.MallMaintenanceError,
                    Message = "您的商场维保已过期,请立即联系您的客户经理"
                };
                return;
            }
            else
            {
                string currCallbackUrl = null;
                //回调地址
                if (string.IsNullOrWhiteSpace(CallbackUrl))
                {
                    currCallbackUrl = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value.Substring(1);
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
                        toUrl = "http://mp-t.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
                    }
                    else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
                    {
                        toUrl = "http://mp-p.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
                    }
                    else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
                    {
                        toUrl = "http://mp.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
                    }
                }

                var paramDict = new Dictionary<string, string>
                {
                    //{"callbackUrl", HttpUtility.UrlEncode(currCallbackUrl) }
                };

                ((ActionExecutingContext)filterContext).Result = new RedirectResult(toUrl);
            }
        }
        /// <summary>
        /// 取body参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private IdentityContext GetParamFromBody(HttpRequest request)
        {
            try
            {
                var result = string.Empty;
                request.EnableBuffering();
                request.Body.Position = 0;
                using (StreamReader reader = new StreamReader(request.Body))
                {
                    result = reader.ReadToEnd();
                }
                if (!string.IsNullOrWhiteSpace(result))
                {
                    return JsonConvert.DeserializeObject<IdentityContext>(result);
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }

        }

    }
}
