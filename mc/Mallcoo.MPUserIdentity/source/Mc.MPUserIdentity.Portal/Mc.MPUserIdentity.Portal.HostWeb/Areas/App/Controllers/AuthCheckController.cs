using Mc.ClientUser.Service.ContractModel;
using Mc.MPUserIdentity.AuthEntity;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel.AppAuth;
using Mc.MPUserIdentity.ContractModel.AppAuth.Request;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Portal.HostWeb.Util;
using Mc.MPUserIdentity.Redis;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Security;

namespace Mc.MPUserIdentity.Portal.HostWeb.Areas.App
{
    [TracingLog]
    public class AuthCheckController : Controller
    {
        static UserBiz userBiz = new UserBiz();
        static AuthTokenBiz authTokenBiz = new AuthTokenBiz();
        static TempAuthTicketBiz tempAuthTicketBiz = new TempAuthTicketBiz();
        static LoginLogBiz logBiz = new LoginLogBiz();
        static MpUserLoginRedis redis = new MpUserLoginRedis();

        #region 获取短信验证码
        /// <summary>
        /// 获取短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<JsonResult> GetCode(SendSMSCodeRequest request)
        {
            //验证参数
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile))
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.ParameterError,
                    Message = CodeEnum.ParamsError.GetDescription()
                });
            }
            if (!IsMobile(request.Mobile))
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.UserPhoneIsError,
                    Message = CodeEnum.UserPhoneIsError.GetDescription()
                });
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
                return Json(new APIResponse
                {
                    Code = CodeEnum.UserPhoneNotMatch,
                    Message = CodeEnum.UserPhoneNotMatch.GetDescription()
                });
            }
            #endregion

            if (redis.IsLimitPhoneCode(request.Mobile))
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = "验证码获取次数过多,请十五分钟后重新尝试"
                });
            }

            var res = await ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(request);

            redis.SetPhoneCodeCount(request.Mobile);

            if (res.Code == 1)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Success
                });
            }
            else
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = res.Message
                });
            }

        }
        #endregion

        #region 验证短信验证码

        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JsonResult> CheckCodeForLogin(CheckCodeRequest request)
        {
            //验证参数
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode))
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.ParameterError,
                    Message = CodeEnum.ParamsError.GetDescription()
                });
            }
            if (!IsMobile(request.Mobile))
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.UserPhoneIsError,
                    Message = CodeEnum.UserPhoneIsError.GetDescription()
                });
            }

            #region 取loginparam参数
            var userName = string.Empty;
            var passWord = string.Empty;
            bool isPersistent = false;
            uint persistentDays = 0;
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
            #endregion

            if (!string.IsNullOrWhiteSpace(userRealMobile) && request.Mobile != userRealMobile)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.UserPhoneNotMatch,
                    Message = CodeEnum.UserPhoneNotMatch.GetDescription()
                });
            }

            //验证短信验证码
            var smsRequest = new VerSMSCodeRequest
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                VCode = request.VCode,
                SMSType = ClientUser.Enum.SMSType.Login,
                Scene = Mall.Enum.MobileType.Login
            };
            var resCode = await ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(smsRequest);
            if (resCode.Code != (int)CodeEnum.Success)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = resCode.Message
                });
            }
            //验证成功清除redis缓存
            else
            {
                redis.ClearPhoneCodeCount(request.Mobile);
            }
            //是二次认证的逻辑手机验证成功之后加cookie
            CMSUser user = userBiz.LoginUser(userName, passWord);
            if (user != null && !request.IsFirstLogin)
            {
                WriteCookie(isPersistent: isPersistent, persistentDays: persistentDays, currentUser: user);
            }
            //用户原手机号如果为空，把本次验证的手机号作为用户的绑定手机号
            if (string.IsNullOrWhiteSpace(user.Mobile))
            {
                userBiz.ModifyMobile(user.ID, request.Mobile);
            }
            return Json(new APIResponse
            {
                Code = CodeEnum.Success,
            });
        }

        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JsonResult> CheckCodeForUpdate(CheckCodeRequest request)
        {
            //验证参数
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Mobile) || string.IsNullOrWhiteSpace(request.VCode))
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.ParameterError,
                    Message = CodeEnum.ParamsError.GetDescription()
                });
            }
            if (!IsMobile(request.Mobile))
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.UserPhoneIsError,
                    Message = CodeEnum.UserPhoneIsError.GetDescription()
                });
            }

            //验证短信验证码
            var smsRequest = new VerSMSCodeRequest
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                VCode = request.VCode,
                SMSType = ClientUser.Enum.SMSType.BindMobile,
                Scene = Mall.Enum.MobileType.UpdatePhone
            };
            var resCode = await ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(smsRequest);
            if (resCode.Code != (int)CodeEnum.Success)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = resCode.Message
                });
            }
            //验证成功清除redis缓存
            else
            {
                redis.ClearPhoneCodeCount(request.Mobile);
            }
            return Json(new APIResponse
            {
                Code = CodeEnum.Success,
            });
        }

        #endregion

        public async Task<JsonResult> CheckLogin()
        {
            var isLogin = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.IsLogin();
            return Json(new { success = true, code = 1, message = string.Empty });
        }

        public async Task<JsonResult> CheckPermission(string permissionName, int? siteID = 0)
        {
            var isLogin = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.IsLogin();
            return Json(new { success = true, code = 1, message = string.Empty });
        }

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

        private static bool IsMobile(string mobile)
        {
            String mobilePattern = @"^[1-9][0-9]{10}$";
            Regex regex = new Regex(mobilePattern, RegexOptions.IgnoreCase);

            return (regex.Match(mobile).Success);
        }
    }
}