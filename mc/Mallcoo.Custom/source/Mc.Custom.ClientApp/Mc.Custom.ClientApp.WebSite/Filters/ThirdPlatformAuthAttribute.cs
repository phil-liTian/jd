using System;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Clients;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.Util;
using Raven.AspNet.MvcExtensions;

namespace Mc.Custom.ClientApp.WebSite.Filters
{
    //
    // 摘要:
    //     三方平台授权
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ThirdPlatformAuthAttribute : ActionFilterAttribute
    {
        //
        // 摘要:
        //     阿里环境中 是否不需要登录
        public bool IsNotLoginForAli { get; set; }

        //
        // 摘要:
        //     阿里环境中 未打开口碑联名卡开关时 是否需要登录
        public bool IsLoginForNoAliJointCardSwitchForAli { get; set; }

        // 是否需要用户登录
        public bool IsNeedToken { get; set; }

        //
        // 摘要:
        //     构造函数
        public ThirdPlatformAuthAttribute(int order = 10, 
            bool isNotLoginForAli = true, 
            bool isLoginForNoAliJointCardSwitchForAli = true,
            bool isNeedToken = false)
        {
            IsNotLoginForAli = isNotLoginForAli;
            IsLoginForNoAliJointCardSwitchForAli = isLoginForNoAliJointCardSwitchForAli;
            IsNeedToken = isNeedToken;
            base.Order = order;
        }

        //
        // 参数:
        //   filterContext:
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HasMarkerAttribute<NotThirdPlatformAuthIDAttribute>())
            {
                return;
            }

            HttpRequestBase request = filterContext.HttpContext.Request;
            long mallID = HttpContextData.MallID;
            string cookie = SiteCommon.GetCookie("_wx_authid");
            string cookie2 = SiteCommon.GetCookie("_token");
            if (filterContext.HttpContext.Request.IsFromWeiXin() && Mc.Util.Version.IsSPMall(mallID))
            {
                if (string.IsNullOrWhiteSpace(cookie) || (IsNeedToken && string.IsNullOrWhiteSpace(cookie2)))
                {
                    string acceptWeiXinOpenIDUrl = SiteCommon.GetAcceptWeiXinOpenIDUrl(mallID);
                    filterContext.Result = new RedirectResult(acceptWeiXinOpenIDUrl);
                }
            }
            else if (filterContext.HttpContext.Request.IsFromAli() && Mc.Util.Version.IsSPMall(mallID))
            {
                if (!IsNotLoginForAli && string.IsNullOrWhiteSpace(cookie2))
                {
                    GetMallConfigResponse mallConfig = HomeApiClient.GetInstance.GetMallConfig(mallID);
                    if (mallConfig.Code == 1 && mallConfig.Data != null && mallConfig.Data.CRMSNSTypeList != null && mallConfig.Data.CRMSNSTypeList.Contains(SNSType.AliPay))
                    {
                        filterContext.Result = new RedirectResult(SiteCommon.GetAcceptWeiXinOpenIDUrl(mallID));
                    }
                    else if (IsLoginForNoAliJointCardSwitchForAli)
                    {
                        filterContext.Result = new RedirectResult(SiteCommon.GetLoginUrl(mallID) + HttpUtility.UrlEncode(request.GetAbsoluteUri()));
                    }
                }
            }
            else if (filterContext.HttpContext.Request.IsFromCmb() && Mc.Util.Version.IsSPMall(mallID))
            {
                string cookie3 = SiteCommon.GetCookie("_cmb_userid");
                if (string.IsNullOrWhiteSpace(cookie3))
                {
                }
            }
        }
    }
}
