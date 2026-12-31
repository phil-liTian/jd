using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.MPUserIdentity.Portal.HostWeb.Util;
using System.Web.Security;
using Mc.MPUserIdentity.AuthEntity;
using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.Enum;
using System.Text.RegularExpressions;
using Mc.ClientUser.Service.ContractModel;
using Mc.MPUserIdentity.Redis;
using System.Net;
using System.Text;

namespace Mc.MPUserIdentity.Portal.HostWeb.Controllers
{
    [RoutePrefix("~/")]
    public class HomeController : BaseController
    {
        static UserBiz userBiz = new UserBiz();
        static AuthTokenBiz authTokenBiz = new AuthTokenBiz();
        static TempAuthTicketBiz tempAuthTicketBiz = new TempAuthTicketBiz();
        static SendUserVCodeBiz sendBiz = new SendUserVCodeBiz();
        static LoginLogBiz logBiz = new LoginLogBiz();
        static AuthConfigBiz _authConfigBiz = new AuthConfigBiz();
        static MpUserLoginRedis redis = new MpUserLoginRedis();
        /// <summary>
        /// 开户信息
        /// </summary>
        private OpenUserBiz openUseBiz = new OpenUserBiz();

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <param name="isCrossDomain">是否跨域方式</param>
        /// <returns></returns>
        public ActionResult Login(string callbackUrl, bool isCrossDomain = false, uint? persistentDays = null)
        {
            persistentDays = persistentDays ?? 30;
            persistentDays = persistentDays > 90 ? 90 : persistentDays;

            string pattern = @"^(https?|ftp|file|ws)://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?$";
            //return IsMatch(pattern, str);

            if (string.IsNullOrEmpty(callbackUrl))
            {
                callbackUrl = CommonBLL.SiteDomain_MP;
            }
            // 校验URL  防xss攻击
            if (!CommonBLL.IsLegalUrl(callbackUrl))
            {
                CommonBLL.Goto500Error();
            }
            ViewBag.callbackUrl = callbackUrl;
            ViewBag.isCrossDomain = isCrossDomain.ToString().ToLower();
            ViewBag.persistentDays = persistentDays;
            return View();
        }

