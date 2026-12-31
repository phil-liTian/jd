using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.WebAPP.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.OPService.ContractModel.Ali;
using Raven.Rpc.HttpProtocol.Tracing;
using OPServiceModel = Mc.OPService.ContractModel;
using ServiceModel = Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.WebAPP.Lib
{
    public class CommonBusiness
    {
        Raven.Rpc.HttpProtocol.RpcHttpClient client_home = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(BasicWebConfig.SiteDomain_Home_API));

        Raven.Rpc.HttpProtocol.RpcHttpClient clientLO = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_UserCenter_API));
        #region GetInstance
        private static Lazy<CommonBusiness> _instance = new Lazy<CommonBusiness>(() => new CommonBusiness());
        public static CommonBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        public CommonBusiness()
        {
            clientLO.RegistTracing();
            client_home.RegistTracing();
        }

        #region 退出登录
        public ServiceModel.ResponseModel LoginOut()
        {
            //Raven.Rpc.HttpProtocol.RpcHttpClient clientLO = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_UserCenter_API));
            //clientLO.RegistTracing();

            ServiceModel.LoginOutRequest request = new ServiceModel.LoginOutRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = HttpContextData.MallID;
            request.OpenID = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            //request.token = HttpContextData.Token;
            return clientLO.Invoke<ServiceModel.LoginOutRequest, ServiceModel.ResponseModel>("user/loginout", request);
        }
        #endregion

        #region 个人中心配置
        public Mall.ClientApp.Service.ContractModel.HomeIndexAllResponse GetUserCenterHtml(long mallID, PlatForm pf = PlatForm.WeiXin, Mall.Enum.PageBuild.PageType pt = Mall.Enum.PageBuild.PageType.UCPage)
        {
            Mall.ClientApp.Service.ContractModel.HomeIndexRequest request = new Mall.ClientApp.Service.ContractModel.HomeIndexRequest();
            request.MallID = mallID;
            request.PlatForm = pf;
            request.PageType = pt;
            return client_home.Invoke<Mall.ClientApp.Service.ContractModel.HomeIndexRequest, Mall.ClientApp.Service.ContractModel.HomeIndexAllResponse>("Home/GetIndexAll_toKey", request);
        }

        ///// <summary>
        ///// 个人中心配置
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <returns></returns>
        //public UserCenterSettingGetResponse GetUserCenterSetting(long mallID)
        //{
        //    UserCenterSettingGetRequest request = new UserCenterSettingGetRequest();
        //    request.MallID = mallID;
        //    return clientLO.Invoke<UserCenterSettingGetRequest, UserCenterSettingGetResponse>("UserCenter/Get", request);
        //}
        #endregion

        #region 微信中，是否需要创建user
        /// <summary>
        /// 微信中，是否需要创建user
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public IsWXCreatUserResponse IsWXCreatUser(long mallID)
        {
            //Raven.Rpc.HttpProtocol.RpcHttpClient clientLO = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_UserCenter_API));
            //clientLO.RegistTracing();

            ServiceModel.MallCardSettingGetRequest request = new ServiceModel.MallCardSettingGetRequest();
            request.MallID = mallID;
            return clientLO.Invoke<ServiceModel.MallCardSettingGetRequest, IsWXCreatUserResponse>("user/IsWXCreatUser", request);
        }
        #endregion

        //#region 获取配置
        //public static ResponseModel<MallCardSettingCModel> GetMallCardSetting(long mid)
        //{
        //    return ApiClient.Invoke<MallCardSettingCModel>("user/GetMallCardSettingV2?MallID=" + mid);
        //}
        //#endregion

        //#region 获取Mall
        //public static API.ContractModel.MallCModel GetMall(long mid)
        //{
        //    API.ContractModel.ResponseModel<API.ContractModel.MallCModel> result = ApiClient.Invoke<API.ContractModel.MallCModel>("Mall/GetMall?MallID=" + mid);
        //    return result.Data;
        //}
        //#endregion

        #region 获取用户token
        public static API.ContractModel.ResponseModel<ServiceModel.UserLoginCModel> LoginWXOld(long mid, string oid, string unionid = null)
        {
            return ApiClient.Invoke<ServiceModel.UserLoginCModel>("User/LoginWX?MallId=" + mid + "&OpenID=" + oid + "&UnionID=" + unionid);
        }

        public static ServiceModel.UserLoginCModelResponse LoginWX(long mid, string oid, string unionid = null)
        {
            ServiceModel.UserLoginCModelResponse result = new ServiceModel.UserLoginCModelResponse();
            ServiceModel.WXLoginRequest request = new ServiceModel.WXLoginRequest()
            {
                MallID = mid,
                OauthID = oid
            };
            result = Service.Client.APIClient.GetInstance.LoginWX(request);
            if (result != null && result.Code == 1 && result.Data != null)
            {
                var interceptRes= UserRiskControlUtil.InterceptLoginH5(result.Data.MallID, result.Data.Mobile, (int)SNSType.WeiXin);
                if (interceptRes)
                {
                    result = new ServiceModel.UserLoginCModelResponse() { Code=-1,Message= "您使用的手机号存在风险,请前往客服台寻找工作人员处理" };
                }
            }

            //登录成功后，进行黑名单拦截，如果拦截了，则返回空

            return result;
        }

        /// <summary>
        /// 集团商场微信登录
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="oid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel GroupLoginWXOld(long mid, string oid, long uid)
        {
            ServiceModel.GroupLoginWXRequest request = new Service.ContractModel.GroupLoginWXRequest();
            request.MallID = mid;
            request.OauthID = oid;
            request.UserID = uid;
            return clientLO.Invoke<ServiceModel.GroupLoginWXRequest, ResponseModel>("User/GroupLoginWX", request);
        }
        public ServiceModel.ResponseModel GroupLoginWX(long mid, string oid, long uid)
        {
            ServiceModel.GroupLoginWXRequest request = new Service.ContractModel.GroupLoginWXRequest();
            request.MallID = mid;
            request.OauthID = oid;
            request.UserID = uid;
            return Service.Client.APIClient.GetInstance.GroupLoginWX(request);
        }
        #endregion

        /// <summary>
        /// 根据token获取用户信息
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public UserGetResponse GetUser(long mid)
        {
            //Raven.Rpc.HttpProtocol.RpcHttpClient clientLO = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_UserCenter_API));
            //clientLO.RegistTracing();

            ServiceModel.UserGetRequest request = new ServiceModel.UserGetRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            return clientLO.Invoke<ServiceModel.UserGetRequest, UserGetResponse>("User/GetUser", request);
        }

        public MallCardGetResponse GetMallCard(long mid)
        {
            //Raven.Rpc.HttpProtocol.RpcHttpClient clientLO = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_UserCenter_API));
            //clientLO.RegistTracing();

            ServiceModel.MallCardGetRequest request = new ServiceModel.MallCardGetRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            return clientLO.Invoke<ServiceModel.MallCardGetRequest, MallCardGetResponse>("User/GetUserAndMallCard", request);
        }

        /// <summary>
        /// 获取会员卡信息
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public MallCardGetResponse GetMallCardForMember(long mid)
        {
            MallCardGetRequest request = new MallCardGetRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            return clientLO.Invoke<MallCardGetRequest, MallCardGetResponse>("MallCard/Get", request);
        }

        /// <summary>
        /// 会员卡变化通知
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="authToken"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        public ResponseModel MallCardNotify(long mid, string authToken, string openID, int act = 1, SNSType snsType = SNSType.AliPay)
        {
            ServiceModel.MallCardNotifyRequest request = new ServiceModel.MallCardNotifyRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            request.AuthToken = authToken;
            request.Act = act;
            request.OpenID = openID;
            request.SNSType = snsType;
            return clientLO.Invoke<ServiceModel.MallCardNotifyRequest, ResponseModel>("MallCard/MallCardNotify", request);
        }

        /// <summary>
        /// 开卡 或 绑卡
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="mcSetting"></param>
        /// <returns></returns>
        public OpenOrBindPostResponse OpenOrBindCard(long mid, string mcSetting, string oauthID, string mobile, SNSType snsType, string access_token, DataSource ds, int businessSourceID = 0)
        {
            MallCardPostRequest request = new MallCardPostRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            request.DataSource = ds;
            request.mcSetting = mcSetting;
            request.OauthID = oauthID;
            request.SNSType = snsType;
            request.Access_Token = access_token;
            request.Mobile = mobile;
            request.BusinessSourceID = businessSourceID;
            return clientLO.Invoke<MallCardPostRequest, OpenOrBindPostResponse>("User/OpenOrBindCard", request);
        }

        #region 获取配置
        /// <summary>
        /// 获取商场配置
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public GetMallConfigResponse GetMallConfig(long mid)
        {
            GetMallConfigRequest request = new GetMallConfigRequest();
            request.MallID = mid;
            return clientLO.Invoke<GetMallConfigRequest, GetMallConfigResponse>("Mall/GetMallConfig", request);
        }

        /// <summary>
        /// 商场开卡配置
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public MallCardSettingResponse GetMallCardSettingForOpenCard(long mid)
        {
            ServiceModel.MallCardSettingGetRequest request = new ServiceModel.MallCardSettingGetRequest();
            request.MallID = mid;
            return clientLO.Invoke<ServiceModel.MallCardSettingGetRequest, MallCardSettingResponse>("MallCardSetting/GetForOpenCard", request);
        }
        #endregion

        #region 登录
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="mobile"></param>
        /// <param name="loginType"></param>
        /// <param name="snsType"></param>
        /// <returns></returns>
        public ServiceModel.UserLoginCModelResponse LoginOld(long mid, string mobile = null, string openID = null, LoginType loginType = LoginType.Other, SNSType snsType = SNSType.AliPay)
        {
            ServiceModel.UserLoginCModelRequest request = new ServiceModel.UserLoginCModelRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            request.Mobile = mobile;
            request.LoginType = loginType;
            request.SNSType = snsType;
            request.OauthID = openID;
            return clientLO.Invoke<ServiceModel.UserLoginCModelRequest, ServiceModel.UserLoginCModelResponse>("User/login", request);
        }

        /// <summary>
        /// 登录 - 新版- 直接调用用户中心服务，原user.api中的对应接口需要下线
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="mobile"></param>
        /// <param name="openID"></param>
        /// <param name="loginType"></param>
        /// <param name="snsType"></param>
        /// <returns></returns>
        public ServiceModel.UserLoginCModelResponse Login(long mid, string mobile = null, string openID = null, LoginType loginType = LoginType.Other, SNSType snsType = SNSType.AliPay)
        {
            ServiceModel.UserLoginCModelRequest request = new ServiceModel.UserLoginCModelRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            request.Mobile = mobile;
            request.LoginType = loginType;
            request.SNSType = snsType;
            request.OauthID = openID;
            return _Login(request);
        }

        private ServiceModel.UserLoginCModelResponse _Login(ServiceModel.UserLoginCModelRequest request)
        {
            ServiceModel.UserLoginCModelResponse response = new ServiceModel.UserLoginCModelResponse();
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                request.Mobile = request.Mobile.Trim();
            }
            //如果登陆方式为密码登陆，，则判断密码的长度
            if (request.LoginType == LoginType.Password)
            {
                if (string.IsNullOrEmpty(request.Pwd))
                {
                    response.Code = CodeEnum.UserPwdIsNull.GetValue();
                    response.Message = CodeEnum.UserPwdIsNull.GetDesc();
                    return response;
                }
                if (request.Pwd.Length < 6 || request.Pwd.Length > 20)
                {
                    response.Code = CodeEnum.UserPwdExceedLength.GetValue();
                    response.Message = CodeEnum.UserPwdExceedLength.GetDesc();
                    return response;
                }
                response = ClientUser.Service.Client.APIClient.GetInstance.Login(request);
                return response;
            }
            else if (request.LoginType == LoginType.VCode)
            {
                if (string.IsNullOrEmpty(request.VCode))
                {
                    response.Code = CodeEnum.UserCodeIsNull.GetValue();
                    response.Message = CodeEnum.UserCodeIsNull.GetDesc();
                    return response;
                }
                response = ClientUser.Service.Client.APIClient.GetInstance.Login(request);
                return response;
            }
            else
            {
                #region { 2021-10-18 修复Login接口Mobile和OpenID同时登录会纠正Mobile对应的用户OpenID信息的漏洞 }

                // 2021-10-18 修复Login接口Mobile和OpenID同时登录会纠正Mobile对应的用户OpenID信息的漏洞：
                // 如果 SNSType是微信或者支付宝则根据OpenID登录，否则将OpenID置空单独使用手机号登录
                var loginResponse = LoginBySnsType(request);
                if (loginResponse != null && loginResponse.Code == CodeEnum.Success.GetValue())
                {
                    response.Code = loginResponse.Code;
                    response.Message = loginResponse.Message;
                    response.Data = loginResponse.Data;
                    return response;
                }
                else
                {
                    response.Code = CodeEnum.UserIsNullForLogin.GetValue();
                    response.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                    return response;

                }

                #endregion
            }
        }

        private ServiceModel.UserLoginCModelResponse LoginBySnsType(ServiceModel.UserLoginCModelRequest request)
        {
            var response = new ServiceModel.UserLoginCModelResponse();
            response.Code = CodeEnum.Fail.GetValue();
            if (string.IsNullOrWhiteSpace(request.OauthID))
            {
                return response;
            }

            if (request.SNSType == SNSType.AliPay)
            {
                var alipayRequest = new ServiceModel.LoginAliPayMiniRequest()
                {
                    AccessToken = request.AuthToken,
                    LightUID = request.LightUID,
                    MallID = request.MallID,
                    MiniOpenID = request.OauthID
                };
                var alipayResponse = ClientUser.Service.Client.APIClient.GetInstance.LoginAliPayMini(alipayRequest);
                if (alipayResponse.Code != CodeEnum.Success.GetValue())
                {
                    return response;
                }
                response.Code = alipayResponse.Code;
                response.Message = alipayResponse.Message;
                response.Data = new ServiceModel.UserLoginCModel()
                {
                    MallID = alipayResponse.Data.MallID,
                    Mobile = alipayResponse.Data.Mobile,
                    ProjectType = alipayResponse.Data.ProjectType,
                    Token = alipayResponse.Data.Token,
                    UID = alipayResponse.Data.UserID
                };
                return response;
            }

            if (request.SNSType == SNSType.WeiXin)
            {
                var wxRequest = new ServiceModel.WXLoginRequest()
                {
                    LightUID = request.LightUID,
                    MallID = request.MallID,
                    OauthID = request.OauthID,
                };
                var wxResponse = ClientUser.Service.Client.APIClient.GetInstance.LoginWX(wxRequest);
                if (wxResponse.Code != CodeEnum.Success.GetValue())
                {
                    return response;
                }
                response.Code = wxResponse.Code;
                response.Message = wxResponse.Message;
                response.Data = wxResponse.Data;
                return response;
            }

            return response;
        }

        /// <summary>
        /// 添加会员信息 并且登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ServiceModel.UserLoginCModelResponse AddUserAndLogin(ServiceModel.UserPostRequestV2 request)
        {
            ServiceModel.UserLoginCModelResponse result = new ServiceModel.UserLoginCModelResponse();

            request.UserPostCModel.IP = CurrentSiteCommon.GetIP();//. base.IP;
            var resPUser = Service.Client.APIClient.GetInstance.PostUser(request);
            if (resPUser.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resPUser.Code;
                result.Message = resPUser.Message;
                return result;
            }

            ServiceModel.UserLoginCModelRequest reqUserLogin = new ServiceModel.UserLoginCModelRequest()
            {
                MallID = request.UserPostCModel.MallID,
                Mobile = request.UserPostCModel.Mobile,
                LoginType = LoginType.Other,
                SNSType = request.UserPostCModel.SNSType
            };
            result = _Login(reqUserLogin);
            return result;
        }

        #region 第三方登录
        /// <summary>
        /// 根据UserID获取user
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ServiceModel.UserLoginCModelResponse LoginForThird(long mid, long userID)
        {
            ServiceModel.LoginForThirdRequest request = new ServiceModel.LoginForThirdRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            request.UserID = userID;
            return clientLO.Invoke<ServiceModel.LoginForThirdRequest, ServiceModel.UserLoginCModelResponse>("User/LoginForThird", request);
        }

        /// <summary>
        /// 根据UserID获取user
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public ServiceModel.UserLoginCModelResponse LoginForThirdV2(long mid, long userID, string openID, SNSType snsType)
        {
            ServiceModel.LoginForThirdRequest request = new ServiceModel.LoginForThirdRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            request.UserID = userID;
            request.OpenID = openID;
            request.SNSType = snsType;
            return clientLO.Invoke<ServiceModel.LoginForThirdRequest, ServiceModel.UserLoginCModelResponse>("User/LoginForThird", request);
        }
        #endregion
        #endregion

        #region 创建用户
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="mobile"></param>
        /// <param name="openid"></param>
        /// <param name="snsType"></param>
        /// <param name="ds"></param>
        /// <returns></returns>
        public UserLoginCModelResponse AddUserAndLoginOld(long mid, string mobile, string openid, SNSType snsType = SNSType.AliPay, DataSource ds = DataSource.Web, string userInfo = null, int businessSourceID = 0)
        {
            Mc.ClientUser.Service.ContractModel.UserPostRequestV2 request = new Service.ContractModel.UserPostRequestV2();
            request.Header.Token = HttpContextData.Token;
            request.UserPostCModel = new ServiceModel.UserPostCModel();
            request.UserPostCModel.MallID = mid;
            request.UserPostCModel.Mobile = mobile;
            request.UserPostCModel.OpenID = openid;
            request.UserPostCModel.SNSType = snsType;
            request.UserPostCModel.DataSource = ds;
            request.UserInfo = userInfo;
            request.UserPostCModel.BusinessSourceID = businessSourceID;
            //return clientLO.Invoke<UserInfoPostRequest, UserLoginCModelResponse>("User/AddUserAndLogin?mallID=" + mid + "&mobile=" + mobile + "&openid=" + openid + "&snsType=" + snsType + "&ds=" + ds);
            return clientLO.Invoke<Service.ContractModel.UserPostRequestV2, UserLoginCModelResponse>("User/AddUserAndLogin", request);
        }

        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="mobile"></param>
        /// <param name="openid"></param>
        /// <param name="snsType"></param>
        /// <param name="ds"></param>
        /// <returns></returns>
        public ServiceModel.UserLoginCModelResponse AddUserAndLogin(long mid, string mobile, string openid, SNSType snsType = SNSType.AliPay, DataSource ds = DataSource.Web, string userInfo = null, int businessSourceID = 0)
        {
            Mc.ClientUser.Service.ContractModel.UserPostRequestV2 request = new Service.ContractModel.UserPostRequestV2();
            request.Header.Token = HttpContextData.Token;
            request.UserPostCModel = new ServiceModel.UserPostCModel();
            request.UserPostCModel.MallID = mid;
            request.UserPostCModel.Mobile = mobile;
            request.UserPostCModel.OpenID = openid;
            request.UserPostCModel.SNSType = snsType;
            request.UserPostCModel.DataSource = ds;
            request.UserInfo = userInfo;
            request.UserPostCModel.BusinessSourceID = businessSourceID;

            return AddUserAndLogin(request);
        }
        #endregion

        #region 根据code获取网页授权access_token 及 openid
        /// <summary>
        /// 根据code获取网页授权access_token 及 openid
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="code"></param>
        /// <param name="platForm">默认微信</param>
        /// <returns></returns>
        public static API.ContractModel.ResponseModel<OPServiceModel.UserTokenModel> GetUserToken(long mid, string code, OPService.Enum.PlatForm platForm = OPService.Enum.PlatForm.WeiXin)
        {
            return ApiClient.Invoke<OPServiceModel.UserTokenModel>("MP/GetUserToken?MallID=" + mid + "&code=" + code + "&platForm=" + platForm);
        }
        #endregion

        #region 根据code 获取网页授权 access_token 再 根据access_token 获取用户信息
        /// <summary>
        /// 根据code 获取网页授权 access_token 再 根据access_token 获取用户信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="code"></param>
        /// <param name="platForm"></param>
        /// <returns></returns>
        public static ResponseModel<OpenServiceUserTokenAndInfoCModel> GetUserTokenAndInfo(long mid, string code, OPService.Enum.PlatForm platForm = OPService.Enum.PlatForm.WeiXin)
        {
            return ApiClient.Invoke<OpenServiceUserTokenAndInfoCModel>("ThirdAuth/GetUserTokenAndInfo?MallID=" + mid + "&code=" + code + "&platForm=" + platForm);
        }
        #endregion

        #region 阿里商圈授权
        /// <summary>
        /// 阿里商圈授权
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="appAuthCode"></param>
        /// <returns></returns>
        public OPServiceModel.AliResponseModel<string> AliAuthAppToISV(long mid, string isvAppID, string appAuthCode)
        {
            AuthAppRequest request = new AuthAppRequest();
            request.Header.Token = HttpContextData.Token;
            request.MallID = mid;
            request.ISVAppID = isvAppID;
            request.AppAuthCode = appAuthCode;
            return clientLO.Invoke<AuthAppRequest, OPServiceModel.AliResponseModel<string>>("Ali/AuthAppToISV", request);
        }
        #endregion

        //#region 获取用户信息
        ///// <summary>
        ///// 获取用户信息
        ///// </summary>
        ///// <param name="mid"></param>
        ///// <param name="code"></param>
        ///// <returns></returns>
        //public static API.ContractModel.ResponseModel<OPServiceModel.UserInfoModel> GetUserInfo(long mid, string code)
        //{
        //    return ApiClient.Invoke<OPServiceModel.UserInfoModel>("MP/GetUserInfo?MallID=" + mid + " & code = " + code);
        //}
        //#endregion

        #region 根据mallID获取MPAppID
        /// <summary>
        /// 根据mallID获取MPAppID
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public static API.ContractModel.ResponseModel<string> GetMPAppID(long mid)
        {
            return ApiClient.Invoke<string>("MP/GetMPAppID?MallID=" + mid);
        }
        #endregion

        #region 根据mallID获取AppID
        /// <summary>
        /// 根据mallID获取AppID
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public static API.ContractModel.ResponseModel<string> GetAppID(long mid, Mc.OPService.Enum.PlatForm pf = Mc.OPService.Enum.PlatForm.WeiXin)
        {
            return ApiClient.Invoke<string>("ThirdAuth/GetAppID?MallID=" + mid + "&pf=" + pf);
        }
        #endregion

        #region 是否授权给艾逛第三方平台
        public static API.ContractModel.ResponseModel<string> IsAuthorized(long mid, string appid)
        {
            return ApiClient.Invoke<string>("MP/IsAuthorized?MallID=" + mid + "&appID=" + appid);
        }
        #endregion


        public static ResponseModel<OAuthTempTicket> GetOAuthTempTicket(string ticket, Mc.Mall.Enum.OpenPlatform.UserType type = Mc.Mall.Enum.OpenPlatform.UserType.SP_Lapp)
        {
            return ApiClient.Invoke<OAuthTempTicket>("OpenPlatform/GetOAuthTempTicket?Ticket=" + ticket + "&type=" + type);
        }

        public OAuthTempTicketResponse GetOAuthTempTicketV2(string ticket)
        {
            OAuthTempTicketRequest request = new OAuthTempTicketRequest();
            request.Ticket = ticket;
            return clientLO.Invoke<OAuthTempTicketRequest, OAuthTempTicketResponse>("OpenPlatform/GetOAuthTempTicketV2", request);
        }
    }
}