using System.Web;
using Mc.ClientUser.WebAPP.Lib;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OpenServiceCode = Mc.OPService.Code;

namespace Mc.ClientUser.WebAPP.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class GetMPOpenIDAttribute : ActionFilterAttribute
    {
        public bool IsGotoUserCenterOnUserIsNotExists { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetMPOpenIDAttribute(bool isGotoUserCenterOnUserIsNotExists)
           : base()
        {
            IsGotoUserCenterOnUserIsNotExists = isGotoUserCenterOnUserIsNotExists;
            Order = 20;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetMPOpenIDAttribute()
            : this(true)
        {
            Order = 20;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //如果被标记了NotGetMPOpenIDAttribute
            if (filterContext.HasMarkerAttribute<NotGetMPOpenIDAttribute>())
            {
                return;
            }

            //如果被标记了OnlyGetMPOpenIDAttribute
            if (filterContext.HasMarkerAttribute<OnlyGetMPOpenIDAttribute>())
            {
                return;
            }

            if (filterContext.Filters?.Count(x => x.GetType() == typeof(GetMPOpenIDAttribute)) > 1 && IsGotoUserCenterOnUserIsNotExists)
            {
                return;
            }

            var business = filterContext.HttpContext.RequestServices.GetRequiredService<Business>();
            long mallID = HttpContextData.MallID;
            var request = filterContext.HttpContext.Request;
            var curDomain = SiteCommon.GetCurrentDomain(request);
            var controller = filterContext.Controller as Controllers.BaseController;

            if (!request.IsFromWeiXin())//微信
            {
                return;
            }

            string token = HttpContextData.Token;
            string oid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            string oidHCD = HttpContextData.OpenID;
            if (string.IsNullOrWhiteSpace(oid) || string.IsNullOrWhiteSpace(oidHCD) || string.IsNullOrWhiteSpace(token))
            {
                //微信自动创建用户
                if (!string.IsNullOrWhiteSpace(request.GetValue("code")))
                {
                    var mpToken = CommonBusiness.GetUserToken(mallID, request.GetValue("code"));
                    if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
                    {
                        //# TODO 死循环
                        if (IsGotoUserCenterOnUserIsNotExists)
                        {
                            //filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/Center");
                            filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/AcceptToken");
                        }
                        return;
                    }
                    oid = mpToken.Data.openid;
                    var unionid = mpToken.Data.unionid;

                    //根据oid获取用户信息，并将用户 oid 保存到cookie中
                    SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, oid, BasicWebConfig.CookieCommonDomain);
                    HttpContextData.OpenID = oid;
                }
                else
                {
                    //此处回调地址必须与公帐平台内OAuth2.0网页授权的地址相同，否则会失败
                    var url = string.Format(CurrentSiteCommon.WeiXinGetCodeOpenIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
                    filterContext.Result = new RedirectResult(url);
                    return;
                }
            }
            controller.OpenID = oid;

            //微信中首次登录// && isWXCreatUser
            if (string.IsNullOrWhiteSpace(token))
            {
                var user = CommonBusiness.LoginWX(mallID, oid);

                if (user.Code == 1 && user.Data != null)
                {
                    var t = user.Data.Token + "," + user.Data.ProjectType;
                    HttpContextData.Token = t;
                    //存usertoken
                    SiteCommon.SetCookie(SiteCommon.Cookie_TokenName, t, BasicWebConfig.CookieCommonDomain);
                    SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, "mobile=" + user.Data.Mobile, BasicWebConfig.CookieCommonDomain);
                    SiteCommon.SetCookie(SiteCommon.Cookie_UID, user.Data.UID.ToString(), BasicWebConfig.CookieCommonDomain);
                }
                else if (IsGotoUserCenterOnUserIsNotExists)
                {
                    var reqUrl = HttpUtility.UrlDecode(request.GetValue("RedirectUrl"));
                    if (string.IsNullOrWhiteSpace(reqUrl))
                    {
                        reqUrl = curDomain + HttpContextData.MallID + "/AcceptToken?redirectUrl=" + HttpUtility.UrlEncode(curDomain + request.GetEncodedPathAndQuery());
                        var skipLogin = request.GetValue("__sl");
                        if (!string.IsNullOrWhiteSpace(skipLogin) && skipLogin == "1")
                        {
                            reqUrl += "&__sl=" + skipLogin;
                        }
                        //reqUrl = curDomain + HttpContextData.MallID + "/center";
                    }
                    filterContext.Result = new RedirectResult(reqUrl);
                    //filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/center");
                    //filterContext.Result = new RedirectResult(curDomain+HttpContextData.MallID+"/Login?RedirectUrl="+HttpUtility.UrlEncode(reqUrl));
                    //filterContext.Result = new RedirectResult(Mc.Mobile.WebSite.Util.BasicWebConfig.SiteDomain_Home + string.Format("error.html?msg={0}(code:{1})", user.Message, user.Code));
                }
            }
            else
            {
                bool isProjectConfig = HttpContextData.IsProjectConfig;
                var midCookie = SiteCommon.GetCookie(SiteCommon.Cookie_MID);
                var midCookieInt = int.TryParse(midCookie, out var midCookieIntVal) ? midCookieIntVal : 0;
                if (isProjectConfig && (mallID != midCookieInt))
                {
                    var mobile = business.GetUserInfoCookie("mobile");
                    var uid = Convert.ToInt32(SiteCommon.GetCookie(SiteCommon.Cookie_UID));
                    var user = new CommonBusiness().GroupLoginWX(mallID, oid, uid);
                }
                return;
            }

            ////自动创建用户，不打开登录注册
            //if (isWXCreatUser)
            //{
            //    //不在登录注册页创建用户
            //    if ((filterContext.ActionDescriptor.ActionName.ToLower() == "login" || filterContext.ActionDescriptor.ActionName.ToLower() == "register"))
            //    {
            //        filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/Center");
            //        return;
            //    }
            //}
            base.OnActionExecuting(filterContext);

        }

    }

    //不创建用户
    public class NotGetMPOpenIDAttribute : ActionFilterAttribute
    {
        public NotGetMPOpenIDAttribute()
            : base()
        {
            Order = 11;
        }
    }

    /// <summary>
    /// 只获取OpenID，将OpenID存入cookie中
    /// </summary>
    public class OnlyGetMPOpenIDAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public OnlyGetMPOpenIDAttribute()
            : base()
        {
            Order = 11;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            long mallID = HttpContextData.MallID;
            var request = filterContext.HttpContext.Request;
            var curDomain = SiteCommon.GetCurrentDomain(request);

            if (!request.IsFromWeiXin())//微信
            {
                return;
            }

            string oid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            //if (string.IsNullOrWhiteSpace(oid))
            string oidHCD = HttpContextData.OpenID;
            if (string.IsNullOrWhiteSpace(oid) || string.IsNullOrWhiteSpace(oidHCD))
            {
                //微信自动创建用户
                if (!string.IsNullOrWhiteSpace(request.GetValue("code")))
                {
                    var mpToken = CommonBusiness.GetUserToken(mallID, request.GetValue("code"));
                    if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
                    {
                        //# TODO 死循环
                        filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/Center");
                        return;
                    }
                    oid = mpToken.Data.openid;
                    var unionid = mpToken.Data.unionid;

                    //根据oid获取用户信息，并将用户 oid 和 token保存到cookie中
                    SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, oid, BasicWebConfig.CookieCommonDomain);
                }
                else
                {
                    //此处回调地址必须与公帐平台内OAuth2.0网页授权的地址相同，否则会失败
                    var url = string.Format(CurrentSiteCommon.WeiXinGetCodeOpenIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
                    filterContext.Result = new RedirectResult(url);
                    return;
                }
            }

            base.OnActionExecuting(filterContext);

        }
    }


    /// <summary>
    /// 获取OpenID 验证是否登录
    /// </summary>
    [Obsolete(null, true)]
    public class GetMPOpenIDAndCheckLoginAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public GetMPOpenIDAndCheckLoginAttribute()
            : base()
        {
            Order = 12;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            long mallID = HttpContextData.MallID;
            var request = filterContext.HttpContext.Request;
            var curDomain = SiteCommon.GetCurrentDomain(request);
            var controller = filterContext.Controller as Controllers.BaseController;

            if (!request.IsFromWeiXin())//微信
            {
                return;
            }

            string token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            string oid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            if (string.IsNullOrWhiteSpace(oid) || string.IsNullOrWhiteSpace(token))
            {
                //微信自动创建用户
                if (!string.IsNullOrWhiteSpace(request.GetValue("code")))
                {
                    var mpToken = CommonBusiness.GetUserToken(mallID, request.GetValue("code"));
                    if (mpToken == null || (mpToken.Code != (int)OpenServiceCode.CodeEnum.Success || mpToken.Data == null))
                    {
                        //# TODO 死循环
                        filterContext.Result = new RedirectResult(curDomain + HttpContextData.MallID + "/Center");
                        return;
                    }
                    oid = mpToken.Data.openid;
                    var unionid = mpToken.Data.unionid;

                    //根据oid获取用户信息，并将用户 oid 和 token保存到cookie中
                    SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, oid, BasicWebConfig.CookieCommonDomain);
                }
                else
                {
                    //此处回调地址必须与公帐平台内OAuth2.0网页授权的地址相同，否则会失败
                    var url = string.Format(CurrentSiteCommon.WeiXinGetCodeOpenIDUrl(), HttpUtility.UrlEncode(SiteCommon.GetAbsoluteUri(request)));
                    filterContext.Result = new RedirectResult(url);
                    return;
                }
            }

            //微信中首次登录 自动创建微信用户
            if (string.IsNullOrWhiteSpace(token))
            {
                var user = CommonBusiness.LoginWX(mallID, oid);

                if (user.Code == 1 && user.Data != null)
                {
                    var t = user.Data.Token + "," + user.Data.ProjectType;
                    HttpContextData.Token = t;
                    //存usertoken
                    SiteCommon.SetCookie(SiteCommon.Cookie_TokenName, t, BasicWebConfig.CookieCommonDomain);
                    SiteCommon.SetCookie(SiteCommon.Cookie_UserInfo, "mobile=" + user.Data.Mobile, BasicWebConfig.CookieCommonDomain);
                    SiteCommon.SetCookie(SiteCommon.Cookie_UID, user.Data.UID.ToString(), BasicWebConfig.CookieCommonDomain);
                }
            }

            base.OnActionExecuting(filterContext);

        }
    }
}