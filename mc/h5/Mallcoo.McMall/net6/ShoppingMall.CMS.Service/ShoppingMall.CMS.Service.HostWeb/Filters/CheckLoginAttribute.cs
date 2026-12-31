using Mallcoo.AspNetCore.MP;
using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.AuthService.Client.Auth;
using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Core;
using System.Web;
using HttpRequest = Microsoft.AspNetCore.Http.HttpRequest;

namespace ShoppingMall.CMS.Service.HostWeb.Filters
{
    /// <summary>
    /// 登录验证过滤器
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CheckLoginAttribute : ActionFilterAttribute
    {
        #region 初始化


        private static Result result = new Result()
        {
            Code = CodeEnum.NotLogin,
            Message = "您尚未登录，请先登录后再进行操作"
        };

        public static new Func<HttpResponseMessage> MustLoginResponse = () => new HttpResponseMessage()
        {
            Content = new ObjectContent<Result>(result, new System.Net.Http.Formatting.JsonMediaTypeFormatter())
        };

        #endregion

        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="order"></param>
        /// <param name="isCrossDomain"></param>
        //public CheckLoginAttribute(string callbackUrl = null, int order = 10, bool isCrossDomain = false)
        //    : base( "", "", callbackUrl, true)
        //{
        //}


        //
        // 摘要:
        //     登录地址
        public string LoginUrl { get; set; }

        //
        // 摘要:
        //     回调地址
        public string CallbackUrl { get; set; }

        //
        // 摘要:
        //     当前域
        public string CurrentDomain { get; set; }

        //
        // 摘要:
        //     错误地址页
        public string ErrorUrl { get; set; }

        public bool EnableAuthorization { get; set; }

        //
        // 摘要:
        //     检查是否第一次登录(已去掉，在登录时已过滤)
        public bool CheckFirstLogin { get; set; }

        //
        // 摘要:
        //     跳转的商场ID
        public long SelMallID { get; set; }

        //
        // 摘要:
        //     是否ajax调用
        private bool IsAjax { get; set; }

        //
        // 摘要:
        //     构造函数
        //
        // 参数:
        //   loginUrl:
        //
        //   currentDomain:
        //     当前站点域
        //
        //   callbackUrl:
        //
        //   enableAuthorization:
        //
        //   order:
        //
        //   checkFirstLogin:
        public CheckLoginAttribute(string loginUrl, string currentDomain, string callbackUrl = null, bool enableAuthorization = false, int order = 10, bool checkFirstLogin = false, string errurl = "")
        {
            base.Order = order;
            LoginUrl = loginUrl;
            CurrentDomain = currentDomain;
            CallbackUrl = callbackUrl;
            EnableAuthorization = enableAuthorization;
            CheckFirstLogin = checkFirstLogin;
            ErrorUrl = errurl;
        }

        //
        // 参数:
        //   enableAuthorization:
        //
        //   order:
        public CheckLoginAttribute(bool enableAuthorization = true, int order = 10)
        {
            base.Order = order;
            EnableAuthorization = enableAuthorization;
        }


        //
        // 摘要:
        //     OnActionExecuting
        //
        // 参数:
        //   filterContext:
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //IsAjax = filterContext.HttpContext.Request.IsAjaxRequest() || string.IsNullOrWhiteSpace(CallbackUrl);
            IsAjax = filterContext.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || string.IsNullOrWhiteSpace(CallbackUrl);
            try
            {
                if (!IsAjax && InnerAuth.Auth(filterContext))
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }
            }
            catch
            {
            }