        /// <summary>
        /// 没有权限
        /// </summary>
        /// <returns></returns>
        public ActionResult NoPermission()
        {
            return View();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="isPersistent">是否记住密码</param>
        /// <param name="persistentDays">持久化时间</param>
        /// <param name="isCrossDomain"></param>
        /// <returns></returns>
        public JsonResult PostLogin(string userName, string password, bool isPersistent, uint? persistentDays = null, bool isCrossDomain = false)
        {
            persistentDays = persistentDays ?? 30;
            persistentDays = persistentDays > 90 ? 90 : persistentDays;
            password = password.Substring(8, 16).ToUpper();
            if (redis.IsLimitLogin(userName))
            {
                return Json(new { success = false, err = "短时间内错误次数过多，请稍后再试" });
            }

            bool success = false;//是否登录成功
            bool firstLogin = false;//是否是第一次登录
            CMSUser user = userBiz.LoginUser(userName, password);
            if (user != null)//判断用户是否存在
            {
                long mallID = 0;
                var mobile = user.Mobile;
                var IsCheckPhoneForLogin = false;
                var isCheckAuthCode = false;

                #region 单商家用户根据商场开关 开启 手机验证登录 
                //if (user.IdentityType == CMSUserType.ShopUser && user.MallIDList != null && user.MallIDList.Count > 0)
                //{
                //    mallID = user.MallIDList[0];
                //    try
                //    {
                //        var getMallConfigRequestRequest = new Mc.Mall.Service.ContractModel.GetMallConfigRequest();
                //        getMallConfigRequestRequest.MallID = mallID;
                //        var result = Mc.Mall.Client.APIClient.GetInstance.GetMallConfig(getMallConfigRequestRequest);
                //        IsCheckPhoneForLogin = result.Data.IsCheckPhoneForLogin;
                //    }
                //    catch
                //    {

                //    }
                //}
                #endregion

                #region 集团/单商场/单商家用户根据认证配置 开启对应的验证方式
                //单商家用户
                if (user.IdentityType == CMSUserType.ShopUser && user.MallIDList != null && user.MallIDList.Count > 0)
                {
                    mallID = user.MallIDList[0];
                    try
                    {
                        var authConfig = _authConfigBiz.GetByMallGroup(mallID: mallID, authOrgType: AuthOrgType.Shop);
                        if (authConfig != null && authConfig.IsAuth)
                        {
                            if (authConfig.AuthType == AuthType.Mobile)
                            {
                                IsCheckPhoneForLogin = true;
                            }
                            if (authConfig.AuthType == AuthType.GoogleAuth)
                            {
                                isCheckAuthCode = true;
                            }
                        }
                    }
                    catch
                    {

                    }
                }
                //单商场用户
                if (user.IdentityType == CMSUserType.MallUser && user.MallIDList != null && user.MallIDList.Count > 0)
                {
                    mallID = user.MallIDList[0];
                    try
                    {
                        var authConfig = _authConfigBiz.GetByMallGroup(mallID: mallID, authOrgType: AuthOrgType.Mall);
                        if (authConfig != null && authConfig.IsAuth)
                        {
                            if (authConfig.AuthType == AuthType.Mobile)
                            {
                                IsCheckPhoneForLogin = true;
                            }
                            if (authConfig.AuthType == AuthType.GoogleAuth)
                            {
                                isCheckAuthCode = true;
                            }
                        }
                    }
                    catch
                    {
                        //不影响主逻辑
                    }
                }
                //集团用户
                if (user.IdentityType == CMSUserType.MallGroupUser && user.GroupIDList != null && user.GroupIDList.Count > 0)
                {
                    mallID = user.MallIDList[0];
                    try
                    {
                        var authConfig = _authConfigBiz.GetByMallGroup(groupID: user.GroupIDList.FirstOrDefault(), authOrgType: AuthOrgType.Group);
                        if (authConfig != null && authConfig.IsAuth)
                        {
                            if (authConfig.AuthType == AuthType.Mobile)
                            {
                                IsCheckPhoneForLogin = true;
                            }
                            if (authConfig.AuthType == AuthType.GoogleAuth)
                            {
                                isCheckAuthCode = true;
                            }
                        }
                    }
                    catch
                    {
                        //不影响主逻辑
                    }
                }
                #endregion

                #region 配置用户类型默认开启手机登录验证
                try
                {
                    var checkUserType = CommonBLL.LoginCheckPhoneUserType;
                    var checkUserTypeList = new List<CMSUserType>();
                    if (!string.IsNullOrWhiteSpace(checkUserType))
                    {
                        foreach (var u in checkUserType.Split(','))
                        {
                            checkUserTypeList.Add((CMSUserType)Convert.ToInt32(u));
                        }
                    }
                    if (checkUserTypeList.Contains(user.IdentityType))
                    {
                        mallID = Convert.ToInt64(CommonBLL.DefaultMallId);
                        isCheckAuthCode = true;
                    }
                }
                catch
                {
                    //不影响主逻辑
                }

                #endregion

                if (user.Status == 1)
                {
                    var str = string.Format("{0},{1},{2},{3},{4},{5},{6}", mallID, mobile, userName, password, isPersistent, persistentDays, user.GoogleAuthSecretKey);
                    ControllerContext.HttpContext.Response.Cookies.Add(new HttpCookie(CommonBLL.LoginParmCookieName, Helper.Common.DesEncrypt(str, CommonBLL.DesKey)));
                    if (user.IsActivation != 1)
                    {


                        //单商家用户在此出不加cookie，在手机验证通过之后再加  注意:清cookie（数据库缓存）会导致，同一账号其他用户退出
                        //add  需要进行二次认证的用户在此不写cookie
                        TempAuthTicket tempAuth = new TempAuthTicket();
                        if (IsCheckPhoneForLogin || isCheckAuthCode)
                        {
                            tempAuth = tempAuthTicketBiz.AddOrUpdateByUidAndSiteId(user.ID);
                        }
                        else
                        {
                            tempAuth = WriteCookie(isPersistent: isPersistent, persistentDays: persistentDays.Value, currentUser: user);
                        }
                        #region 需判断密码是否有效

                        if (user.IdentityType == CMSUserType.ShopUser || user.IdentityType == CMSUserType.MallUser ||
                            user.IdentityType == CMSUserType.MallGroupUser)
                        {
                            AuthOrgType authOrgType = AuthOrgType.Group;
                            long groupID = 0;
                            long searchMallId = mallID;
                            if (user.IdentityType == CMSUserType.ShopUser || user.IdentityType == CMSUserType.MallUser)
                            {
                                if (user.MallIDList != null && user.MallIDList.Count > 0)
                                {
                                    searchMallId = user.MallIDList[0];
                                }
                                authOrgType = user.IdentityType == CMSUserType.ShopUser ? AuthOrgType.Shop : AuthOrgType.Mall;
                            }
                            else
                            {
                                if (user.GroupIDList != null && user.GroupIDList.Count > 0)
                                {
                                    groupID = user.GroupIDList.FirstOrDefault();
                                }
                                authOrgType = AuthOrgType.Group;
                                searchMallId = 0;
                            }
                            //根据条件查询配置信息
                            var authConfig = _authConfigBiz.GetByMallGroup(mallID: searchMallId, groupID: groupID, authOrgType: authOrgType);
                            if (authConfig != null && authConfig.IsForceModifyPassword)
                            {
                                if (!user.ModifyPasswordTime.HasValue)
                                {
                                    //跳转到修改密码页面 直接使用首次登录修改密码页面
                                    firstLogin = true;
                                    return Json(new { firstLogin = firstLogin, forceModifyPw = 1, mallID = mallID, mobile = mobile, IsCheckPhoneForLogin = IsCheckPhoneForLogin, isCheckAuthCode = isCheckAuthCode, isPersistent = isPersistent, persistentDays = persistentDays.Value, passWord = password, userName = user.Name, pwd = password, err = "" });
                                }
                                else
                                {
                                    var passwordModifyDays = (DateTime.Now - user.ModifyPasswordTime.Value).Days;
                                    if (authConfig.ModifyValidDays <= passwordModifyDays)
                                    {

                                        //跳转到修改密码页面 直接使用首次登录修改密码页面
                                        firstLogin = true;
                                        return Json(new { firstLogin = firstLogin, forceModifyPw = 1, mallID = mallID, mobile = mobile, IsCheckPhoneForLogin = IsCheckPhoneForLogin, isCheckAuthCode = isCheckAuthCode, isPersistent = isPersistent, persistentDays = persistentDays.Value, passWord = password, userName = user.Name, pwd = password, err = "" });
                                    }
                                }

                            }
                        }

                        #endregion
                        success = true;

                        //跨域
                        if (isCrossDomain)
                        {
                            return Json(new { success = success, mallID = mallID, mobile = mobile, IsCheckPhoneForLogin = IsCheckPhoneForLogin, isCheckAuthCode = isCheckAuthCode, isPersistent = isPersistent, persistentDays = persistentDays.Value, passWord = password, err = "", ticket = tempAuth.Ticket });
                        }
                        else
                        {
                            return Json(new { success = success, mallID = mallID, mobile = mobile, IsCheckPhoneForLogin = IsCheckPhoneForLogin, isCheckAuthCode = isCheckAuthCode, isPersistent = isPersistent, persistentDays = persistentDays.Value, passWord = password, err = "" });
                        }
                    }
                    else
                    {
                        //用户第一次登录系统
                        firstLogin = true;
                        return Json(new { firstLogin = firstLogin, forceModifyPw = 0, mallID = mallID, mobile = mobile, IsCheckPhoneForLogin = IsCheckPhoneForLogin, isCheckAuthCode = isCheckAuthCode, isPersistent = isPersistent, persistentDays = persistentDays.Value, passWord = password, userName = user.Name, pwd = password, err = "" });
                    }
                }
                else if (user.Status == 0)
                {
                    //用户被禁用
                    return Json(new { success = success, err = "该用户已被冻结,请联系管理员" });
                }
                else if (user.Status == -1)
                {
                    //用户被删除
                    return Json(new { success = success, err = "该用户已被删除,请联系管理员" });
                }
            }
            redis.SetLoginCount(userName);
            return Json(new { success = success, err = "密码错误，请重新输入" });
        }

        /// <summary>
        /// 首次登录修改密码页面
        /// </summary>
        /// <param name="toUrl"></param>
        /// <returns></returns
        public ActionResult PasswordChange(string callbackUrl, string userName, string titleMsg, string pwd = "", bool isPersistent = true, bool isFirst = false, bool isForceModifyPW = false)
        {
            var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
            try
            {
                var value = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
                var parms = value.Split(',');
                userName = parms[2];
                pwd = parms[3];
                isPersistent = Convert.ToBoolean(parms[4]);
            }
            catch
            {
            }
            userName = HttpUtility.UrlDecode(userName);
            if (string.IsNullOrEmpty(callbackUrl))
            {
                callbackUrl = CommonBLL.SiteDomain_MP;
            }
            // 校验URL  防xss攻击
            if (!CommonBLL.IsLegalUrl(callbackUrl))
            {
                CommonBLL.Goto500Error();
            }

            if (string.IsNullOrEmpty(titleMsg))
            {
                titleMsg = "首次登录需先修改密码";
                //if (isForceModifyPW)
                //{
                //    // 当是强制修改密码时 此登录不为第一次登录
                //    isFirst = false;
                //    titleMsg = "商场已开启定期强制修改密码,请修改密码";
                //}
            }
            else
            {
                var currentUser = userBiz.LoginUser();
                if (currentUser != null)
                {
                    userName = currentUser.Name;
                    pwd = currentUser.Password;
                }
                titleMsg = "修改密码";
            }
            if (isForceModifyPW)
            {
                // 当是强制修改密码时 此登录不为第一次登录
                isFirst = false;
                titleMsg = "密码已过期，请重置密码";
            }
            ViewBag.IsPersistent = isPersistent == true ? 1 : 0;
            ViewBag.IsFirst = isFirst == true ? 1 : 0;
            ViewBag.IsForceModifyPW = isForceModifyPW == true ? 1 : 0;

            ViewBag.Pwd = pwd;
            ViewBag.TitleMsg = titleMsg;
            ViewBag.callbackUrl = callbackUrl;
            ViewBag.UserName = userName;

            return View();
        }

        /// <summary>
        /// 首次登录修改密码
        /// </summary>
        /// <param name="oldPwd"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>

        public JsonResult PostUpdatePassword(string oldPwd, string pwd, bool isPersistent = true, bool isFirst = false)
        {
            uint? persistentDays = null;
            persistentDays = persistentDays ?? 30;
            persistentDays = persistentDays > 90 ? 90 : persistentDays;
            var userName = string.Empty;
            var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
            try
            {
                var value = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
                var parms = value.Split(',');
                userName = parms[2];
                isPersistent = Convert.ToBoolean(parms[4]);
                persistentDays = Convert.ToUInt32(parms[5]);
            }
            catch
            {
            }
            CMSUser currentUser;
            if (!string.IsNullOrWhiteSpace(userName))
            {
                currentUser = userBiz.GetUserByName(userName);
            }
            else
            {
                //获取登录用户
                currentUser = userBiz.LoginUser();
            }
            var oldMd5 = oldPwd;
            if (currentUser != null && currentUser.Password.Equals(oldMd5))
            {
                var newPwd = CommonBLL.StrToMd5(pwd);
                if (currentUser.Password.Equals(newPwd))
                {
                    return Json(new { success = false, err = "新密码必须与原密码不一样" });
                }
                //修改登录信息
                bool isUpdate = userBiz.ModifyPassWord(currentUser.ID, oldMd5, newPwd, new List<string>(), currentUser.Name);
                if (isUpdate)
                {
                    currentUser.ModifyPasswordTime = DateTime.Now;
                    if (isFirst)
                    {
                        currentUser.Password = newPwd;
                        bool isActivation = userBiz.ModifyIsActivation(userId: currentUser.ID);
                        if (isActivation)
                        {
                            currentUser.IsActivation = 2;

                            //把激活记录删除
                            openUseBiz.ModifyOpenUser(userId: currentUser.ID);

                        }
                        WriteCookie(isPersistent: isPersistent, persistentDays: persistentDays.Value, currentUser: currentUser);
                    }
                    return Json(new { success = true, err = "" });
                }
                else
                {
                    return Json(new { success = false, err = "修改登录信息失败" });
                }

            }
            else
            {
                return Json(new { success = false, err = "旧密码错误，请重新输入" });
            }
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


        #region 信息确认页面

        #region 前端页面
        /// <summary>
        /// 信息确认页面
        /// </summary>
        /// <returns></returns>
        public ActionResult ConfirmInfo(string callbackUrl)
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            ViewBag.callbackUrl = callbackUrl;
            ViewBag.UserModel = currentUser;

            return View();
        }

        /// <summary>
        /// 修改图片信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateUser(UserParam data)
        {
            CMSUserSModel currentUser = AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            data.UserID = currentUser.ID;

            var result = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.ModifyUserInfo(data);

            return Json(new { code = 1 });
        }

        /// <summary>
        /// 修改用户信息(手机号、真实姓名)
        /// </summary>
        /// <param name="type">1:修改真实姓名；2:修改手机号</param>
        /// <returns></returns>
        public ActionResult ModifyUserInfo(int type = 1, string callbackUrl = "")
        {
            ViewBag.Type = type;
            ViewBag.callbackUrl = callbackUrl;
            return View();
        }

        /// <summary>
        /// 修改值
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public JsonResult ModifyUserInfoPost(UserParam param)
        {
            CMSUserSModel currentUser = AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            param.UserID = currentUser.ID;
            var result = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.ModifyUserInfo(param);
            return Json(new { code = (int)result.Code, mess = result.Message });
        }

        /// <summary>
        /// 发送验证码(PC端与手机端共用)
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public JsonResult SendSMSCode(SendMobile param)
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            if (currentUser == null)
            {
                return Json(new { code = 3, mess = "当前帐号已经失效请重新登录" });
            }
            long mallId = 0;
            if (currentUser.IdentityType == CMSUserType.InnerUser || currentUser.IdentityType == CMSUserType.OperatingUser)
            {
                long.TryParse(CommonBLL.DefaultMallId, out mallId);
            }
            else
            {
                if (currentUser.MallIDList != null && currentUser.MallIDList.Count > 0)
                {
                    mallId = currentUser.MallIDList[0];
                }
            }
            var resuest = new SendSMSCodeRequest
            {
                MallID = mallId,
                GraphicType = 1,
                Mobile = param.Mobile,
                Scene = Mall.Enum.MobileType.UpdatePhone,
                SMSType = ClientUser.Enum.SMSType.ChangeMobile,
                Keyword = string.Empty,
                GraphicVCode = string.Empty
            };
            var result = ClientUser.Service.Client.APIClient.GetInstance.SendSMSCode(resuest);
            return Json(new
            {
                code = result.Code,
                mess = result.Message
            });
        }


