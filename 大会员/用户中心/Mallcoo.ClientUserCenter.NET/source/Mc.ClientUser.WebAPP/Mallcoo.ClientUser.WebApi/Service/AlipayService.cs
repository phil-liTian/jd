using System.Text.Json.Nodes;
using System.Web;
using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.API.HostCore.Lib;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Filters;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MultiMedia.Upload.Exceptions;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Raven.Rpc.Tracing.Helpers;
using DataSource = Mc.Mall.Enum.DataSource;
using PlatForm = Mc.OPService.Enum.PlatForm;
using SNSType = Mc.Mall.Enum.SNSType;
using Status = Mc.Mall.Enum.Status;

namespace Mc.ClientUser.API.HostCore
{
    /// <summary>
    /// 支付宝服务
    /// </summary>
    public class AlipayService : IAlipayService
    {
        #region { 公共参数 }

        private readonly RiskDispositionService riskDispositionService = new RiskDispositionService();

        /// <summary>
        /// 支付宝云Mall卡类型
        /// </summary>
        private const int AlipayCloudMallType = 2;

        /// <summary>
        /// 支付宝云mall的Business Source ID
        /// </summary>
        private const int AlipayBusinessSourceID = 10004;

        /// <summary>
        /// 商场配置Repo
        /// </summary>
        private static MallConfigRepo _mallConfigRepo => RepositoryContainer.Resolve<MallConfigRepo>();

        #endregion

