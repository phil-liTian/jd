using Mallcoo.Core.Util;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Business.OAuth;
using Mc.MPUserIdentity.Entity;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Core;
using Mc.Shared.Tools.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Controllers
{
    /// <summary>
    /// 授权
    /// </summary>
    public class AuthorizeController : BaseController
    {
        #region 初始化

        /// <summary>
        /// Web应用实体
        /// </summary>
        public WebApplication webApplication;

        #endregion

        #region 首页

        /// <summary>
        /// 首页
        /// </summary>
        /// <param name="AppId">AppId</param>
        /// <param name="CallbackUrl">重定向地址</param>
        /// <returns></returns>
        public ActionResult Index(string AppId, string CallbackUrl)
        {
            //判断AppID和重定向url是否有值
            if (string.IsNullOrWhiteSpace(AppId) || string.IsNullOrWhiteSpace(CallbackUrl))
            {
                SetIndexViewBag(false, "-1");
                return View();
            }

            //通过AppId查询Web应用信息
            webApplication = new WebApplicationBiz().GetByAppId(AppId);

            //判断AppId和重定向地址的域是否正确
            if (webApplication.ID > 0 && Tools.IsVerificationScope(CallbackUrl, webApplication.ScopeList))
            {
                #region 判断用户以前是否登录过

                if (Request.Cookies[WebConfig.AuthorizeLoginCookieName] != null)
                {
                    #region 登录过

                    TemporaryTicketBiz ttb = new TemporaryTicketBiz();
                    //通过用户ID和应用ID获取票据信息
                    OAuthTempTicket tt = ttb.GetTicket(long.Parse(Request.Cookies[WebConfig.AuthorizeLoginCookieName].Value), webApplication.ID);
                    //判断是否存在临时票据
                    if (tt != null)
                    {
                        //跳过登录直接进入授权
                        SetIndexViewBag(true, CallbackUrl);
                        return View();
                    }
                    else
                    {
                        //进入登录
                        SetIndexViewBag(false, CallbackUrl);
                        return View();
                    }

                    #endregion
                }
                else
                {
                    #region 未登录

                    //进入登录
                    SetIndexViewBag(false, CallbackUrl);
                    return View();

                    #endregion
                }

                #endregion
            }
            else
            {
                #region AppID错误进入Error

                SetIndexViewBag(false, "-1");
                return View();

                #endregion
            }
        }

        #region 设置Index页面返回数据

        /// <summary>
        /// 设置Index页面返回数据
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="CallbackUrl"></param>
        private void SetIndexViewBag(bool isSuccess, string CallbackUrl)
        {
            if (isSuccess)
            {
                ViewBag.IsLogin = true;
                ViewBag.CallbackUrl = CallbackUrl;
            }
            else
            {
                ViewBag.IsLogin = false;
                ViewBag.CallbackUrl = CallbackUrl;
            }
        }

        #endregion

        #endregion

        #region 授权登录

        /// <summary>
        /// 授权登录
        /// </summary>
        /// <param name="AppId">AppId</param>
        /// <param name="LoginId">登录ID</param>
        /// <param name="LoginPwd">登录密码</param>
        /// <param name="CallbackUrl">重定向地址</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AuthorizeLogin(string AppId, string LoginId, string LoginPwd, string CallbackUrl)
        {
            //通过AppId查询Web应用信息
            webApplication = new WebApplicationBiz().GetByAppId(AppId);
            //判断AppId是否正确
            if (webApplication.ID <= 0 || !Tools.IsVerificationScope(CallbackUrl, webApplication.ScopeList))
            {
                return Json(new { success = false, err = "非法操作" });
            }

            UserBiz userBiz = new UserBiz();
            CMSUser user = userBiz.GetMPUserByNameAPWord(LoginId, Common.StrToMd5(LoginPwd));

            if (user != null)//判断用户是否存在
            {
                if (user.Status == 1)
                {
                    HttpCookie cookie = new HttpCookie(WebConfig.AuthorizeLoginCookieName);
                    cookie.Value = user.ID.ToString();
                    cookie.Expires = DateTime.Now.AddDays(1);
                    cookie.HttpOnly = false;
                    Response.AppendCookie(cookie);//确定写入cookie中

                    //创建第三方授权登录Ticket
                    OAuthTempTicket tt = CreateTicket(user);
                    //组装重定向地址
                    CallbackUrl = CallbackUrl.IndexOf('?') > 0 ? (CallbackUrl + "&Ticket=" + tt.Ticket) : (CallbackUrl + "?Ticket=" + tt.Ticket);

                    if (user.UpdateTime != null)
                    {
                        user.LastLoginIP = Common.GetIP();
                        user.LoginCount += 1;
                        user.LastLoginTime = DateTime.Now;
                        userBiz.ModifyMpUser(user);

                        return Json(new { success = true, err = "", CallbackUrl = CallbackUrl });
                    }
                    else
                    {
                        return Json(new { success = true, err = "", CallbackUrl = CallbackUrl });
                    }
                }
                else if (user.Status == 0)
                {
                    //用户被禁用
                    return Json(new { success = false, err = "该用户暂未启用,请联系管理员" });
                }
                else if (user.Status == -1)
                {
                    //用户被删除
                    return Json(new { success = false, err = "该用户已被禁用,请联系管理员" });
                }
            }

            return Json(new { success = false, err = "用户名密码错误，请重新输入" });
        }

        #endregion

        #region 授权

        /// <summary>
        /// 授权
        /// </summary>
        /// <param name="AppId">AppId</param>
        /// <param name="CallbackUrl">重定向地址</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Authorize(string AppId, string CallbackUrl)
        {
            //通过AppId查询Web应用信息
            webApplication = new WebApplicationBiz().GetByAppId(AppId);

            //判断AppId是否正确
            if (webApplication.ID <= 0 || !Tools.IsVerificationScope(CallbackUrl, webApplication.ScopeList) || Request.Cookies[WebConfig.AuthorizeLoginCookieName] == null)
            {
                return Json(new { success = false, err = "非法操作", isLogin = false });
            }
            //获取用户实体
            var User = new UserBiz().GetMPUser(long.Parse(Request.Cookies[WebConfig.AuthorizeLoginCookieName].Value));
            if (User == null)
            {
                return Json(new { success = false, err = "非法操作", isLogin = false });
            }
            TemporaryTicketBiz ttb = new TemporaryTicketBiz();
            //通过用户ID和应用ID获取票据信息
            OAuthTempTicket tt = ttb.GetTicket(User.ID, webApplication.ID);
            //判断票据是否存在
            if (tt == null)
            {
                return Json(new { success = true, err = "非法操作", isLogin = false });
            }
            //判断Ticket是否已经失效
            if ((DateTime.Now - tt.UpdateTime).Minutes > WebConfig.TicketFailTime)
            {
                //重建Ticket
                tt.Ticket = ttb.Rebuilding(tt.Ticket);
            }
            else
            {
                ttb.Refresh(tt.Ticket);
            }
            //组装重定向地址
            CallbackUrl = CallbackUrl.IndexOf('?') > 0 ? (CallbackUrl + "&Ticket=" + tt.Ticket) : (CallbackUrl + "?Ticket=" + tt.Ticket);

            return Json(new { success = true, err = "授权成功", isLogin = true, CallbackUrl = CallbackUrl });
        }

        #endregion

        #region 创建第三方授权登录Ticket

        /// <summary>
        /// 创建第三方授权登录Ticket
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private OAuthTempTicket CreateTicket(CMSUser user)
        {
            OpenUserBiz ouz = new OpenUserBiz();
            //通过用户ID和应用ID查询OpenID
            OpenUser ou = ouz.Get(user.ID, webApplication.ID);
            //判断OpenID是否存在
            if (ou == null)
            {
                //不存在创建
                ou = ouz.Add(new OpenUser() { OpenId = Guid.NewGuid().ToString("N"), UserID = user.ID, WebApplicationID = webApplication.ID });
            }
            //生成第三方授权登录Ticket
            OAuthTempTicket tt = new OAuthTempTicket();
            tt.Ticket = Guid.NewGuid().ToString("N");
            tt.UserID = user.ID;
            tt.WebApplicationID = webApplication.ID;
            //新增第三方授权登录Ticket
            return new TemporaryTicketBiz().Add(tt);
        }

        #endregion
    }
}