using Mc.MPUserIdentity.Business.OAuth;
using Mc.OpenPlatform.Business.LappUser;
using Mc.OpenPlatform.Code;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.LappUser;
using Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Core;
using Mc.Shared.Tools.String;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Controllers
{
    /// <summary>
    /// 授权登录
    /// </summary>
    public class AuthorizeController : BaseController
    {
        /// <summary>
        /// 获取Ticket
        /// </summary>
        /// <param name="appid">应用ID</param>
        /// <param name="callbackUrl">回调地址</param>
        /// <param name="mid">商场ID</param>
        /// <returns></returns>
        public async Task<ActionResult> GetTicket(string appid, string callbackUrl, long mid)
        {
            //来源网站网址 Request.UrlReferrer.AbsoluteUri

            //通过AppId获取应用信息
            WebApplication wa = new WebApplicationBiz().GetByAppId(appid, 2);

            //判断是否传入正确的参数
            if (wa == null || string.IsNullOrWhiteSpace(callbackUrl) || mid <= 0)
            {
                return Redirect(ParameterErrorUrl + OAuthCodeEnum.ParameterError.Description());
            }

            //验证回调地址是否在正确的作用域中
            //if (!Mc.Shared.Tools.Network.Tools.IsVerificationScope(callbackUrl, wa.ScopeList))
            //{
            //    return Redirect(ParameterErrorUrl + OAuthCodeEnum.ScopeError.Description());
            //}

            //判断用户是否已经登录
            if (string.IsNullOrEmpty(Token_Lapp) || MallID != mid)
            {
                //清除Cookie
                RemoveCookie();
                //未登录，跳转到轻应用进行登录
                return Redirect(GetLappLoginUrl(mid, GetLappLoginCallbackUrl(appid, callbackUrl, mid)));
            }

            var tmp = Token_Lapp.Split(',');
            long projectType = 0;
            if (tmp.Length > 1)
            {
                projectType = Convert.ToInt64(tmp[1]);
            }

            var res = new Raven.Rpc.IContractModel.ResponseModel<long, int>();
            try
            {
                res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByToken(tmp[0], projectType);
            }
            catch (Exception ex)
            {
                return Redirect("~/ParameterError.html?errormsg=用户ID获取失败");
            }

            if (res.Data < 1)
            {
                //发现Cookie中的Token是错误的，则清空Cookie并跳转到Lapp重新登录
                //清除Cookie
                RemoveCookie();
                //未登录，跳转到轻应用进行登录
                return Redirect(GetLappLoginUrl(mid, GetLappLoginCallbackUrl(appid, callbackUrl, mid)));
            }

            //通过用户ID获取用户信息
            User user = new UserBiz().GetById(res.Data);
            if (user == null)
            {
                //发现用户信息不存在，则清空Cookie并跳转到Lapp重新登录
                //清除Cookie
                RemoveCookie();
                //未登录，跳转到轻应用进行登录
                return Redirect(GetLappLoginUrl(mid, GetLappLoginCallbackUrl(appid, callbackUrl, mid)));
            }

            OpenUserBiz ouz = new OpenUserBiz();
            //通过用户ID和应用ID查询OpenID
            OpenUser ou = ouz.Get(user.ID, wa.ID);
            //判断OpenID是否存在
            if (ou == null)
            {
                //不存在创建
                ou = ouz.Add(new OpenUser() { OpenId = WebConfig.GetTokenOrTicket(), UserID = user.ID, WebApplicationID = wa.ID });
            }

            //生成第三方授权登录Ticket
            OAuthTempTicket tt = new OAuthTempTicket();
            tt.Ticket = WebConfig.GetTokenOrTicket();
            tt.UserID = user.ID;
            tt.WebApplicationID = wa.ID;
            tt.SiteID = 2;
            //新增第三方授权登录Ticket
            tt = new TemporaryTicketBiz().Add(tt);
            var url = string.Format("{0}{1}Ticket={2}", callbackUrl, (callbackUrl.IndexOf('?') > 0 ? "&" : "?"), EncryptAndDecryption.DesEncrypt2(tt.Ticket, wa.PrivateKey));
            return Redirect(url);
        }
    }
}