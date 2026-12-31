using Mc.ClientUser.Service.ContractModel;
using Mc.MPUserIdentity.AuthEntity;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Code;
using Mc.MPUserIdentity.ContractModel;
using Mc.MPUserIdentity.ContractModel.AppAuth;
using Mc.MPUserIdentity.ContractModel.AppAuth.Request;
using Mc.MPUserIdentity.ContractModel.AppAuth.Response;
using Mc.MPUserIdentity.Entity;
using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Portal.HostWeb.Util;
using Mc.MPUserIdentity.Redis;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Security;

namespace Mc.MPUserIdentity.Portal.HostWeb.Areas.App
{
    [TracingLog]
    public class AuthController : Controller
    {
        static UserBiz userBiz = new UserBiz();
        static AuthTokenBiz authTokenBiz = new AuthTokenBiz();
        static TempAuthTicketBiz tempAuthTicketBiz = new TempAuthTicketBiz();
        static SendUserVCodeBiz sendBiz = new SendUserVCodeBiz();
        static LoginLogBiz logBiz = new LoginLogBiz();
        static AuthConfigBiz _authConfigBiz = new AuthConfigBiz();
        private OpenUserBiz openUseBiz = new OpenUserBiz();
        static MpUserLoginRedis redis = new MpUserLoginRedis();

        /// <summary>
        /// 小程序登录
        /// </summary>
        /// <returns></returns>
        public JsonResult Login(LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Json(new APIResponse<LoginResponse>
                {
                    Code = CodeEnum.ParameterError,
                    Message = CodeEnum.ParameterError.GetDescription()
                });
            }
            var persistentDays = request.PersistentDays.HasValue ? request.PersistentDays.Value : 30;
            persistentDays = persistentDays > 90 ? 90 : persistentDays;

            if (redis.IsLimitLogin(request.UserName))
            {
                return Json(new APIResponse<LoginResponse>
                {
                    Code = CodeEnum.Error,
                    Message = "短时间内密码错误次数过多，请稍后再试"
                });
            }
            //密码加密
            var passward = request.Password.ToUpper();
            CMSUser user = userBiz.LoginUser(request.UserName, passward);
            if (user != null)//判断用户是否存在
            {
                long mallID = 0;
                var mobile = user.Mobile;
                var isCheckPhoneForLogin = false;
                var isCheckAuthCode = false;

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
                                isCheckPhoneForLogin = true;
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
                                isCheckPhoneForLogin = true;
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
                                isCheckPhoneForLogin = true;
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
                    var response = new APIResponse<LoginResponse>
                    {
                        Code = CodeEnum.Success,
                        Data = new LoginResponse
                        {
                            UserName = request.UserName,
                            PassWord = passward,
                            Mobile = mobile,
                            MallID = mallID,
                            IsCheckPhoneForLogin = isCheckPhoneForLogin,
                            IsCheckAuthCode = isCheckAuthCode,
                            IsPersistent = request.IsPersistent,
                            PersistentDays = persistentDays,
                        }
                    };
                    var str = string.Format("{0},{1},{2},{3},{4},{5},{6}", mallID, mobile, request.UserName, passward, request.IsPersistent, persistentDays, user.GoogleAuthSecretKey);
                    ControllerContext.HttpContext.Response.Cookies.Add(new HttpCookie(CommonBLL.LoginParmCookieName, Helper.Common.DesEncrypt(str, CommonBLL.DesKey)));
                    if (user.IsActivation != 1)
                    {
                        TempAuthTicket tempAuth = new TempAuthTicket();
                        if (isCheckPhoneForLogin)
                        {
                            tempAuth = tempAuthTicketBiz.AddOrUpdateByUidAndSiteId(user.ID);
                        }
                        else
                        {
                            tempAuth = WriteCookie(isPersistent: request.IsPersistent, persistentDays: (uint)persistentDays, currentUser: user);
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
                                    response.Data.IsFirstLogin = true;
                                    response.Data.ForceModifyPw = 1;
                                    return Json(response);
                                }
                                else
                                {
                                    var passwordModifyDays = (DateTime.Now - user.ModifyPasswordTime.Value).Days;
                                    if (authConfig.ModifyValidDays <= passwordModifyDays)
                                    {
                                        response.Data.IsFirstLogin = true;
                                        response.Data.ForceModifyPw = 1;
                                        return Json(response);
                                    }
                                }

                            }
                        }

                        #endregion