        /// <summary>
        /// 修改手机号(PC端与手机端共用)
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public JsonResult ModifyMobile(SendMobile param)
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            if (currentUser == null)
            {
                return Json(new { code = 3, mess = "当前帐号已经失效请重新登录" });
            }
            long mallId = Convert.ToInt64(CommonBLL.DefaultMallId);
            if (currentUser.IdentityType == Enum.CMSUserType.GroupMallUser || currentUser.IdentityType == Enum.CMSUserType.GroupShopUser || currentUser.IdentityType == Enum.CMSUserType.MallUser || currentUser.IdentityType == Enum.CMSUserType.ShopUser)
            {
                mallId = currentUser.MallIDList[0];
            }
            var request = new VerSMSCodeRequest
            {
                GraphicType = 1,
                Mobile = param.Mobile,
                MallID = mallId,
                Scene = Mall.Enum.MobileType.UpdatePhone,
                SMSType = ClientUser.Enum.SMSType.ChangeMobile,
                VCode = param.VeriCode
            };
            var result = Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCode(request);
            if (result.Code != 1)
            {
                return Json(new { code = 2, mess = result.Message });
            }

            UserParam userParam = new UserParam();
            userParam.UserID = currentUser.ID;
            userParam.ParaType = 3;
            userParam.ParaValue = param.Mobile;

