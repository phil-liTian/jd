using System;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;
using Mc.MPUserIdentity.Code;
using System.Text.RegularExpressions;
using Mc.ClientUser.Service.ContractModel;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Portal.HostWeb.Util;
using Mc.MPUserIdentity.AuthEntity;
using System.Web.Security;
using Mc.MPUserIdentity.Business;
using Mallcoo.GoogleAuthenticator;
using Mc.MPUserIdentity.Redis;

namespace Mc.MPUserIdentity.Portal.HostWeb.Controllers
{
    //登录 手机验证码验证(单商家开启手机验证参数)
    public class CheckController : BaseController
    {
        static UserBiz userBiz = new UserBiz();
        static AuthTokenBiz authTokenBiz = new AuthTokenBiz();
        static TempAuthTicketBiz tempAuthTicketBiz = new TempAuthTicketBiz();
        static LoginLogBiz logBiz = new LoginLogBiz();
        static MpUserLoginRedis redis = new MpUserLoginRedis();
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 手机验证码
        /// </summary>
        /// <returns></returns>
        public ActionResult Login()
        {
            var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
            if (parmCookie != null)
            {
                try
                {
                    var value = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
                    var parms = value.Split(',');
                    ViewBag.mallID = parms[0];
                    ViewBag.mobile = parms[1];
                }
                catch
                {
                }

            }
            return View();
        }

        #region 获取短信验证码
        /// <summary>
        /// 获取短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<JsonResult> GetCode(SendSMSCodeRequest request)
        {
            SendSMSCodeResponse res = new SendSMSCodeResponse();
            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                res.Code = (int)CodeEnum.ParamsError;
                res.Message = CodeEnum.ParamsError.GetDescription();
                return Json(new { success = false, code = res.Code, message = res.Message });
            }
            if (!IsMobile(request.Mobile))
            {
                res.Code = (int)CodeEnum.UserPhoneIsError;
                res.Message = CodeEnum.UserPhoneIsError.GetDescription();
                return Json(new { success = false, code = res.Code, message = res.Message });
            }

            #region 验证绑定手机号
            var userRealMobile = string.Empty;
            try
            {
                var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
                if (parmCookie != null)
                {

                    var value = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
                    var parms = value.Split(',');
                    userRealMobile = parms[1];
                }
            }
            catch
            {
            }
            if (!string.IsNullOrWhiteSpace(userRealMobile) && !request.Mobile.Equals(userRealMobile))
            {
                res.Code = (int)CodeEnum.UserPhoneNotMatch;
                res.Message = CodeEnum.UserPhoneNotMatch.GetDescription();
                return Json(new { success = false, code = res.Code, message = res.Message });
            }
            #endregion

            if (redis.IsLimitPhoneCode(request.Mobile))
            {
                return Json(new { success = false, message = "验证码获取次数过多,请十五分钟后重新尝试" });
            }

            res = await ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(request);

            redis.SetPhoneCodeCount(request.Mobile);

            return Json(new { success = true, code = res.Code, message = res.Message });

        }
        #endregion