                        //跨域
                        if (request.IsCrossDomain)
                        {
                            response.Data.Ticket = tempAuth.Ticket;
                            return Json(response);

                        }
                        else
                        {
                            return Json(response);
                        }
                    }
                    else
                    {
                        response.Data.IsFirstLogin = true;
                        return Json(response);
                    }
                }
                else if (user.Status == 0)
                {
                    return Json(new APIResponse<LoginResponse>
                    {
                        Code = CodeEnum.Error,
                        Message = "该用户已被冻结,请联系管理员"
                    });
                }
                else if (user.Status == -1)
                {
                    return Json(new APIResponse<LoginResponse>
                    {
                        Code = CodeEnum.Error,
                        Message = "该用户已被删除,请联系管理员"
                    });
                }
            }
            redis.SetLoginCount(request.UserName);
            return Json(new APIResponse<LoginResponse>
            {
                Code = CodeEnum.Error,
                Message = "用户名或密码错误，请重新输入"
            });
        }

        /// <summary>
        /// 第三方绑定登录
        /// </summary>
        /// <returns></returns>
        public JsonResult LoginByOpenID(Dictionary<string, object> param)
        {
            if (param == null || param.Count == 0)
            {
                return Json(new APIResponse<OpenLoginResponse>
                {
                    Code = CodeEnum.ParameterError,
                    Message = CodeEnum.ParameterError.GetDescription()
                });
            }

            CMSUser user = userBiz.LoginByOpenID(param);

            if (user != null)//判断用户是否存在
            {
                if (user.Status == 1)
                {
                    WriteCookie(isPersistent: false, persistentDays: 0, currentUser: user);
                    var response = new APIResponse<OpenLoginResponse>
                    {
                        Code = CodeEnum.Success,
                        Data = new OpenLoginResponse
                        {
                            UserName = user.Name,
                            PassWord = user.Password,
                            Mobile = user.Mobile,
                            MallID = user.MallIDList.FirstOrDefault(),
                        }
                    };
                    return Json(response);
                }
                else if (user.Status == 0)
                {
                    return Json(new APIResponse<LoginResponse>
                    {
                        Code = CodeEnum.Error,
                        Message = "该用户已被冻结,请联系管理员"
                    });
                }
                else if (user.Status == -1)
                {
                    return Json(new APIResponse<LoginResponse>
                    {
                        Code = CodeEnum.Error,
                        Message = "该用户已被删除,请联系管理员"
                    });
                }
            }
            return Json(new APIResponse<LoginResponse>
            {
                Code = CodeEnum.Error,
                Message = "用户不存在"
            });
        }

        /// <summary>
        /// 获取当前登录用户
        /// </summary>
        /// <returns></returns>
        public JsonResult GetLoginUser()
        {
            var loginUser = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetLoginUser();
            if (loginUser != null)
            {
                return Json(new APIResponse<CMSUserSModel>
                {
                    Code = CodeEnum.Success,
                    Data = loginUser
                });
            }
            else
            {
                return Json(new APIResponse<CMSUserSModel>
                {
                    Code = CodeEnum.Error,
                    Message = "无法获取用户"
                });
            }

        }
        /// <summary>
        /// 登出
        /// </summary>
        /// <returns></returns>
        public JsonResult LogOut()
        {
            var loginUser = Mc.MPUserIdentity.AuthService.Client.WebSiteAuth.GetLoginUser();
            if (loginUser != null)
            {
                //清除第三方绑定关系
                userBiz.ClearOpenID(loginUser.ID);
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

            FormsAuthentication.SignOut();
            CommonBLL.RemoveSessionInCookie(ControllerContext.HttpContext);
            return Json(new APIResponse
            {
                Code = CodeEnum.Success
            });
        }
        /// <summary>
        /// 首次登录修改密码
        /// </summary>
        /// <param name="oldPwd"></param>
        /// <param name="newPwd"></param>
        /// <returns></returns>

        public JsonResult UpdatePassword(UpdatePasswordRequest request)
        {
            #region 取loginparam参数
            var userName = string.Empty;
            var password = string.Empty;
            bool isPersistent = false;
            uint persistentDays = 0;
            var parmCookie = ControllerContext.HttpContext.Request.Cookies[CommonBLL.LoginParmCookieName];
            if (parmCookie != null)
            {
                try
                {
                    var value = Helper.Common.DesDecrypt(parmCookie.Value, CommonBLL.DesKey);
                    var parms = value.Split(',');
                    userName = parms[2];
                    password = parms[3];
                    isPersistent = Convert.ToBoolean(parms[4]);
                    persistentDays = Convert.ToUInt32(parms[5]);
                }
                catch
                {
                }

            }
            persistentDays = persistentDays > 90 ? 90 : persistentDays;
            #endregion

            //获取登录用户

            var oldPassWord = string.Empty;
            if (request.IsFirstLogin)
            {
                oldPassWord = password;
            }
            else
            {
                oldPassWord = request.OldPassword.ToUpper();
            }
            CMSUser currentUser = userBiz.LoginUser(userName, oldPassWord);
            if (currentUser != null)
            {
                var newPassWord = request.NewPassword.ToUpper();
                if (currentUser.Password.Equals(newPassWord))
                {
                    return Json(new APIResponse
                    {
                        Code = CodeEnum.Error,
                        Message = "新密码必须与原密码不一样"
                    });
                }
                //修改登录信息
                bool isUpdate = userBiz.ModifyPassWord(currentUser.ID, oldPassWord, newPassWord, new List<string>(), currentUser.Name);
                if (isUpdate)
                {
                    currentUser.ModifyPasswordTime = DateTime.Now;
                    if (request.IsFirstLogin)
                    {
                        currentUser.Password = newPassWord;
                        bool isActivation = userBiz.ModifyIsActivation(userId: currentUser.ID);
                        if (isActivation)
                        {
                            currentUser.IsActivation = 2;

                            //把激活记录删除
                            openUseBiz.ModifyOpenUser(userId: currentUser.ID);

                        }
                        WriteCookie(isPersistent: isPersistent, persistentDays: persistentDays, currentUser: currentUser);
                    }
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
                        Message = "修改登录信息失败"
                    });
                }

            }
            else
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = "旧密码错误，请重新输入"
                });
            }
        }

        /// <summary>
        /// 修改后台用户真实姓名、头像、
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public JsonResult ModifyUserInfo(UpdateUserInfoRequest request)
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            if (currentUser == null)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = "当前帐号已经失效请重新登录"
                });
            }
            bool isModify = userBiz.ModifyAvatarARNameAPhone(userId: currentUser.ID, avatar: request.Avatar, realName: request.RealName, mobile: request.Mobile);

            return Json(new APIResponse
            {
                Code = CodeEnum.Success,
            });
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
        /// 更新用户第三方绑定关系
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public JsonResult ModifyOpenID(Dictionary<string, object> param)
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            if (currentUser == null)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = "当前帐号已经失效请重新登录"
                });
            }
            if (param == null || param.Count == 0)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.ParamsError,
                    Message = "请传入需要更新的第三方ID"
                });
            }

            bool success = userBiz.ModifyOpenID(currentUser.ID, param);

            return Json(new APIResponse
            {
                Code = CodeEnum.Success,
            });
        }
        /// <summary>
        /// 获取用户第三方绑定关系
        /// </summary>
        /// <returns></returns>
        public JsonResult GetOpenID()
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            if (currentUser == null)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = "当前帐号已经失效请重新登录"
                });
            }
            var user = userBiz.GetMPUser(currentUser.ID);
            var data = new Dictionary<string, object>();
            data.Add(nameof(CMSUser.WeiXinOpenID), user.WeiXinOpenID);
            data.Add(nameof(CMSUser.WeiXinUnionID), user.WeiXinUnionID);
            data.Add(nameof(CMSUser.WeiXinLiteOpenID), user.WeiXinLiteOpenID);

            return Json(new APIResponse<Dictionary<string, object>>
            {
                Code = CodeEnum.Success,
                Data = data
            });
        }


        public JsonResult CheckPlatForm()
        {
            CMSUserSModel currentUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCMSUser(AuthService.Client.WebSiteAuth.GetToken());
            if (currentUser == null)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = "当前帐号已经失效请重新登录"
                });
            }
            var mallId = currentUser.MallIDList.FirstOrDefault();
            var shopId = currentUser.ShopIDList.FirstOrDefault();
            var platform = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetPlatformInfo(shopId, mallId, null);
            if (platform == null)
            {
                return Json(new APIResponse
                {
                    Code = CodeEnum.Error,
                    Message = "获取平台信息失败"
                });
            }
            var response = new APIResponse<PlatformModel>
            {
                Code = CodeEnum.Success,
                Data = platform
            };
            return Json(response);

        }
    }
}