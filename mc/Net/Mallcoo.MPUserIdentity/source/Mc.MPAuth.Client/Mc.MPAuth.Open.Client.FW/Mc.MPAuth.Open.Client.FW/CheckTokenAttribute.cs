using Mc.MPAuth.Open.Client.FW.Auth;
using Mc.MPAuth.Open.Code;
using System.Configuration;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPAuth.Open.Client.FW
{
    /// <summary>
    /// 用户认证
    /// </summary>
    public class CheckTokenAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 应用AppId
        /// </summary>
        private string AppId { get; set; }
        /// <summary>
        /// 应用公钥
        /// </summary>
        private string PublicKey { get; set; }
        /// <summary>
        /// 自定义回调地址
        /// </summary>
        private string CallbackUrl { get; set; }
        /// <summary>
        /// 自定义错误地址页
        /// </summary>
        private string ErrorUrl { get; set; }
        /// <summary>
        /// 是否重新校验用户
        /// </summary>
        private bool EnableAuthorization { get; set; }

        private string EnvironmentStr { get; set; }

        private string RequestUrl { get; set; }
        /// <summary>
        /// 是否ajax请求
        /// </summary>
        private bool IsAjax { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="appid">应用AppId</param>
        /// <param name="publicKey">应用PublicKey</param>
        /// <param name="callbackUrl">自定义回调地址</param>
        /// <param name="errorUrl">自定义错误页面</param>
        /// <param name="environment">当前环境变量</param>
        /// <param name="enableAuthorization">是否重新校验用户</param>
        public CheckTokenAttribute(string appid, string publicKey, string callbackUrl, string errorUrl = "", string environment = "2", bool enableAuthorization = true)
        {
            AppId = appid;
            PublicKey = publicKey;
            CallbackUrl = callbackUrl;
            EnableAuthorization = enableAuthorization;
            ErrorUrl = errorUrl;
            EnvironmentStr = GetEnvironmentStr(environment);
        }
        /// <summary>
        /// OnActionExecuting
        /// </summary>
        /// <param name="filterContext"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            IsAjax = filterContext.HttpContext.Request.IsAjaxRequest();
            RequestUrl = filterContext.HttpContext.Request.Url.ToString();
            bool isLogin = WebSiteAuth.IsLogin();
            if (!isLogin)
            {
                if (IsAjax)
                {
                    JsonResult result = new JsonResult();
                    result.Code = (int)CodeEnum.UserTokenError;
                    result.Message = "请先登录";
                    filterContext.Result = result;
                }
                else
                {
                    RedirectLogin(filterContext);
                }
            }
            else
            {
                var authorize = filterContext.Controller as IAuthorize;
                if (EnableAuthorization && authorize != null)
                {
                    try
                    {
                        var request = filterContext.HttpContext.Request;
                        Authorizer.Init(authorize, request["mgroupID"], request["subgroupID"], request["mallID"], request["shopID"], filterContext,
                            RedirectLogin,
                            RedirectNoPermissionAction);
                    }
                    catch (System.Exception ex)
                    {
                        RedirectErrorAction(filterContext, ex.Message);
                    }
                }
            }
            base.OnActionExecuting(filterContext);
        }

        private string GetEnvironmentStr(string environment)
        {
            if (environment == "0")
            {
                return "-t";
            }
            else if (environment == "1")
            {
                return "-p";
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 跳转到授权登录地址
        /// </summary>
        /// <param name="filterContext"></param>
        /// <returns></returns>
        private void RedirectLogin(ActionExecutingContext filterContext)
        {
            var callback = HttpUtility.UrlEncode(CallbackUrl + "?callBackUrl=" + RequestUrl);
            string oauthUrl = string.Format("https://mp{0}.mallcoo.cn/a/open/mpuser/v1/oauth/baseinfo?appid={1}&publickey={2}&callbackurl={3}", EnvironmentStr, AppId, PublicKey, callback);
            filterContext.Result = new RedirectResult(oauthUrl);
        }


        /// <summary>
        /// 跳转到错误页面
        /// </summary>
        /// <param name="filterContext">请求上下文</param>
        /// <param name="messgae">异常文本</param>
        /// <returns></returns>
        private void RedirectErrorAction(ActionExecutingContext filterContext, string messgae)
        {
            var msg = "出错啦！" + messgae;
            if (IsAjax)
            {
                JsonResult result = new JsonResult();
                result.Code = (int)CodeEnum.PermissionDenied;
                result.Message = msg;
                filterContext.Result = result;
            }
            else
            {
                filterContext.Result = new RedirectResult(ErrorUrl + "?message=" + msg);
            }
        }
        /// <summary>
        /// 跳转到错误页面【无权限】
        /// </summary>
        /// <param name="filterContext"></param>
        /// <returns></returns>
        private void RedirectNoPermissionAction(ActionExecutingContext filterContext)
        {
            var msg = "您的权限不足，无法访问该页面";
            if (IsAjax)
            {
                JsonResult result = new JsonResult();
                result.Code = (int)CodeEnum.PermissionDenied;
                result.Message = msg;
                filterContext.Result = result;
            }
            else
            {
                filterContext.Result = new RedirectResult(ErrorUrl + "?message=" + msg);
            }
        }
    }
}