            if (!WebSiteAuth.IsLogin())
            {
                if (IsAjax)
                {
                    JsonDataResult jsonDataResult = new JsonDataResult();
                    jsonDataResult.Code = 320;
                    jsonDataResult.Message = "请先登录MP后台";
                    filterContext.Result = jsonDataResult;
                }
                else
                {
                    GetLoginRedirect(filterContext);
                }
            }
            else if (EnableAuthorization)
            {
                IAuthorize authorize = filterContext.Controller as IAuthorize;
                if (authorize != null)
                {
                    Microsoft.AspNetCore.Http.HttpRequest request = filterContext.HttpContext.Request;
                    string text = request.Query.TryGetValue("mallID");
                    string text2 = request.Query.TryGetValue("groupID");
                    string shopIDQs = request.Query.TryGetValue("shopID");
                    if (IsAjax)
                    {
                        IdentityContext paramFromBody = GetParamFromBody(request);
                        if (paramFromBody != null)
                        {
                            text = paramFromBody.MallID.ToString();
                            text2 = paramFromBody.GroupID.ToString();
                            shopIDQs = paramFromBody.ShopID.ToString();
                        }
                    }

                    if (!string.IsNullOrEmpty(text))
                    {
                        long result = 0L;
                        if (long.TryParse(text, out result))
                        {
                            SelMallID = result;
                        }
                    }

                    bool isJudge = true;
                    bool isJudgeMall = true;
                    bool hasIgnoreCheckMallAttribute = filterContext.ActionDescriptor.EndpointMetadata.Any(em => em is IgnoreCheckMallAttribute);
                    hasIgnoreCheckMallAttribute = filterContext.HttpContext.Items.ContainsKey(typeof(IgnoreCheckMallAttribute));
                    if (hasIgnoreCheckMallAttribute || shopIDQs == WebConfig.VirtulShopID.ToString())
                    {
                        isJudge = false;
                        isJudgeMall = false;
                    }
                    long.TryParse(shopIDQs, out long shopId);
                    if (shopId >= WebConfig.VirtulShopID)
                    {
                        shopIDQs = "";
                    }

                    if (!string.IsNullOrWhiteSpace(text2))
                    {
                        long result2 = 0L;
                        long.TryParse(text2, out result2);
                        if (result2 > 0)
                        {
                            isJudge = false;
                            isJudgeMall = false;
                        }
                    }

                    Authorizer.Init(authorize, text2, text, shopIDQs, GetErrorRedirect, filterContext, RedirectMallErrorAction, RedirectShopErrorAction, RedirectMallMaintenanceAction, isJudge, isJudgeMall, GetLoginRedirect);
                }
            }

