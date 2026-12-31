using Mallcoo.Core.Util;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Business.OAuth;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.OAuthEntity;
using Mc.MPUserIdentity.OAuthService.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Mc.MPUserIdentity.OAuthService.HostWeb.Controllers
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
        /// <param name="Redirect_Uri">重定向地址</param>
        /// <returns></returns>
        public ActionResult Index(string AppId, string Redirect_Uri)
        {
            //判断AppID和重定向url是否有值
            if (string.IsNullOrWhiteSpace(AppId) || string.IsNullOrWhiteSpace(Redirect_Uri))
            {
                SetIndexViewBag(false, "-1");
                return View();
            }

            //通过AppId查询Web应用信息
            webApplication = new WebApplicationBiz().GetByAppId(AppId);

            //判断AppId和重定向地址的域是否正确
            if (webApplication.ID > 0 && IsVerificationScope(Redirect_Uri))
            {
                #region 判断用户以前是否登录过

                if (Request.Cookies[WebConfig.AuthorizeLoginCookieName] != null)
                {
                    #region 登录过

                    TemporaryTicketBiz ttb = new TemporaryTicketBiz();
                    //通过用户ID和应用ID获取票据信息
                    TemporaryTicket tt = ttb.GetByTicket(long.Parse(Request.Cookies[WebConfig.AuthorizeLoginCookieName].Value), webApplication.ID);
                    //判断是否存在临时票据
                    if (tt != null)
                    {
                        //跳过登录直接进入授权
                        SetIndexViewBag(true, Redirect_Uri);
                        return View();
                    }
                    else
                    {
                        //进入登录
                        SetIndexViewBag(false, Redirect_Uri);
                        return View();
                    }

                    #endregion
                }
                else
                {
                    #region 未登录

                    //进入登录
                    SetIndexViewBag(false, Redirect_Uri);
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
        /// <param name="Redirect_Uri"></param>
        private void SetIndexViewBag(bool isSuccess, string Redirect_Uri)
        {
            if (isSuccess)
            {
                ViewBag.IsLogin = true;
                ViewBag.Redirect_Uri = Redirect_Uri;
            }
            else
            {
                ViewBag.IsLogin = false;
                ViewBag.Redirect_Uri = Redirect_Uri;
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
        /// <param name="Redirect_Uri">重定向地址</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AuthorizeLogin(string AppId, string LoginId, string LoginPwd, string Redirect_Uri)
        {
            //通过AppId查询Web应用信息
            webApplication = new WebApplicationBiz().GetByAppId(AppId);
            //判断AppId是否正确
            if (webApplication.ID <= 0 || !IsVerificationScope(Redirect_Uri))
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
                    TemporaryTicket tt = CreateTicket(user);
                    //组装重定向地址
                    Redirect_Uri = Redirect_Uri.IndexOf('?') > 0 ? (Redirect_Uri + "&Ticket=" + tt.Ticket) : (Redirect_Uri + "?Ticket=" + tt.Ticket);

                    if (user.UpdateTime != null)
                    {
                        user.LastLoginIP = Common.GetIP();
                        user.LoginCount += 1;
                        user.LastLoginTime = DateTime.Now;
                        userBiz.ModifyMpUser(user);

                        return Json(new { success = true, err = "", Redirect_Uri = Redirect_Uri });
                    }
                    else
                    {
                        return Json(new { success = true, err = "", Redirect_Uri = Redirect_Uri });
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
        /// <param name="Redirect_Uri">重定向地址</param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Authorize(string AppId, string Redirect_Uri)
        {
            //通过AppId查询Web应用信息
            webApplication = new WebApplicationBiz().GetByAppId(AppId);
            
            //判断AppId是否正确
            if (webApplication.ID <= 0 || !IsVerificationScope(Redirect_Uri) || Request.Cookies[WebConfig.AuthorizeLoginCookieName] == null)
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
            TemporaryTicket tt = ttb.GetByTicket(User.ID,webApplication.ID);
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
                ttb.Update(tt.Ticket);
            }
            //组装重定向地址
            Redirect_Uri = Redirect_Uri.IndexOf('?') > 0 ? (Redirect_Uri + "&Ticket=" + tt.Ticket) : (Redirect_Uri + "?Ticket=" + tt.Ticket);

            return Json(new { success = true, err = "授权成功", isLogin = true, Redirect_Uri = Redirect_Uri });
        }

        #endregion

        #region 验证作用域

        /// <summary>
        /// 验证作用域
        /// </summary>
        /// <param name="Redirect_Uri"></param>
        /// <returns></returns>
        private bool IsVerificationScope(string Redirect_Uri)
        {
            bool isScope = false;
            foreach (var item in webApplication.ScopeList)
            {
                if (!Redirect_Uri.Contains("://"))
                    Redirect_Uri = "http://" + Redirect_Uri;

                if (new Uri(Redirect_Uri).Host.Contains(item))
                {
                    isScope = true;
                    break;
                }
            }

            return isScope;
        }

        #endregion

        #region 创建第三方授权登录Ticket

        /// <summary>
        /// 创建第三方授权登录Ticket
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private TemporaryTicket CreateTicket(CMSUser user)
        {
            //生成第三方授权登录Ticket
            TemporaryTicket tt = new TemporaryTicket();
            tt.Ticket = Guid.NewGuid().ToString("N");
            tt.UserID = user.ID;
            tt.WebApplicationID = webApplication.ID;
            //新增第三方授权登录Ticket
            return new TemporaryTicketBiz().Add(tt);
        }

        #endregion
    }
}