        #region 验证短信验证码

        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JsonResult> CheckCode(VerSMSCodeRequest request, String userName, String passWord, bool isPersistent, uint persistentDays, bool firstLogin)
        {
            var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
            var userRealMobile = string.Empty;
            if (parmCookie != null)
            {
                try
                {
                    var value = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
                    var parms = value.Split(',');
                    userRealMobile = parms[1];
                    userName = parms[2];
                    passWord = parms[3];
                    isPersistent = Convert.ToBoolean(parms[4]);
                    persistentDays = Convert.ToUInt32(parms[5]);
                }
                catch
                {
                }

            }
            VerSMSCodeResponse result = new VerSMSCodeResponse();
            userName = HttpUtility.UrlDecode(userName);
            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode))
            {
                result.Code = (int)CodeEnum.ParamsError;
                result.Message = CodeEnum.ParamsError.GetDescription();
                return Json(new { success = false, code = result.Code, message = result.Message });
            }
            if (!IsMobile(request.Mobile))
            {
                result.Code = (int)CodeEnum.UserPhoneIsError;
                result.Message = CodeEnum.UserPhoneIsError.GetDescription();
                return Json(new { success = false, code = result.Code, message = result.Message });
            }
            if (!string.IsNullOrWhiteSpace(userRealMobile) && request.Mobile != userRealMobile)
            {
                result.Code = (int)CodeEnum.UserPhoneNotMatch;
                result.Message = CodeEnum.UserPhoneNotMatch.GetDescription();
                return Json(new { success = false, code = result.Code, message = result.Message });
            }

            //验证短信验证码
            var resCode = await ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(request);
            if (resCode.Code != (int)CodeEnum.Success)
            {
                result.Code = resCode.Code;
                result.Message = resCode.Message;
                return Json(new { success = false, code = resCode.Code, message = resCode.Message });
            }
            //验证成功清除redis缓存
            else
            {
                redis.ClearPhoneCodeCount(request.Mobile);
            }
            //手机验证成功之后加cookie
            CMSUser user = userBiz.LoginUser(userName, passWord);
            if (user != null && !firstLogin)
            {
                WriteCookie(isPersistent: isPersistent, persistentDays: persistentDays, currentUser: user);
            }
            //用户原手机号如果为空，把本次验证的手机号作为用户的绑定手机号
            if (string.IsNullOrWhiteSpace(user.Mobile))
            {
                userBiz.ModifyMobile(user.ID, request.Mobile);
            }
            return Json(new { success = true, code = resCode.Code, message = resCode.Message });

        }

        #endregion

        #region 令牌验证
        public ActionResult AuthCode()
        {
            var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
            if (parmCookie == null)
            {
                Response.Redirect("/Home/NoPermission");
            }
            if (parmCookie != null)
            {
                try
                {
                    var cookieValue = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
                    var parms = cookieValue.Split(',');
                    var userName = parms[2];
                    var userSecretKey = parms[6];
                    var issuer = string.Empty;
                    if (string.IsNullOrEmpty(userSecretKey))
                    {
                        TwoFactorAuthenticator authenticator = new TwoFactorAuthenticator();
                        var setupCode = authenticator.GenerateSetupCode(userName, issuer: issuer);
                        userSecretKey = setupCode.EncodedSecretKey;
                        ViewBag.QrCodeUrl = setupCode.QrCodeImageBase64Url;
                        ViewBag.IsBind = true;
                    }
                    ViewBag.UserName = userName;
                    ViewBag.issuer = issuer;
                    ViewBag.secretKey = userSecretKey;
                }
                catch
                {
                }
            }
            return View();
        }

        /// <summary>
        /// 验证口令(包含绑定操作)
        /// </summary>
        /// <param name="code">口令</param>
        /// <param name="secretKey">key</param>
        /// <param name="isBind">是否执行绑定操作</param>
        /// <param name="firstLogin">是否第一次登录</param>
        /// <param name="isPersistent">是否记住账号</param>
        /// <param name="persistentDays">记住时间</param>
        /// <returns></returns>
        public ActionResult ChecGooglekCode(string code, string secretKey, bool isBind, bool firstLogin)
        {
            if (string.IsNullOrEmpty(code))
            {
                return Json(new { result = false, message = "请输入6位数字验证码！" });
            }
            var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
            if (parmCookie == null)
            {
                return Json(new { result = false, message = "登录信息获取失败,请重新登录！" });
            }
            var cookieValue = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
            var parms = cookieValue.Split(',');
            var userName = parms[2];
            var password = parms[3];
            var isPersistent = parms[4].ToLower() == "true";
            var persistentDays = Convert.ToUInt32(parms[5]);
            var user = userBiz.LoginUser(userName, password);
            if (user == null)
            {
                return Json(new { success = false, message = "用户名或者密码不正确！" });
            }
            TwoFactorAuthenticator authenticator = new TwoFactorAuthenticator();
            var result = authenticator.ValidateTwoFactorPIN(secretKey, true, code);
            if (result)
            {
                //判断是否需要绑定
                if (isBind)
                {
                    if (!string.IsNullOrWhiteSpace(user.GoogleAuthSecretKey))
                    {
                        return Json(new { success = false, message = "您已绑定动态口令，如需重新绑定请联系商场管理员！" });
                    }
                    else
                    {
                        userBiz.BindSecretKey(user.ID, secretKey);
                    }
                }
                //验证成功之后写cookie
                if (user != null && !firstLogin)
                {
                    WriteCookie(isPersistent: isPersistent, persistentDays: persistentDays, currentUser: user);
                }
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, message = "输入的验证码无效！" });
            }
        }
        #endregion


        /// <summary>
        /// 把token写入Cookie
        /// </summary>
        /// <param name="isPersistent">是否记住密码</param>
        /// <param name="persistentDays">记住天数</param>
        /// <param name="currentUser">用户实体</param>
        private TempAuthTicket WriteCookie(bool isPersistent, uint persistentDays, CMSUser currentUser)
        {
            #region 修改密码成功之后写入cookie
            var authToken = authTokenBiz.GetOrUpdateByUidAndSiteId(currentUser.ID);
            TempAuthTicket tempAuth = tempAuthTicketBiz.AddOrUpdateByUidAndSiteId(currentUser.ID);
            //设置跨域
            Response.Headers.Set("P3P", "CP='IDC DSP COR ADM DEVi TAIi PSA PSD IVAi IVDi CONi HIS OUR IND CNT'");

            //customSession
            UserSession session = new UserSession();
            session.Token = authToken.Token;
            CommonBLL.SaveSessionToCookie(ControllerContext.HttpContext, session, isPersistent, persistentDays);

            //FormsAuthentication
            FormsAuthentication.SignOut();
            //设置cookie，更新最后登陆时间和总登陆次数
            FormsAuthentication.SetAuthCookie(authToken.Token, isPersistent);

            currentUser.LastLoginIP = CommonBLL.GetRealIPV2();
            currentUser.LoginCount += 1;
            currentUser.LastLoginTime = DateTime.Now;
            userBiz.ModifyMpUser(currentUser);
            #region 登录成功记录登录日志
            try
            {
                logBiz.WriteLog(currentUser);
            }
            catch
            {
                //记日志出错不能影响主逻辑
            }

            #endregion
            return tempAuth;
            #endregion
        }
        /// <summary>
        /// 验证是否是手机号
        /// </summary>
        /// <param name="mobile">手机号</param>

        public static bool IsMobile(string mobile)
        {
            String mobilePattern = @"^[1-9][0-9]{10}$";
            Regex regex = new Regex(mobilePattern, RegexOptions.IgnoreCase);

            return (regex.Match(mobile).Success);
        }
    }
}