            base.OnActionExecuting(filterContext);
        }

        //
        // 摘要:
        //     跳转到登录
        //
        // 参数:
        //   filterContext:
        private void GetLoginRedirect(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = 320,
                    Message = "请先登录MP后台"
                };
            }

            string text = null;
            text = ((!string.IsNullOrWhiteSpace(CallbackUrl)) ? CallbackUrl : (CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value!.Substring(1)));
            Dictionary<string, string> data = new Dictionary<string, string> {
            {
                "callbackUrl",
                HttpUtility.UrlEncode(text)
            } };
            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Mc.MPUserIdentity.AuthService.Client.Common.AddUrlParams(LoginUrl, data));
        }

        //
        // 摘要:
        //     跳转到错误页面
        //
        // 参数:
        //   filterContext:
        private void GetErrorRedirect(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = 320,
                    Message = "对不起，用户已失效或该页面您无权限访问"
                };
                return;
            }

            string text = null;
            text = ((!string.IsNullOrWhiteSpace(CallbackUrl)) ? CallbackUrl : (CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value!.Substring(1)));
            string originUrl = LoginUrl;
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                originUrl = ErrorUrl;
            }
            else if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp-t.mallcoo.cn/Home/PermissionError";
            }
            else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp-p.mallcoo.cn/Home/PermissionError";
            }
            else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp.mallcoo.cn/Home/PermissionError";
            }

            Dictionary<string, string> data = new Dictionary<string, string> {
            {
                "callbackUrl",
                HttpUtility.UrlEncode(text)
            } };
            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Mc.MPUserIdentity.AuthService.Client.Common.AddUrlParams(originUrl, data));
        }

        //
        // 摘要:
        //     跳转到错误页面【商场无效】
        //
        // 参数:
        //   filterContext:
        private void RedirectMallErrorAction(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = 101,
                    Message = "您的系统已被冻结,请立即联系您的客户经理"
                };
                return;
            }

            string text = null;
            text = ((!string.IsNullOrWhiteSpace(CallbackUrl)) ? CallbackUrl : (CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value!.Substring(1)));
            string originUrl = LoginUrl;
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                originUrl = ErrorUrl;
            }
            else if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp-t.mallcoo.cn/Home/MallError";
            }
            else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp-p.mallcoo.cn/Home/MallError";
            }
            else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp.mallcoo.cn/Home/MallError";
            }

            Dictionary<string, string> data = new Dictionary<string, string> {
            {
                "callbackUrl",
                HttpUtility.UrlEncode(text)
            } };
            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Mc.MPUserIdentity.AuthService.Client.Common.AddUrlParams(originUrl, data));
        }

        //
        // 摘要:
        //     商家无效
        //
        // 参数:
        //   filterContext:
        private void RedirectShopErrorAction(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = 102,
                    Message = "您的系统已被冻结,请立即联系您的客户经理"
                };
                return;
            }

            string text = null;
            text = ((!string.IsNullOrWhiteSpace(CallbackUrl)) ? CallbackUrl : (CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value!.Substring(1)));
            string originUrl = LoginUrl;
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                originUrl = ErrorUrl;
            }
            else if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp-t.mallcoo.cn/Home/ShopError";
            }
            else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp-p.mallcoo.cn/Home/ShopError";
            }
            else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
            {
                originUrl = "http://pmsn.mp.mallcoo.cn/Home/ShopError";
            }

            Dictionary<string, string> data = new Dictionary<string, string> {
            {
                "callbackUrl",
                HttpUtility.UrlEncode(text)
            } };
            ((ActionExecutingContext)filterContext).Result = new RedirectResult(Mc.MPUserIdentity.AuthService.Client.Common.AddUrlParams(originUrl, data));
        }

        //
        // 摘要:
        //     维保信息
        //
        // 参数:
        //   filterContext:
        private void RedirectMallMaintenanceAction(object filterContext)
        {
            if (IsAjax)
            {
                ((ActionExecutingContext)filterContext).Result = new JsonDataResult
                {
                    Code = 100,
                    Message = "您的商场维保已过期,请立即联系您的客户经理"
                };
                return;
            }

            if (string.IsNullOrWhiteSpace(CallbackUrl))
            {
                _ = CurrentDomain + ((ActionExecutingContext)filterContext).HttpContext.Request.Path.Value!.Substring(1);
            }
            else
            {
                _ = CallbackUrl;
            }

            string url = LoginUrl;
            if (!string.IsNullOrEmpty(ErrorUrl))
            {
                url = ErrorUrl;
            }
            else if (LoginUrl.ToLower().IndexOf("-t.mallcoo.cn") > 0)
            {
                url = "http://mp-t.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
            }
            else if (LoginUrl.ToLower().IndexOf("-p.mallcoo.cn") > 0)
            {
                url = "http://mp-p.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
            }
            else if (LoginUrl.ToLower().IndexOf(".mallcoo.cn") > 0)
            {
                url = "http://mp.mallcoo.cn/Mall/MallTips?mallID=" + SelMallID;
            }

            new Dictionary<string, string>();
            ((ActionExecutingContext)filterContext).Result = new RedirectResult(url);
        }

        //
        // 摘要:
        //     取body参数
        //
        // 参数:
        //   request:
        private IdentityContext GetParamFromBody(Microsoft.AspNetCore.Http.HttpRequest request)
        {
            try
            {
                string value = string.Empty;
                BufferingHelper.EnableRewind(request, 30720, (long?)null);
                request.Body.Position = 0L;
                using (StreamReader streamReader = new StreamReader(request.Body, leaveOpen: true))
                {
                    value = streamReader.ReadToEnd();
                }

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return JsonConvert.DeserializeObject<IdentityContext>(value);
                }

                return null;
            }
            catch
            {
                return null;
            }
        }


    }

    public static class BufferingHelper
    {


        internal const int DefaultBufferThreshold = 1024 * 30;

        public static HttpRequest EnableRewind(this HttpRequest request, int bufferThreshold = DefaultBufferThreshold, long? bufferLimit = null)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var body = request.Body;
            if (!body.CanSeek)
            {
                var fileStream = new FileBufferingReadStream(body, bufferThreshold, bufferLimit, AspNetCoreTempDirectory.TempDirectoryFactory);
                request.Body = fileStream;
                request.HttpContext.Response.RegisterForDispose(fileStream);
            }
            return request;
        }
    }

    public class AspNetCoreTempDirectory
    {
        private static string? _tempDirectory;

        public static string TempDirectory
        {
            get
            {
                if (_tempDirectory == null)
                {
                    // Look for folders in the following order.
                    var temp = Environment.GetEnvironmentVariable("ASPNETCORE_TEMP") ?? // ASPNETCORE_TEMP - User set temporary location.
                               Path.GetTempPath();                                      // Fall back.

                    if (!Directory.Exists(temp))
                    {
                        throw new DirectoryNotFoundException(temp);
                    }

                    _tempDirectory = temp;
                }

                return _tempDirectory;
            }
        }

        public static Func<string> TempDirectoryFactory => () => TempDirectory;
    }
}