            var modifyMobileResult = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.ModifyUserInfo(userParam);

            return Json(new { code = (int)modifyMobileResult.Code, mess = modifyMobileResult.Message });
        }

        #endregion

        #region 后端页面
        /// <summary>
        /// 后台信息确认页面
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <returns></returns>
        public ActionResult ConfirmMPInfo(string callbackUrl)
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            ViewBag.callbackUrl = callbackUrl;
            ViewBag.UserModel = currentUser;
            return View();
        }
        #endregion

        /// <summary>
        /// 修改后台用户真实姓名、头像、
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public JsonResult ModifyMPUserInfo(MPUserInfoParam param)
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            if (currentUser == null)
            {
                return Json(new { code = 3, mess = "当前帐号已经失效请重新登录" });
            }
            if (param.UserID != currentUser.ID)
            {
                return Json(new { code = 2, mess = "当前用户与修改用户不匹配" });
            }
            //#region 判断是否修改了手机号如果是则读取验证码是否正确
            //if(!param.NewMobile.Equals(param.Mobile))
            //{
            //    var request = new ClientUser.Service.ContractModel.VerSMSCodeRequest();
            //    request.GraphicType = 1;
            //    request.Mobile = param.Mobile;
            //    request.Scene = Mall.Enum.MobileType.UpdatePhone;
            //    request.SMSType = ClientUser.Enum.SMSType.ChangeMobile;
            //    request.SNSType = Mall.Enum.SNSType.AliPay;
            //    request.VCode = param.MobileCode;
            //    var result = Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCode(request);
            //    if (result.Code != 1)
            //    {
            //        return Json(new { code = 2, mess = result.Message });
            //    }
            //}
            //#endregion 
            bool isModify = userBiz.ModifyAvatarARNameAPhone(userId: currentUser.ID, avatar: param.UserImg, realName: param.RealName);

            var mess = isModify ? "修改成功！" : "修改失败！";
            return Json(new { code = isModify, mess = mess });
        }

        #endregion


        /// <summary>
        /// 判断是否已经登录
        /// </summary>
        /// <param name="backUrl">回调Url</param>
        /// <returns></returns>
        public ActionResult IsLoginIn(string backUrl)
        {
            // 校验URL  防xss攻击
            if (!CommonBLL.IsLegalUrl(backUrl))
            {
                CommonBLL.Goto500Error();
            }
            var isLogin = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.IsLogin();
            if (isLogin)
            {
                //获取session
                HttpCookie cookie = System.Web.HttpContext.Current.Request.Cookies.Get(Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.SessionCookieName);
                var toUrl = "";
                if (backUrl.Contains("?"))
                {
                    toUrl = string.Format("{0}&_cookie={1}", backUrl, cookie.Value);
                }
                else
                {
                    toUrl = string.Format("{0}?_cookie={1}", backUrl, cookie.Value);
                }
                return Redirect(toUrl);
            }
            else
            {
                var toUrl = string.Format("{0}?callbackUrl={1}", Mc.MPUserIdentity.Portal.HostWeb.Util.CommonBLL.Site_DoMain, backUrl);
                return Redirect(toUrl);
            }
        }

        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        public ActionResult LoginOut(string callbackUrl)
        {
            // 校验URL  防xss攻击
            if (!CommonBLL.IsLegalUrl(callbackUrl))
            {
                CommonBLL.Goto500Error();
            }
            var loginUser = MPUserIdentity.AuthService.Client.WebSiteAuth.GetLoginUser();
            if (loginUser == null)
            {
                if (string.IsNullOrEmpty(callbackUrl))
                {
                    return Redirect(nameof(Login));
                }
                else
                {
                    return RedirectToAction(nameof(Login), new { callbackUrl = callbackUrl });
                }
            }
            string token = System.Web.HttpContext.Current.User.Identity.Name;
            if (string.IsNullOrEmpty(token))
            {
                token = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken();
            }
            if (!string.IsNullOrEmpty(token))
            {
                authTokenBiz.ClearAuthToken(token);
                AuthService.Client.HttpContextData.CMSUser = null;
            }
            userBiz.ClearOpenID(loginUser.ID);
            FormsAuthentication.SignOut();
            CommonBLL.RemoveSessionInCookie(ControllerContext.HttpContext);

            #region 记退出日志
            try
            {
                var currentUser = userBiz.GetMPUser(loginUser.ID);
                currentUser.LastLoginIP = CommonBLL.GetRealIPV2();
                logBiz.WriteLog(currentUser, 2);
            }
            catch
            {
                //记日志出错不能影响主逻辑
            }
            #endregion

            #region 认证用户退出
            var iauthId = GetIauthID(loginUser);
            var IsInnerAuth = !string.IsNullOrWhiteSpace(iauthId);
            if (IsInnerAuth)
            {
                return Redirect(CommonBLL.InnerAuthMP + string.Format("auth/logout?iauthId={0}&cmsUserID={1}", iauthId, loginUser.ID));
            }
            #endregion

            if (string.IsNullOrEmpty(callbackUrl))
            {
                return Redirect(nameof(Login));
            }
            else
            {
                return RedirectToAction(nameof(Login), new { callbackUrl = callbackUrl });
            }
        }

        /// <summary>
        /// 验证是否开启配置,并返回配置的联登ID
        /// </summary>
        /// <returns></returns>
        public static string GetIauthID(CMSUserSModel loginUser)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(loginUser.AuthID))
                {
                    return loginUser.AuthID;
                }
                else if (loginUser != null && loginUser.IdentityType == Enum.CMSUserType.MallGroupUser ||
                    loginUser.IdentityType == Enum.CMSUserType.MallUser ||
                    loginUser.IdentityType == Enum.CMSUserType.ShopUser)
                {
                    var userGroupId = loginUser.GroupIDList == null || loginUser.GroupIDList.Count == 0 ? 0 : loginUser.GroupIDList.First();
                    var userMallId = loginUser.MallIDList == null || loginUser.MallIDList.Count == 0 ? 0 : loginUser.MallIDList.First();
                    var getUrl = string.Format("{0}Project/v1/Config/GetIauthID?groupID={1}&mallId={2}&&userType={3}", CommonBLL.InnerAuthAPI, userGroupId, userMallId, (int)loginUser.IdentityType);
                    using (var webClient = new WebClient())
                    {
                        return Encoding.UTF8.GetString(webClient.DownloadData(getUrl));
                    }
                }
                else
                {
                    return string.Empty;
                }
            }
            catch
            {
                return string.Empty;
            }

        }
        /// <summary>
        /// 登出-开放平台授权退出
        /// </summary>
        /// <returns></returns>
        public ActionResult LoginOutV2(string callbackUrl)
        {
            var loginUser = AuthService.Client.WebSiteAuth.GetLoginUser();
            string token = System.Web.HttpContext.Current.User.Identity.Name;
            if (string.IsNullOrEmpty(token))
            {
                token = AuthService.Client.WebSiteAuth.GetToken();
            }
            if (!string.IsNullOrEmpty(token))
            {
                authTokenBiz.ClearAuthToken(token);
                AuthService.Client.HttpContextData.CMSUser = null;
            }

            FormsAuthentication.SignOut();
            CommonBLL.RemoveSessionInCookie(ControllerContext.HttpContext);

            #region 记退出日志
            try
            {
                var currentUser = userBiz.GetMPUser(loginUser.ID);
                currentUser.LastLoginIP = CommonBLL.GetRealIPV2();
                logBiz.WriteLog(currentUser, 2);
            }
            catch
            {
                //记日志出错不能影响主逻辑
            }
            #endregion

            return Redirect(callbackUrl);

        }
        #region 通过手机号找回密码
        /// <summary>
        /// 找回密码
        /// </summary>
        /// <returns></returns>
        public ActionResult RetrievePwd(string callbackUrl)
        {
            ViewBag.LoginUrl = CommonBLL.Site_DoMain;
            ViewBag.CallBackUrl = callbackUrl;
            return View();
        }

        /// <summary>
        /// 给后台用户发送验证码
        /// </summary>
        /// <returns></returns>
        public JsonResult SendBackendUserVcode(RetrievePassportRequest param)
        {
            //首先通过手机号与用户帐号查询帐号信息
            var userInfo = userBiz.GetUserByMobile(name: param.UserName, mobile: param.Mobile);
            if (userInfo == null || userInfo.ID < 1)
            {
                return Json(new { code = 2, mess = "用户名和手机号不匹配" });
            }
            if (userInfo.Status != 1)
            {
                return Json(new { code = 2, mess = "用户已冻结或删除,请联系管理员" });
            }
            //发送验证码
            long mallId = 1;
            if (userInfo.IdentityType == Enum.CMSUserType.GroupMallUser || userInfo.IdentityType == Enum.CMSUserType.GroupShopUser || userInfo.IdentityType == Enum.CMSUserType.MallUser || userInfo.IdentityType == Enum.CMSUserType.ShopUser)
            {
                mallId = userInfo.MallIDList[0];
            }
            var result = sendBiz.SendVcode(mallId: mallId, mobile: param.Mobile);

            return Json(new { code = result.Item1, mess = result.Item2 });
        }

        /// <summary>
        /// 通过手机号与密码
        /// </summary>
        /// <param name="param">修改参数</param>
        /// <returns></returns>
        public JsonResult ModifyPasswordByMobile(RetrievePassportRequest param)
        {
            var userInfo = userBiz.GetUserByMobile(name: param.UserName, mobile: param.Mobile);
            if (userInfo == null || userInfo.ID < 1)
            {
                return Json(new { code = 2, mess = "用户名和手机号不匹配" });
            }
            long mallId = 1;
            if (userInfo.IdentityType == Enum.CMSUserType.GroupMallUser || userInfo.IdentityType == Enum.CMSUserType.GroupShopUser || userInfo.IdentityType == Enum.CMSUserType.MallUser || userInfo.IdentityType == Enum.CMSUserType.ShopUser)
            {
                mallId = userInfo.MallIDList[0];
            }
            var result = sendBiz.VerSMSCode(mallId: mallId, mobile: param.Mobile, vcode: param.VeriCode);
            if (!result.Item1)
            {
                return Json(new { code = 2, mess = result.Item2 });
            }
            //把密码加密,并且根据ID修改密码            
            var isSuccess = userBiz.ModifyPassWordById(id: userInfo.ID, password: CommonBLL.StrToMd5(param.UserPassport));
            if (isSuccess)
            {
                return Json(new { code = 1, mess = "密码修改成功" });
            }
            else
            {
                return Json(new { code = 2, mess = "密码修改失败" });
            }

        }

        #endregion 

    }
}