        #region { 用户登录 }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<AlipayLoginData>> LoginAsync(AlipayLoginRequest request, bool isTd = false)
        {
            var result = EnvelopeResult<AlipayLoginData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            if (!request.IsValidSign())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), "OpenID验签校验失败");
            }

            var accessToken = string.Empty;
            var openId = request.OpenID;
            if (request.AuthCode.IsTruthy())
            {
                // 根据auth_code获取支付宝用户信息
                var resToken = await GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
                if (resToken.IsNotSuccess())
                {
                    return result.With(resToken);
                }

                openId = resToken.Data.openid;
                accessToken = resToken.Data.access_token;
            }

            //1. 先通过mallid+openid去redis缓存中查看黑名单拦截
            await UserRiskControlUtil.InterceptByOpenId(request.MallID, openId);
            //2. 先通过mallid+openid去redis缓存中查看用户中心拦截
            await RiskDispositionService.CheckByOpenId(request.MallID, openId);

            var loginResult = await LoginByAlipayAsync(request, openId, accessToken);
            var loginFailure = GetLoginFailure(loginResult);
            if (loginFailure != null) return loginFailure;
            if (loginResult.IsSuccess())
            {
                UserRiskControlUtil.InterceptLogin(loginResult.Data.MallID, loginResult.Data.Mobile, (int)SNSType.AliPay,true, openId);

                if (isTd)
                {
                    var userResult = await Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
                    {
                        Header = request.Header,
                        MallID = request.MallID,
                        UID = loginResult.Data.UserID
                    });
                    string nickName = string.Empty;
                    DateTime? birthDay = null;
                    if (userResult.IsSuccess() && userResult.Data!=null)
                    {
                        nickName = userResult.Data.NickName;
                        birthDay = userResult.Data.Birthday;
                    }

                    TDIdentifyUtil.Intercept(loginResult.Data.MallID, loginResult.Data.Mobile, 2, DateTime.Now, openId, nickName: nickName, birthDay: birthDay);
                }

                // 风控中心拦截（登录）
                int verifyType = 1;
                if (request.UseRiskControl && request.LoginType!=3)
                {
                    var riskParam = new RiskCheckParam();
                    riskParam.MallId = request.MallID;
                    riskParam.UserId = loginResult.Data.UserID.ToString();
                    riskParam.Phone = loginResult.Data.Mobile;
                    riskParam.BusinessScene = request.LoginType == 1 ? "LOGIN_SILENT" : "LOGIN_ONE_CLICK";
                    var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1,openId,1, true,"", SNSType.AliPay);
                    verifyType = checkRiskV2Res?.Data?.VerifyType ?? 1;
                }

                result.Data = AlipayLoginData.From(loginResult.Data, openId);
                if (result.Data.Mobile.IsFalsy())
                {
                    result.Data.Mobile = await GetUserMobileAsync(request, result);
                }

                if (request.UseRiskControl && verifyType == 1)
                {
                    await riskDispositionService.NotifyAllowed(request.MallID, result.Data.Mobile);
                }
            }

            result.Data.LightUID = await GetLightUserIDAsync(request, openId); // 返回轻用户ID
            result.Data.OpenID = openId;
            result.Data.SignID = AesOpenIdUtil.FromDecrypt(openId).EncryptID;
            return result.WithOK();
        }

        internal static EnvelopeResult<AlipayLoginData> GetLoginFailure(LoginAliPayMiniResponse response)
        {
            var result = EnvelopeResult<AlipayLoginData>.Empty();
            if (response == null)
                return result.With(CodeEnum.Fail.GetValue(), "支付宝登录服务无响应，请重试");
            // 未注册用户继续返回轻用户信息，兼容现有小程序注册入口。
            if (response.Code == CodeEnum.UserIsNullForLogin.GetValue()) return null;
            if (!response.IsSuccess()) return result.With(response.Code, response.Message);
            if (response.Data == null || response.Data.UserID <= 0 || response.Data.MallID <= 0
                || string.IsNullOrWhiteSpace(response.Data.Token))
                return result.With(CodeEnum.Fail.GetValue(), "支付宝登录返回信息不完整，请重试");
            return null;
        }

        /// <summary>
        /// 获取用户手机号
        /// </summary>
        /// <param name="request"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        private static async Task<string> GetUserMobileAsync(AlipayLoginRequest request, EnvelopeResult<AlipayLoginData> result)
        {
            var userResult = await Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                Header = request.Header,
                MallID = request.MallID,
                UID = result.Data.UID
            });
            if (userResult.IsSuccess())
            {
                return userResult.Data?.Mobile ?? string.Empty;
            }

            return string.Empty;
        }

        /// <summary>
        /// 获取猫酷轻用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        private static async Task<string> GetLightUserIDAsync(AlipayLoginRequest request, string openId)
        {
            // 如果登录失败且入参LightUID无值，则生成轻用户
            if (request.LightUID.IsTruthy())
            {
                return request.LightUID;
            }

            var lightUserRequest = new GetLightUIDRequest()
            {
                Header = request.Header,
                AppType = DataSource.AliPay,
                APPUUID = openId,
                MallID = request.MallID
            };
            var lightUserResponse = await Service.Client.APIClient.GetInstance.GetLightUIDAsync(lightUserRequest);
            if (lightUserResponse.IsSuccess())
            {
                return lightUserResponse.Data?.LightUID ?? string.Empty;
            }

            return string.Empty;
        }

        #endregion

        #region { 集团商场登录（切换集团商场） }

        /// <summary>
        /// 集团支付宝登录（切换集团商场）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> GroupLoginAsync(GroupLoginAliPayMiniRequest request)
        {
            var result = await Service.Client.APIClient.GetInstance.GroupLoginAliPayMiniAsync(request);
            return EnvelopeResult.Of(result);
        }

        #endregion

        #region { 获取业务AppID }

        /// <summary>
        /// 获取业务AppID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<AlipayAppData>> GetAppIDAsync(AlipayAppRequest request)
        {
            var result = EnvelopeResult<AlipayAppData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            var configRequest = new GetAppIdRequest()
            {
                Header = request.Header,
                MallID = request.MallID,
                PlatForm = OPService.Enum.PlatForm.Ali,
                AppType = (AliAppBizType)request.AppType
            };
            var configResult = await OPService.Client.APIClient.GetInstance.GetAppIDAsync(configRequest);
            if (configResult.IsSuccess())
            {
                result.Data.AppID = configResult.Data;
            }

            return result.With(configResult.Code.GetValue(), configResult.Message);
        }

        #endregion

        #region { 获取支付宝开卡配置 }

        /// <summary>
        /// 获取支付宝开卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<AlipayOpenCardConfig>> GetConfigAsync(GetMallConfigRequest request)
        {
            var result = EnvelopeResult<AlipayOpenCardConfig>.Empty();
            if (request.MallID.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError);
            }

            //获取商场配置信息
            var resMC = await _mallConfigRepo.GetAsync(x => x.MallID == request.MallID);
            result.Data.IsSelected = resMC != null
                                     && (resMC.CRMSNSTypeList?.Contains(SNSType.AliPay) ?? false)
                                     && (resMC.AliPaySNSTypeList?.Contains(AlipayCloudMallType) ?? false);
            return result.WithOK();
        }

        #endregion

        #region { 用户获取支付宝相关登录信息 }

        /// <summary>
        /// 获取支付宝用户OpenID和AccessToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<AlipayUserTokenData>> GetUserTokenAsync(AlipayLoginRequest request)
        {
            var result = EnvelopeResult<AlipayUserTokenData>.Empty();
            if (request.IsInvalid() || request.AuthCode.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), CodeEnum.ParamsError.GetDesc());
            }

            // 根据auth_code获取支付宝用户信息
            var resToken = await GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
            if (resToken.IsNotSuccess())
            {
                return result.With(resToken);
            }

            result.Data.OpenID = resToken.Data.openid;
            result.Data.AccessToken = resToken.Data.access_token;
            result.Data.SignID = AesOpenIdUtil.FromDecrypt(resToken.Data.openid).EncryptID;

            return result.WithOK();
        }

        #endregion

        #region { 获取支付宝领卡地址 }

        /// <summary>
        /// 获取支付宝领卡地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public EnvelopeResult<AlipayActivateUrlApplyData> GetCardActivateUrl(AlipayActivateUrlApplyRequest request)
        {
            request.CallbackUrl = Path.Combine(Config.SiteDomain_UserCenter_API, "Alipay/OpenCardFromAli"); // 第二个参数不能带"/"前缀
            var result = EnvelopeResult<AlipayActivateUrlApplyData>.Empty();

            if (request.BusinessSourceID <= 0)
            {
                request.BusinessSourceID = AlipayBusinessSourceID;
            }
            var aliResponse = GetAlipayCardActivateUrl(request);
            if (aliResponse.IsNotSuccess())
            {
                return result.With(aliResponse.Code.GetValue(), aliResponse.Message);
            }

            result.Data.CardActivateUrl = HttpUtility.UrlDecode(aliResponse.Data);
            return result.WithOK();
        }

        public async Task<EnvelopeResult<AlipayOpenCardParamsData>> GetOpenCardParams(AlipayActivateUrlApplyRequest request)
        {
            var failed = EnvelopeResult<AlipayOpenCardParamsData>.Of(-1, "查询开卡参数失败");
            failed.Data = null;
            try
            {
                request = request ?? new AlipayActivateUrlApplyRequest();
                if (request.BusinessSourceID <= 0)
                {
                    request.BusinessSourceID = AlipayBusinessSourceID;
                }
                if (request.DataSource == 0)
                {
                    request.DataSource = DataSource.MiniAliPay;
                }

                var hasMallId = request.MallID > 0;
                var cardVersion = 30;
                var templateId = string.Empty;
                var appId = string.Empty;
                var queryFailed = false;
                var queryError = string.Empty;
                if (hasMallId)
                {
                    var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == request.MallID);
                    cardVersion = Mc.ClientUser.Enum.AliPayCardRules.ResolveCardVersion(config != null, config == null ? 0 : config.CardVersion);
                    var template = await RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAsync(t => t.MallID == request.MallID
                        && t.SNSType == SNSType.AliPay
                        && t.CardVersion == 31
                        && t.MemberCardConfigID == 0
                        && t.IsDeleted == false);
                    templateId = template == null ? string.Empty : template.RefID;
                    var appLookup = await ResolveTemplateAppId(request.MallID);
                    queryFailed = appLookup.QueryFailed;
                    queryError = appLookup.Error;
                    appId = appLookup.AppId;
                }

                var code = Mc.ClientUser.Util.AliPay.AliPayOpenCardRules.DecideOpenCardParamsCode(hasMallId, cardVersion, !string.IsNullOrWhiteSpace(templateId), !string.IsNullOrWhiteSpace(appId), queryFailed);
                if (code == -1)
                {
                    failed.Message = string.IsNullOrWhiteSpace(queryError) ? failed.Message : queryError;
                    return failed;
                }
                if (code != 1)
                {
                    var incomplete = EnvelopeResult<AlipayOpenCardParamsData>.Of(code, string.Empty);
                    incomplete.Data = null;
                    return incomplete;
                }

                return EnvelopeResult<AlipayOpenCardParamsData>.Of(1, string.Empty, new AlipayOpenCardParamsData
                {
                    TemplateId = templateId,
                    TemplateAppId = appId,
                    OutString = Mc.ClientUser.Util.AliPay.AliPayOpenCardRules.BuildOutString(request.MallID, request.BusinessSourceID, request.BusinessSourceData, request.DataSource.GetValue(), request.LoginType, request.UseRiskControl, request.TDBlackBox),
                    PageType = "half"
                });
            }
            catch (Exception ex)
            {
                failed.Message = ex.Message;
                failed.Data = null;
                return failed;
            }
        }

        private readonly struct TemplateAppIdLookup
        {
            public bool QueryFailed { get; init; }
            public string AppId { get; init; }
            public string Error { get; init; }
        }

        private static async Task<TemplateAppIdLookup> ResolveTemplateAppId(long mallId)
        {
            var appAuthRes = await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(new GetAppAuthListRequest
            {
                MallID = mallId,
                AppTypes = new List<OPService.Enum.AliAppBizType>
                {
                    OPService.Enum.AliAppBizType.MallGroupMemberCard,
                    OPService.Enum.AliAppBizType.MemberCard
                }
            });
            if (appAuthRes == null || appAuthRes.Code != OPService.Code.CodeEnum.Success || appAuthRes.Data == null)
            {
                var message = appAuthRes == null || string.IsNullOrWhiteSpace(appAuthRes.Message) ? "查询开卡参数失败" : appAuthRes.Message;
                return new TemplateAppIdLookup { QueryFailed = true, AppId = string.Empty, Error = message };
            }
            var apps = appAuthRes.Data.Where(t => t != null && t.Status == OPService.Enum.Status.Normal
                && t.Actived && !string.IsNullOrWhiteSpace(t.AuthAppId));
            var preferred = apps.Where(t => t.AppTypes?.Count > 0
                ? t.AppTypes.Contains(OPService.Enum.AliAppBizType.MallGroupMemberCard)
                : t.AppType == OPService.Enum.AliAppBizType.MallGroupMemberCard).ToList();
            if (preferred.Count == 0)
                preferred = apps.Where(t => t.AppTypes?.Count > 0
                    ? t.AppTypes.Contains(OPService.Enum.AliAppBizType.MemberCard)
                    : t.AppType == OPService.Enum.AliAppBizType.MemberCard).ToList();
            if (preferred.Select(t => new { t.AuthAppId, t.ISVAppID }).Distinct().Count() > 1)
                return new TemplateAppIdLookup { QueryFailed = true, Error = "支付宝会员卡存在多个有效商户授权" };
            var auth = preferred.FirstOrDefault();
            if (auth != null && string.IsNullOrWhiteSpace(auth.ISVAppID))
                return new TemplateAppIdLookup { QueryFailed = true, Error = "支付宝会员卡服务商应用未配置" };
            return new TemplateAppIdLookup { QueryFailed = false, AppId = auth == null ? string.Empty : auth.AuthAppId, Error = string.Empty };
        }

        #endregion

        #region { 支付宝开卡 }

        /// <summary>
        /// 支付宝开卡回调
        /// </summary>
        /// <returns></returns>
        public async Task<EnvelopeResult> OpenCardFromAliAsync()
        {
            try
            {
                var outString = System.Web.HttpContext.Current.GetValue("out_string");
                var mallID = 0L;
                var busSourceID = 0;
                var busSourceData = string.Empty;
                var dataSource = DataSource.MiniAliPay;
                var loginType = 2;
                var useRiskControl_int = 0;
                var useRiskControl = false;
                var tdblackBox = "";
                if (outString.IsTruthy())
                {

                    var ourStringArr = HttpUtility.UrlDecode(outString).Split('$');
                    mallID = long.TryParse(ourStringArr[0], out mallID) ? mallID : 0L;
                    if (ourStringArr.Length > 1)
                    {
                        busSourceID = int.TryParse(ourStringArr[1], out busSourceID) ? busSourceID : 0;
                    }

                    busSourceData = ourStringArr.Length > 2 ? ourStringArr[2] : string.Empty;
                    if (ourStringArr.Length > 3)
                    {
                        dataSource = (DataSource)(int.TryParse(ourStringArr[3], out var dataSourceVal) ? dataSourceVal : 0);
                    }
                    if (ourStringArr.Length > 4)
                    {
                        loginType = int.TryParse(ourStringArr[4], out loginType) ? loginType : 0;
                        useRiskControl_int = int.TryParse(ourStringArr[5], out useRiskControl_int) ? useRiskControl_int : 0;
                        useRiskControl = useRiskControl_int == 1;
                        tdblackBox = ourStringArr[6];
                    }
                }

                var request = new AlipayOpenCardRequest
                {
                    Scope = System.Web.HttpContext.Current.GetValue("scope"),
                    AppID = System.Web.HttpContext.Current.GetValue("app_id"),
                    AuthCode = System.Web.HttpContext.Current.GetValue("auth_code"),
                    RequestID = System.Web.HttpContext.Current.GetValue("request_id"),
                    MallID = mallID,
                    BusinessSourceID = busSourceID > 0 ? busSourceID : AlipayBusinessSourceID,
                    BusinessSourceData = busSourceData,
                    DataSource = dataSource != 0 ? dataSource : DataSource.MiniAliPay,
                    LoginType = loginType,
                    UseRiskControl = useRiskControl,
                    TDBlackBox = tdblackBox,
                };
                TracingHelper.AddTraceLogsExtensions("scope", System.Web.HttpContext.Current.GetValue("scope"));

                if (request.IsInvalid())
                {
                    return EnvelopeResult.Of(CodeEnum.ParamsError);
                }

                var result = await OpenCardAsync(request);
                return EnvelopeResult.Of(result.Code, $"[支付宝远程开卡回调]{result.Message}");
            }
            catch (Exception e)
            {
                if (e is UserRiskControlException)
                {
                    //黑名单拦截异常，全局会捕获，并特殊处理
                    throw;
                }
                if(e is RiskCenterException)
                {
                    //风控中心异常，全局会捕获，并特殊处理
                    throw;
                }
                return EnvelopeResult.Of(CodeEnum.Fail, $"{e.Message}, {e.StackTrace}");
            }
        }

        /// <summary>
        /// 支付宝开卡接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<Service.ContractModel.UserLoginCModel>> OpenCardAsync(AlipayOpenCardRequest request)
        {
            var result = EnvelopeResult<Service.ContractModel.UserLoginCModel>.Empty();
            // 根据auth_code获取支付宝用户信息
            var resToken = await GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
            var openId = string.Empty;
            var accessToken = string.Empty;
            if (resToken.IsNotSuccess())
            {
                // 从access_token新表尝试先获取
                var userSnsTokenRequest = new GetUserSNSTokenRequest()
                {
                    APPID = request.AppID,
                    AuthCode = request.AuthCode,
                    MallID = request.MallID,
                    SNSType = SNSType.AliPay
                };
                var userToken = await Service.Client.APIClient.GetInstance.GetUserSNSTokenAsync(userSnsTokenRequest);
                if (userToken.IsNotSuccess() || userToken.Data == null || userToken.Data.AccessToken.IsFalsy())
                {
                    return result.With(resToken);
                }
                openId = userToken.Data.OpenID;
                accessToken = userToken.Data.AccessToken;
            }
            else
            {
                openId = resToken.Data.openid;
                accessToken = resToken.Data.access_token;
            }


            if (request.IsContainsAutoIntegralAuth())
            {
                var autoIntegralRequest = new AliPayAutoIntegralAuthRequest()
                {
                    Header = request.Header,
                    AppID = request.AppID,
                    MallID = request.MallID,
                    OpenID = openId,
                    UserID = 0L
                };
                await Service.Client.APIClient.GetInstance.AutoIntegralAuthAsync(autoIntegralRequest);
            }

            // 获取领卡信息
            var aliResponse = GetCardActivateFromQuery(request.MallID, request.RequestID, request.AppID, accessToken);
            if (aliResponse.IsNotSuccess())
            {
                return result.With(aliResponse.Code.GetValue(), aliResponse.Message);
            }

            // 手机号解析
            var mobile = AlipayCloudMallUtil.GetMobile(aliResponse.Data, string.Empty);
            if (mobile.IsFalsy())
            {
                return result.With(CodeEnum.UserMobileNotExist);
            }

            // 解析用户信息
            var userInfo = AlipayCloudMallUtil.GetUserInfo(aliResponse.Data);

            #region { user.service改造后的逻辑 }

            // 查找手机号是否存在
            var userResult = await Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                Header = request.Header,
                MallID = request.MallID,
                Mobile = mobile
            });

            // 风控中心拦截（登录）
            int verifyType = 1;
            if (request.UseRiskControl && request.LoginType != 3)
            {
                var userId = userResult.IsSuccess() && userResult.Data != null ? userResult.Data.ID : 0; 

                var riskParam = new RiskCheckParam();
                riskParam.MallId = request.MallID;
                riskParam.UserId = userId.ToString();
                riskParam.Phone = mobile;
                riskParam.BusinessScene = request.LoginType == 1 ? "LOGIN_SILENT" : "LOGIN_ONE_CLICK";
                try
                {
                    var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, null, 1, openId, 1, true, request.TDBlackBox, SNSType.AliPay);
                    verifyType = checkRiskV2Res?.Data?.VerifyType ?? 1;
                }
                catch (Exception ex) {
                    //因为这个接口是提供给支付宝回调的，而支付宝回调后无法将黑名单拦截的错误码透传给前端，所以这里需要改造为redis缓存方式
                    //用户黑名单拦截后会抛出异常，此处进行捕获，但是不抛出，将错误记录到redis cache
                    if (ex is RiskCenterException && string.IsNullOrEmpty(openId) == false)
                    {
                        RiskCenterException exception = (RiskCenterException)ex;

                        await RiskCenterCache.Instance.SetByOpenIDAsync(request.MallID, openId, 
                            JsonConvert.SerializeObject(new RiskCenterException(exception.Code, exception.Message, openId)));

                        return result.WithOK();
                    }
                }
            }

            // 如果存在，则尝试登录（登录中会重建UserSNS关系，并在有猫酷卡情况下当支付宝卡不对则删除现有支付宝卡及重建支付宝卡）
            if (userResult.IsSuccess())
            {
                //因为这个接口是提供给支付宝回调的，而支付宝回调后无法将黑名单拦截的错误码透传给前端，所以这里需要改造为redis缓存方式
                try
                {
                    UserRiskControlUtil.InterceptLogin(request.MallID, mobile, (int)SNSType.AliPay,true);
                }
                catch (Exception ex)
                {
                    //黑名单拦截后会抛出异常，此处进行捕获，但是不抛出，将错误记录到redis cache
                    if (ex is UserRiskControlException && string.IsNullOrEmpty(openId) == false)
                    {
                        UserRiskControlException exception = (UserRiskControlException)ex;

                        await BlackUserCache.Instance.SetAsync(request.MallID, openId, JsonConvert.SerializeObject(new UserResikControlCModel() { InterceptCode = exception.InterceptCode, ServiceMobile = exception.ServiceMobile }));

                        return result.WithOK();
                    }

                }

                var resUser = await GetUserLoginCModelResponseAsync(request.MallID, mobile, openId, accessToken, isLoginIntercept:false);
                // 如果用户已冻结，则直接返回，不创建用户
                if (resUser.Code == CodeEnum.UserIsFreezeForLogin.GetValue())
                {
                    // TODO：冻结用户情况下生成
                    await PostUserAsync(request.MallID, userInfo, mobile, openId, userResult.Data.ID, dataSource: request.DataSource);
                    return result.With(resUser);
                }
                if (resUser.IsSuccess())
                {
                    // 更新用户信息，若前面已调用则不再次请求
                    await PostUserAsync(request.MallID, userInfo, mobile, openId, resUser.Data.UID, dataSource: request.DataSource);
                    result.Data = resUser.Data;

                    var notifyResult = await OnlyOpenAlipayCardAsync(request, resUser.Data.UID, openId, accessToken);
                    if (notifyResult.IsNotSuccess())
                        return result.With(notifyResult);

                    // 无猫酷卡则需要单独开卡（包含支付宝卡）
                    var mallCardStatusRequest = AlipayOpenCardStatusRequest.Of(request.MallID, resUser.Data.UID, openId, mobile);
                    mallCardStatusRequest.Header = request.Header;
                    var statusResult = GetMallCardStatusResponseV2(mallCardStatusRequest, accessToken);

                    // 有猫酷卡则直接返回
                    if (statusResult.Data?.IsMember == true)
                    {
                        return result.With(statusResult.Code, statusResult.Message);
                    }

                    var openOrBindCardResult = await OpenOrBindCardAsync(request, accessToken, mobile, userInfo, openId, resUser.Data.UID);
                    return result.With(openOrBindCardResult);
                }

                return result.With(resUser);
            }

            //因为这个接口是提供给支付宝回调的，而支付宝回调后无法将黑名单拦截的错误码透传给前端，所以这里需要改造为redis缓存方式
            try
            {
                UserRiskControlUtil.InterceptRegister(request.MallID, mobile, (int)SNSType.AliPay,true);
            }
            catch (Exception ex)
            {
                //黑名单拦截后会抛出异常，此处进行捕获，但是不抛出，将错误记录到redis cache
                if (ex is UserRiskControlException && string.IsNullOrEmpty(openId)==false)
                {
                    UserRiskControlException exception = (UserRiskControlException)ex;

                    await BlackUserCache.Instance.SetAsync(request.MallID, openId, JsonConvert.SerializeObject(new UserResikControlCModel() { InterceptCode = exception.InterceptCode, ServiceMobile = exception.ServiceMobile }));

                    return result.WithOK();
                }

            }

            // 登录失败则新增用户并登录
            var postUserResult = await PostUserAsync(request.MallID, userInfo, mobile, openId, 0, request.BusinessSourceID, request.BusinessSourceData, request.DataSource);
            if (postUserResult.IsNotSuccess())
            {
                return result.With(postUserResult);
            }

            var loginAgainResult = await GetUserLoginCModelResponseAsync(request.MallID, mobile, openId, accessToken);
            if (loginAgainResult.IsNotSuccess())
            {
                return result.With(loginAgainResult);
            }

            result.Data = loginAgainResult.Data;

            var notifyAgainResult = await OnlyOpenAlipayCardAsync(request, loginAgainResult.Data.UID, openId, accessToken);
            if (notifyAgainResult.IsNotSuccess())
                return result.With(notifyAgainResult);

            // 获取用户状态
            var mallCardStatusRequestAgain = AlipayOpenCardStatusRequest.Of(request.MallID, loginAgainResult.Data.UID, openId, mobile);
            mallCardStatusRequestAgain.Header = request.Header;
            var statusResultAgain = GetMallCardStatusResponseV2(mallCardStatusRequestAgain, accessToken);

            // 有猫酷卡则直接返回
            if (statusResultAgain.Data?.IsMember == true)
            {
                return result.With(statusResultAgain.Code, statusResultAgain.Message);
            }

            #endregion

            // 无猫酷卡则需要单独开卡（包含支付宝卡）
            var openOrBindCardResultAgain = await OpenOrBindCardAsync(request, accessToken, mobile, userInfo, openId, loginAgainResult.Data.UID);
            return result.With(openOrBindCardResultAgain);
        }

        private async Task<Service.ContractModel.ResponseModel> OnlyOpenAlipayCardAsync(AlipayOpenCardRequest request, long userID, string openId, string accessToken)
        {
            var userSnsInfoRequest = new GetUserSNSInfoRequest()
            {
                MallID = request.MallID,
                UserID = userID,
                OpenID = openId,
                SNSType = SNSType.AliPay
            };
            var userSnsInfo = await Service.Client.APIClient.GetInstance.GetUserSNSInfoAsync(userSnsInfoRequest);
            if (userSnsInfo.IsNotSuccess() || userSnsInfo.Data?.OpenID != openId)
                return new Service.ContractModel.ResponseModel { Code = -1, Message = "当前支付宝绑定已变化，请重新授权开卡" };
            return await MallCardNotifyAsync(request, userID, openId, accessToken);
        }

        /// <summary>
        /// 开卡 或 绑卡
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="mobile"></param>
        /// <param name="userInfo"></param>
        /// <param name="openId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardAsync(AlipayOpenCardRequest req, string accessToken, string mobile, string userInfo, string openId, long userId)
        {
            var result = EnvelopeResult<OpenOrBindCardCModel>.Empty();
            var request = new ContractModel.MallCardPostRequest()
            {
                MallID = req.MallID,
                DataSource = req.DataSource,
                mcSetting = userInfo,
                OauthID = openId,
                SNSType = SNSType.AliPay,
                Access_Token = accessToken,
                Mobile = mobile,
                BusinessSourceID = req.BusinessSourceID,
                BusinessSourceData = req.BusinessSourceData
            };

            try
            {
                request.OauthID = Web.Util.XSSHelper.XSSFilter(request.OauthID);
                request.BusinessSourceData = Web.Util.XSSHelper.XSSFilter(request.BusinessSourceData);
                request.mcSetting = Web.Util.XSSHelper.XSSFilter(request.mcSetting);
                JsonConvert.DeserializeObject<MallCardCModelV2>(request.mcSetting);
            }
            catch (Exception ex)
            {
                return result.With(CodeEnum.ParamsError);
            }

            request.UID = userId;
            var resMC = await ModifyMallCardAsync(request);
            if (resMC.IsNotSuccess())
            {
                return result.With(resMC);
            }

            result.Data.UID = resMC.Data.UID;
            result.Data.Token = resMC.Data.Token;
            result.Data.ProjectType = resMC.Data.ProjectType;

            // 注册成功后返回的积分
            var reqBonus = new GetGainByBonusActionRquest()
            {
                MallID = request.MallID,
                BonusAction = BonusAction.NewUser
            };
            var resBonus = await Service.Client.APIClient.GetInstance.GetGainByBonusActionAsync(reqBonus);
            if (resBonus.IsNotSuccess() && resBonus.Code != 1002)
            {
                return result.With(resBonus);
            }

            result.Data.Bonus = resBonus.Data;
            return result;
        }

        /// <summary>
        /// 开通会员卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<EnvelopeResult<ContractModel.UserLoginCModel>> ModifyMallCardAsync(ContractModel.MallCardPostRequest request)
        {
            var result = EnvelopeResult<ContractModel.UserLoginCModel>.Empty();
            //验证用户是否已经存在会员
            var getUserRequest = new UserGetRequest
            {
                MallID = request.MallID
            };
            if (request.UID.IsTruthy())
            {
                getUserRequest.UID = request.UID;
            }
            else if (request.Mobile.IsFalsy()) // TODO: maybe is truthy?
            {
                getUserRequest.Mobile = request.Mobile;
            }

            var getUser = await Service.Client.APIClient.GetInstance.GetUserAsync(getUserRequest);
            if (IsValidateUser(request, getUser))
            {
                return result.With(-1, "参数不合法");
            }

            var postRequest = new MallCardPostRequestV2()
            {
                UserInfo = request.mcSetting,
                MallCardPostCModel = new MallCardPostCModel()
                {
                    ID = request.MallCardID,
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    OauthID = request.OauthID,
                    MiniOpenID = request.MiniOpenID,
                    UnionID = request.UnionID,
                    Access_Token = request.Access_Token,
                    SNSType = request.SNSType,
                    Pwd = request.Pwd,
                    RefID = request.RefID,
                    DataSource = request.DataSource,
                    UID = request.UID,
                    IsChangeCard = request.IsChangeCard,
                    InvitedUID = request.InvitedUID,
                    // IP = IP,
                    BusinessSourceID = request.BusinessSourceID,
                    BusinessSourceData = request.BusinessSourceData
                }
            };

            var resUser = await Service.Client.APIClient.GetInstance.PostMallCardAsync(postRequest);
            if (resUser.IsNotSuccess())
            {
                return result.With(resUser);
            }
            result.Code = resUser.Code;
            result.Data.Token = resUser.Data.Token;
            result.Data.ProjectType = resUser.Data.ProjectType;
            result.Data.UID = resUser.Data.UID;
            result.Data.MallID = resUser.Data.MallID;
            return result;
        }

        private static bool IsValidateUser(ContractModel.MallCardPostRequest request, Service.ContractModel.UserGetResponse getUser)
        {
            return getUser != null
                   && getUser.IsSuccess()
                   && getUser.Data != null
                   && getUser.Data.Status == Status.Normal
                   && getUser.Data.Mobile.IsTruthy()
                   && request.Mobile.IsTruthy()
                   && getUser.Data.Mobile != request.Mobile;
        }

        /// <summary>
        /// 开通支付宝卡
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <param name="openId"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> MallCardNotifyAsync(AlipayOpenCardRequest request, long userId, string openId, string accessToken)
        {
            var notifyRequest = new MallCardNotifyRequest
            {
                Header = request.Header,
                Act = 1,
                MallID = request.MallID,
                OpenID = openId,
                AuthToken = accessToken,
                SNSType = SNSType.AliPay,
                UserID = userId,
                RefID = string.IsNullOrWhiteSpace(request.RequestID) ? null : "ALI_H5:" + request.RequestID
            };
            return await Service.Client.APIClient.GetInstance.MallCardNotifyAsync(notifyRequest);
        }

        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userInfo"></param>
        /// <param name="mobile"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        private async Task<ClientUser.Service.ContractModel.ResponseModel> PostUserAsync(long mallId, string userInfo, string mobile, string openId, long userID, int businessSourceID = AlipayBusinessSourceID, string businessSourceData = "", DataSource dataSource = DataSource.MiniAliPay, string ip = "")
        {
            var addUserRequest = new UserPostRequestV2
            {
                UserPostCModel = new UserPostCModel
                {
                    ID = userID,
                    MallID = mallId,
                    Mobile = mobile,
                    OpenID = openId,
                    SNSType = SNSType.AliPay,
                    DataSource = dataSource,
                    BusinessSourceID = businessSourceID,
                    BusinessSourceData = businessSourceData,
                    IP = ip,
                },
                UserInfo = userInfo
            };
            return await Service.Client.APIClient.GetInstance.PostUserV2Async(addUserRequest);
        }

        /// <summary>
        /// 用户手机号登录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mobile"></param>
        /// <param name="openId"></param>
        /// <param name="accessToken"></param>
        /// <param name="lightUID"></param>
        /// <returns></returns>
        private async Task<Service.ContractModel.UserLoginCModelResponse> GetUserLoginCModelResponseAsync(long mallId, string mobile, string openId, string accessToken, string lightUID = "", bool useComponent = false,bool isLoginIntercept=true,bool isTd=false,DateTime? createTime=null, string nickName = "", DateTime? birthDay = null, string ip = "")
        {
            if (isLoginIntercept)
            {
                UserRiskControlUtil.InterceptLogin(mallId, mobile, (int)SNSType.AliPay, useComponent);
            }

            //铜盾风险验证
            if (isTd)
            {
                TDIdentifyUtil.Intercept(mallId, mobile, 2, createTime!=null? createTime.Value: DateTime.Now,nickName:nickName,birthDay:birthDay);
            }

            var loginRequest = new UserLoginCModelRequest
            {
                MallID = mallId,
                Mobile = mobile,
                LoginType = LoginType.Other,
                SNSType = SNSType.AliPay,
                OauthID = openId,
                AuthToken = accessToken,
                LightUID = lightUID,
                IP = ip
            };
            return await Service.Client.APIClient.GetInstance.LoginAsync(loginRequest);
        }

        #endregion

        #region { 查询开卡状态 }

        /// <summary>
        /// 查询用户开卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<AlipayOpenCardStatusData>> GetOpenCardStatusAsync(AlipayOpenCardStatusRequest request)
        {
            var result = EnvelopeResult<AlipayOpenCardStatusData>.Empty();
            var statusResult = GetMallCardStatusResponseV2(request);
            if (statusResult.IsNotSuccess())
            {
                return result.With(statusResult);
            }

            result.Data.IsMember = statusResult.Data.IsMember;
            result.Data.IsISVMemberNormal = statusResult.Data.IsISVMemberNormal;
            result.Data.OnceExistISVMember = statusResult.Data.OnceExistISVMember;

            if (!statusResult.Data.IsISVMemberNormal)
            {
                var asyncRequest = new GetAsyncOpenCardRequest()
                {
                    Header = request.Header,
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    UserID = request.UID
                };
                var asyncResult = await Service.Client.APIClient.GetInstance.GetAsyncOpenCardAsync(asyncRequest);
                if (asyncResult.IsNotSuccess())
                {
                    return result.With(asyncResult);
                }
                if (asyncResult.IsSuccess() && asyncResult.Data?.SyncState == SyncState.Success)
                {
                    statusResult = GetMallCardStatusResponseV2(request);
                    if (statusResult.IsSuccess())
                    {
                        result.Data.IsMember = statusResult.Data.IsMember;
                        result.Data.IsISVMemberNormal = statusResult.Data.IsISVMemberNormal;
                        result.Data.OnceExistISVMember = statusResult.Data.OnceExistISVMember;
                    }
                }

                result.Data.SyncState = asyncResult.Data?.SyncState ?? SyncState.NotExis;
            }

            if (result.Data.IsISVMemberNormal)
            {
                result.Data.SyncState = SyncState.Success;
                // 1. 获取支付宝会员卡号
                var cardNo = await getCardNoAsync(request.MallID, request.UID);
                // 2. 获取支付宝会员卡详情页链接
                result.Data.SchemaUrl = await getCardDetailUrlAsync(cardNo, request.MallID, request.OpenID);
                if (result.Data.SchemaUrl.IsTruthy())
                {
                    try
                    {
                        var uri = new Uri(result.Data.SchemaUrl);
                        result.Data.PassID = HttpUtility.ParseQueryString(uri.Query).Get("p");
                    }
                    catch
                    {
                    }
                }
            }

            return result.WithOK();
        }

        /// <summary>
        /// 获取会员卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <param name="authToken">猫酷集团商场激活会员卡后支付宝开卡时需要必传</param>
        /// <returns></returns>
        private static GetMallCardStatusResponseV2 GetMallCardStatusResponseV2(AlipayOpenCardStatusRequest request, string authToken = "")
        {
            var req = new GetMallCardStatusRequest()
            {
                Header = request.Header,
                MallID = request.MallID,
                OauthID = request.OpenID,
                SNSType = SNSType.AliPay,
                UserID = request.UID
            };

            return Service.Client.APIClient.GetInstance.GetMallCardStatusV2(req);
        }

        #endregion

        #region { 用户自动积分授权成功 }

        /// <summary>
        /// 自动积分授权成功通知
        /// </summary>
        /// <returns></returns>
        public async Task<EnvelopeResult> AutoIntegralAuthAsync(AutoIntegralAuthRequest request)
        {
            var result = EnvelopeResult.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            var autoIntegralRequest = new AliPayAutoIntegralAuthRequest()
            {
                Header = request.Header,
                AppID = request.AppID,
                MallID = request.MallID,
                OpenID = request.OpenID,
                UserID = request.UID
            };
            var autoIntegralResult = await Service.Client.APIClient.GetInstance.AutoIntegralAuthAsync(autoIntegralRequest);
            return result.With(autoIntegralResult);
        }

        #endregion

        #region { 用户自动积分授权查询 }

        /// <summary>
        /// 支付宝自动积分授权查询
        /// </summary>
        /// <returns></returns>
        public async Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQueryAsync(AutoIntegralQueryRequest request)
        {
            var result = EnvelopeResult<AutoIntegralQueryData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            var autoIntegralRequest = new GetAliPayAutoIntegralAuthRequest()
            {
                Header = request.Header,
                AppID = request.AppID,
                MallID = request.MallID,
                OpenID = request.OpenID
            };
            var autoIntegralResult = await Service.Client.APIClient.GetInstance.GetAutoIntegralAuthAsync(autoIntegralRequest);
            result.Data.IsAuthorized = autoIntegralResult.Data?.AppID == request.AppID;
            return result.With(autoIntegralResult);
        }

        #endregion

        #region { 注册即登录（经典开卡） }

        /// <summary>
        /// 注册即登录（经典开卡）
        /// </summary>
        /// <returns></returns>
        public async Task<EnvelopeResult<AlipayLoginData>> RegisterIsLoginAsync(AlipayRegisterIsLoginRequest request, bool isTd = false)
        {
            var result = EnvelopeResult<AlipayLoginData>.Empty();
            if (!request.IsValid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            if (!request.IsValidLoginType())
            {
                return result.With(-1, "登录方式不支持");
            }

            //获取用户请求IP
            request.IP = GetIPUtil.GetUserIPByDefault(request.IP);

            //标记是否来自组件(特征：手机号进行了加密，需要解密)
            bool useComponent = false;
            if (request.LoginType == LoginType.Other)
            {
                var aesResponse = await OPService.Client.APIClient.GetInstance.AesDencryptAsync(request.ToAliAesDencryptRequest());
                if (!aesResponse.IsSuccess())
                {
                    return result.With(aesResponse.Code.GetValue(), aesResponse.Message);
                }

                var mobileResponse = JsonConvert.DeserializeObject<AlipayGetPhoneNumberData>(aesResponse.Data);
                if (!mobileResponse.IsSuccess())
                {
                    return result.With(-1, mobileResponse.ToString());
                }

                request.Mobile = mobileResponse.Mobile; // 使用解密后的手机号重新赋值
                useComponent = true;
            }

            if (request.LoginType == LoginType.VCode) // 验证短信验证码
            {
                var checkCodeResponse = await CheckCodeAsync(request.ToVerSMSCodeRequest());
                if (checkCodeResponse.IsNotSuccess())
                {
                    return result.With(checkCodeResponse);
                }
            }

            // 查找手机号是否存在
            var user = await Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = request.MallID,
                Mobile = request.Mobile
            });
            // 如果用户已冻结，则直接返回，不创建用户
            if (user.Code == CodeEnum.UserIsFreezeForLogin.GetValue())
            {
                return result.With(user);
            }

            // 风控中心拦截
            int verifyType = 1;
            if (request.UseRiskControl)
            {
                var riskParam = new RiskCheckParam();
                riskParam.MallId = request.MallID;
                riskParam.UserId = user.IsSuccess() && user.Data != null ? user.Data.ID.ToString() : "";
                riskParam.Phone = request.Mobile;
                riskParam.BusinessScene = (user.IsSuccess() && user.Data != null)?(request.LoginType == LoginType.VCode? "LOGIN_SMS_CODE" : "LOGIN_ONE_CLICK"): "REGISTER";
                var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1,"",1,false,"", SNSType.AliPay);
                verifyType = checkRiskV2Res?.Data?.VerifyType ?? 1;
            }

            // 如果用户存在则登录
            if (user.IsSuccess())
            {
                var createTime = user.Data != null ? user.Data.CreateTime : DateTime.Now;
                var nickName = user.Data != null ? user.Data.NickName : "";
                var birthDay = user.Data != null ? user.Data.Birthday : null;
                var loginResponse = await GetUserLoginCModelResponseAsync(request.MallID, request.Mobile, request.OpenID, string.Empty, request.LightUID, useComponent,isTd:isTd,createTime: createTime,nickName: nickName,birthDay:birthDay, ip:request.IP);
                // 如果用户登录失败
                if (loginResponse.IsNotSuccess())
                {
                    return result.With(loginResponse);
                }

                result.Data = AlipayLoginData.From(loginResponse.Data, request.OpenID);
                result.Data.Mobile = request.Mobile;
                result.Data.SignID = AesOpenIdUtil.FromDecrypt(request.OpenID).EncryptID;
                if (request.UseRiskControl && verifyType == 1)
                {
                    await riskDispositionService.NotifyAllowed(request.MallID, request.Mobile);
                }
                return result.With(loginResponse);
            }

            // 否则进入创建用户并登录
            UserRiskControlUtil.InterceptRegister(request.MallID, request.Mobile, (int)SNSType.AliPay, useComponent);
            if (isTd)
            {
                TDIdentifyUtil.Intercept(request.MallID, request.Mobile, 1, DateTime.Now);
            }

            var postUserResult = await PostUserAsync(request.MallID, string.Empty, request.Mobile, request.OpenID, 0, request.BusinessSourceID, request.BusinessSourceData, request.DataSource, ip: request.IP);
            if (postUserResult.IsNotSuccess())
            {
                return result.With(postUserResult);
            }

            var loginResult = await GetUserLoginCModelResponseAsync(request.MallID, request.Mobile, request.OpenID, string.Empty, request.LightUID, useComponent,isTd: isTd,createTime:DateTime.Now, ip:request.IP);
            if (loginResult.IsNotSuccess())
            {
                return result.With(loginResult);
            }

            result.Data = AlipayLoginData.From(loginResult.Data, request.OpenID);
            result.Data.Mobile = request.Mobile;
            result.Data.SignID = AesOpenIdUtil.FromDecrypt(request.OpenID).EncryptID;
            if (request.UseRiskControl && verifyType == 1)
            {
                await riskDispositionService.NotifyAllowed(request.MallID, request.Mobile);
            }
            return result.WithOK();
        }

        public async Task<EnvelopeResult<AlipayMallIDData>> GetAlipayMallIDAsync(AlipayMallIDRequest request)
        {
            var result = EnvelopeResult<AlipayMallIDData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }
            var opRequest = new GetAlipayMallIDByMallIDRequest()
            {
                MallID = request.MallID,
                PlatForm = PlatForm.Ali
            };
            var response = await OPService.Client.APIClient.GetInstance.GetAlipayMallIDByMallIDAsync(opRequest);
            if (response.IsNotSuccess())
            {
                return result.With(response.Code.GetValue(), response.Message);
            }

            result.Data.AlipayMallID = response.Data;
            return result.WithOK();
        }

        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<EnvelopeResult> CheckCodeAsync(VerSMSCodeRequest request)
        {
            var result = EnvelopeResult.Empty();
            //验证参数
            if (request.MallID.IsFalsy() || request.Mobile.IsFalsy() || request.VCode.IsFalsy() || request.SMSType <= 0)
            {
                return result.With(CodeEnum.ParamsError);
            }

            //验证短信验证码
            //10008压测专用
            if (request.MallID == 10008 && request.VCode == "123456")
            {
                return result.WithOK();
            }

            var resCode = await Service.Client.APIClient.GetInstance.VerSMSCodeAsync(request);
            return result.With(resCode);
        }

        #endregion

        #region { 获取支付宝登录相关信息 }

        /// <summary>
        /// 获取支付宝用户Token信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="authCode"></param>
        /// <param name="appId">支付宝小程序等app_id</param>
        /// <returns></returns>
        private async Task<EnvelopeResult<UserTokenModel>> GetUserTokenAsync(long mallId, string authCode, string appId)
        {
            var reqToken = new UserTokenPostRequest()
            {
                MallID = mallId,
                PlatForm = OPService.Enum.PlatForm.Ali,
                code = authCode,
                AppId = appId ?? string.Empty
            };
            var result = await OPService.Client.APIClient.GetInstance.GetUserTokenAsync(reqToken);
            if (result.IsSuccess())
            {
                var notifyRequest = new UserSNSTokenNotifyRequest()
                {
                    APPID = reqToken.AppId,
                    AccessToken = result.Data.access_token,
                    MallID = reqToken.MallID,
                    OpenID = result.Data.openid,
                    SNSType = SNSType.AliPay,
                    UserID = 0L,
                    AuthCode = authCode
                };
                await Service.Client.APIClient.GetInstance.UserSNSTokenNotifyAsync(notifyRequest);
            }

            return EnvelopeResult<UserTokenModel>.Of(result);
        }

        /// <summary>
        /// 根据支付宝OpenID登录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="openId"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        private static async Task<LoginAliPayMiniResponse> LoginByAlipayAsync(AlipayLoginRequest request, string openId, string accessToken)
        {
            var spec = new LoginAliPayMiniRequest()
            {
                MallID = request.MallID,
                AccessToken = accessToken,
                MiniOpenID = openId,
                AppID = request.AppID,
                Header = request.Header,
                LightUID = request.LightUID,
                IP = GetIPUtil.GetUserIPByDefault(request.IP)
            };
            var configRequest = new GetAppIdRequest()
            {
                Header = request.Header,
                MallID = request.MallID,
                PlatForm = OPService.Enum.PlatForm.Ali,
                AppType = 0
            };
            var configResult = await OPService.Client.APIClient.GetInstance.GetAppIDAsync(configRequest);
            if (configResult.IsSuccess())
            {
                spec.AppID = configResult.Data;
            }
            return await Service.Client.APIClient.GetInstance.LoginAliPayMiniAsync(spec);
        }

        #endregion

        #region { 查询支付宝领卡信息 }

        /// <summary>
        /// 查询支付宝领卡信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="requestId"></param>
        /// <param name="appId">支付宝小程序等app_id</param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        private AliResponseModel<string> GetCardActivateFromQuery(long mallId, string requestId, string appId, string accessToken)
        {
            var templateId = GetTemplateId(mallId);

            var request = new AliExtRequest
            {
                BizContent = AlipayActivateFromQueryBizContent.Of(templateId, requestId).ToJson(),
                MallID = mallId,
                PlatForm = OPService.Enum.PlatForm.Ali,
                AuthToken = accessToken,
                AppId = appId ?? string.Empty
            };
            return OPService.Client.APIClient.GetInstance.CardActivateformQuery(request);
        }

        #endregion

        #region { 获取支付宝领卡相关信息 }

        /// <summary>
        /// 获取支付宝领卡地址
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appId">支付宝小程序等app_id</param>
        /// <param name="callbackUrl"></param>
        /// <returns></returns>
        private AliResponseModel<string> GetAlipayCardActivateUrl(AlipayActivateUrlApplyRequest request)
        {
            var templateId = GetTemplateId(request.MallID);

            // 如果是支付宝云Mall会员，则需要单独获取会员卡领卡链接 https://docs.open.alipay.com/api_5/alipay.marketing.card.activateurl.apply
            var businessSourceData = (request.BusinessSourceData ?? string.Empty).Replace('$', '_');
            if (request.DataSource == 0)
            {
                request.DataSource = DataSource.MiniAliPay;
            }
            var outString = $"{request.MallID}${request.BusinessSourceID}${businessSourceData}${request.DataSource.GetValue()}${request.LoginType}${request.UseRiskControl}${request.TDBlackBox}";
            var aliRequest = new AliRequest
            {
                BizContent = AlipayActivateUrlApplyBizContent.Of(templateId, request.CallbackUrl, outString).ToJson(),
                MallID = request.MallID,
                PlatForm = OPService.Enum.PlatForm.Ali,
                AppId = request.AppID ?? string.Empty,
            };
            return OPService.Client.APIClient.GetInstance.CardActivateurlApply(aliRequest);
        }

        /// <summary>
        /// 获取支付宝会员卡模版ID
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private static string GetTemplateId(long mallId)
        {
            var request = new GetMemberCardConfigSNSRequest
            {
                MallID = mallId,
                SNSType = SNSType.AliPay
            };
            var response = Service.Client.APIClient.GetInstance.GetMemberCardConfigSNS(request);

            if (!response.Data.Any())
            {
                return string.Empty;
            }

            if (response.Data.Any(x => x.IsDefault))
            {
                return response.Data.FirstOrDefault(x => x.IsDefault)?.RefID ?? string.Empty;
            }

            return response.Data.FirstOrDefault()?.RefID ?? string.Empty;
        }

        #endregion

        #region { 获取支付宝卡详情链接和参数 }

        /// <summary>
        /// 获取支付宝卡链接
        /// </summary>
        /// <param name="cardNo"></param>
        /// <param name="mallId"></param>
        /// <param name="openId"></param>
        /// <returns></returns>
        private async Task<string> getCardDetailUrlAsync(string cardNo, long mallId, string openId)
        {
            var bizContent = new
            {
                target_card_no_type = "BIZ_CARD",
                target_card_no = cardNo,
                card_user_info = new
                {
                    user_uni_id = openId,
                    user_uni_id_type = "UID"
                }
            };
            var aliRequest = new AliRequest
            {
                BizContent = JsonConvert.SerializeObject(bizContent),
                MallID = mallId,
                PlatForm = OPService.Enum.PlatForm.Ali
            };
            var aliResponse = await OPService.Client.APIClient.GetInstance.CardQueryAsync(aliRequest);
            if (aliResponse.IsSuccess() && aliResponse.Data != null && aliResponse.Data.SchemaUrl.IsTruthy())
            {
                return aliResponse.Data.SchemaUrl;
            }

            return string.Empty;
        }

        private async Task<string> getCardNoAsync(long mallId, long userId)
        {
            var request = new GetMallCardSNSRequest()
            {
                MallID = mallId,
                UserID = userId,
                SNSType = SNSType.AliPay
            };
            var response = await Service.Client.APIClient.GetInstance.GetMallCardSNSAsync(request);
            if (response.IsNotSuccess())
            {
                return string.Empty;
            }

            return response?.Data?.RefID ?? string.Empty;
        }

        #endregion
    }
}
