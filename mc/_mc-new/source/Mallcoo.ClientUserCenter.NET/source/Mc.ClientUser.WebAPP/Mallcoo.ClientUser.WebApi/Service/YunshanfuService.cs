using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Yunshanfu;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Enum;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.OPService.ContractModel;
using System.Reflection;
using PlatForm = Mc.OPService.Enum.PlatForm;

namespace Mc.ClientUser.API.HostCore
{
    public class YunshanfuService : IYunshanfuService
    {
        private readonly SNSType _snsTypeDefault;
        private readonly PlatForm _plateFormDefault;
        private readonly DataSource _dataSourceDefault;

        private readonly IMallConfigRepo _mallConfigRepo;
        private readonly IOPServiceProxy _opServiceProxy;
        private readonly IUserServiceProxy _userServiceProxy;

        public YunshanfuService(IOPServiceProxy opServiceProxy = null
            , IUserServiceProxy userServiceProxy = null
            , IMallConfigRepo mallConfigRepo = null)
        {
            _snsTypeDefault = SNSType.Yunshanfu;
            _plateFormDefault = PlatForm.YunShanFu;
            _dataSourceDefault = DataSource.Yunshanfu;

            _mallConfigRepo = mallConfigRepo ?? RepositoryContainer.Resolve<MallConfigRepo>();
            _opServiceProxy = opServiceProxy ?? new OPServiceProxy(_plateFormDefault);
            _userServiceProxy = userServiceProxy ?? new UserServiceProxy(_snsTypeDefault);
        }

        public async Task<EnvelopeResult> AutoIntegralAuthAsync(AutoIntegralAuthRequest request)
        {
            var result = EnvelopeResult.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            if (request.AuthCode.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), $"{CodeEnum.ParamsError.GetDesc()}: AuthCode必填，否则无法激活用户授权");
            }

            // TODO: !!!重要!!! 云闪付的前端授权必须调用OP的/YunShanFu/User/GetUserToken接口才会生效
            // 获取云闪付用户信息
            var resToken = await GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
            if (resToken.IsNotSuccess())
            {
                return result.With(resToken);
            }

            if (request.OpenID != resToken.Data.openid)
            {
                return result.With(CodeEnum.ParamsError.GetValue(), $"{CodeEnum.ParamsError.GetDesc()}: 云闪付用户不匹配");
            }

            var proxyResult = await _userServiceProxy.SaveAutoIntegralAuthAsync(request.MallID, request.AppID, request.UID, request.OpenID);
            return result.With(proxyResult);
        }

        public async Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQueryAsync(AutoIntegralQueryRequest request)
        {
            var result = EnvelopeResult<AutoIntegralQueryData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            result.Data.IsAuthorized = await _userServiceProxy.IsAutoIntegralAuthAsync(request.MallID, request.AppID, request.OpenID);
            return result.WithOK();
        }

        /// <summary>
        /// 获取商场的云闪付AppID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<YunshanfuAppData>> GetAppIDAsync(YunshanfuAppRequest request)
        {
            var result = EnvelopeResult<YunshanfuAppData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            return await _opServiceProxy.GetAppConfigAsync(request.MallID);
        }

        public async Task<EnvelopeResult<YunshanfuLoginData>> LoginAsync(YunshanfuLoginRequest request)
        {
            var result = EnvelopeResult<YunshanfuLoginData>.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            if (!request.IsValidSign())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), "OpenID验签校验失败");
            }

            var accessToken = string.Empty;
            var openID = request.OpenID;
            if (request.AuthCode.IsTruthy())
            {
                // 获取云闪付用户信息
                var resToken = await GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
                if (resToken.IsNotSuccess())
                {
                    return result.With(resToken);
                }

                openID = resToken.Data.openid;
                accessToken = resToken.Data.access_token;
            }

            // 根据OpenID登录接口
            var loginResult = await _userServiceProxy.LoginByYunshanfuAsync(request.MallID, openID, accessToken,request.LightUID);
            if (loginResult.IsSuccess())
            {
                UserRiskControlUtil.InterceptLogin(request.MallID, loginResult.Data.Mobile, (int)SNSType.Yunshanfu);
                result.Data = YunshanfuLoginData.From(loginResult.Data, openID);
            }

            var lightUid = request.LightUID;
            if (request.LightUID.IsFalsy())
            {
                lightUid = await _userServiceProxy.GetLightUserIDAsync(request.MallID, openID, _dataSourceDefault);
            }

            result.Data.LightUID = lightUid;
            result.Data.OpenID = openID;
            result.Data.SignID = AesOpenIdUtil.FromDecrypt(openID).EncryptID;
            return result.With(loginResult);
        }

        public async Task<EnvelopeResult<YunshanfuLoginData>> RegisterIsLoginAsync(YunshanfuRegisterIsLoginRequest request)
        {
            var result = EnvelopeResult<YunshanfuLoginData>.Empty();
            if (!request.IsValid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            if (!request.IsValidLoginType())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), "登录方式不支持");
            }

            var isAutoIntegralAuth = false; // 是否自动积分授权（以云闪付获取正确手机号为准）
            if (request.LoginType == LoginType.Other)
            {
                // 先获取用户的OpenID和AccessToken
                var userTokenResponse = await GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
                if (userTokenResponse.IsNotSuccess())
                {
                    return result.With(userTokenResponse);
                }

                request.OpenID = userTokenResponse.Data.openid;
                var accessToken = userTokenResponse.Data.access_token;
                // 再根据OpenID和AccessToken获取用户手机号
                var mobileResponse = await _opServiceProxy.GetMobileAsync(request.MallID, request.OpenID, accessToken);
                if (mobileResponse.IsNotSuccess())
                {
                    return result.With(mobileResponse);
                }

                if (mobileResponse.Data.IsFalsy())
                {
                    return result.With(CodeEnum.ParamsError.GetValue(), "获取手机号失败");
                }
                isAutoIntegralAuth = true;
                request.Mobile = mobileResponse.Data; // 使用解密后的手机号重新赋值
            }

            if (request.LoginType == LoginType.VCode) // 验证短信验证码
            {
                var checkCodeResponse = await _userServiceProxy.CheckCodeAsync(request.MallID, request.Mobile, request.VCode);
                if (checkCodeResponse.IsNotSuccess())
                {
                    return result.With(checkCodeResponse);
                }
            }

            // 查找手机号是否存在
            var userResult = await _userServiceProxy.GetUserByMobileAsync(request.MallID, request.Mobile);
            if (userResult.Code == CodeEnum.UserIsFreezeForLogin.GetValue())
            {
                return result.With(userResult); // 如果用户已冻结，则直接返回，不创建用户
            }

            // 如果用户存在则登录
            if (userResult.IsSuccess())
            {
                UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)SNSType.Yunshanfu);
                result = await LoginByMobileAsync(request.MallID, request.Mobile, request.OpenID);
                if (result.IsSuccess() && result.Data.UID > 0  && isAutoIntegralAuth)
                {
                    await _userServiceProxy.SaveAutoIntegralAuthAsync(request.MallID, request.AppID, result.Data.UID, request.OpenID);
                }
                return result;
            }

            // 否则进入创建用户并登录
            var spec = new UserBaseInfoCreateSpec
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                OpenID = request.OpenID,
                LightUID = request.LightUID,
                DataSource = request.DataSource,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
            };

            UserRiskControlUtil.InterceptRegister(request.MallID, request.Mobile, (int)SNSType.Yunshanfu);
            var postUserResult = await _userServiceProxy.CreateUserByBaseAsync(spec);
            if (postUserResult.IsNotSuccess())
            {
                return result.With(postUserResult);
            }
            UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)SNSType.Yunshanfu);
            result = await LoginByMobileAsync(request.MallID, request.Mobile, request.OpenID,request.LightUID);
            if (result.IsSuccess() && result.Data.UID > 0 && isAutoIntegralAuth)
            {
                await _userServiceProxy.SaveAutoIntegralAuthAsync(request.MallID, request.AppID, result.Data.UID, request.OpenID);
            }
            return result;
        }

        public async Task<EnvelopeResult<YunshanfuUserTokenData>> GetUserTokenAsync(YunshanfuLoginRequest request)
        {
            var result = EnvelopeResult<YunshanfuUserTokenData>.Empty();
            if (request.IsInvalid() || request.AuthCode.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError);
            }

            // 根据auth_code获取支付宝用户信息
            var userTokenResponse = await GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
            if (userTokenResponse.IsNotSuccess())
            {
                return result.With(userTokenResponse);
            }

            result.Data.OpenID = userTokenResponse.Data.openid;
            result.Data.AccessToken = userTokenResponse.Data.access_token;
            if (userTokenResponse.Data.openid.IsTruthy())
            {
                result.Data.SignID = AesOpenIdUtil.FromDecrypt(userTokenResponse.Data.openid).EncryptID;
            }

            return result.WithOK();
        }

        public async Task<EnvelopeResult<YunshanfuOpenCardConfig>> GetOpenCardConfigAsync(GetMallConfigRequest request)
        {
            var result = EnvelopeResult<YunshanfuOpenCardConfig>.Empty();
            if (request.MallID.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError);
            }

            result.Data.IsSelected = await _mallConfigRepo.IsSupportedSnsTypeAsync(request.MallID, _snsTypeDefault);
            return result.WithOK();
        }

        public async Task<EnvelopeResult<YunshanfuOpenCardStatusData>> GetOpenCardStatusAsync(YunshanfuOpenCardStatusRequest request)
        {
            var result = EnvelopeResult<YunshanfuOpenCardStatusData>.Empty();
            var statusResult = await _userServiceProxy.GetMallCardStatusAsync(request.MallID, request.UID, request.OpenID);
            if (statusResult.IsNotSuccess())
            {
                return result.With(statusResult);
            }

            result.Data.IsMember = statusResult.Data.IsMember;
            result.Data.IsISVMemberNormal = statusResult.Data.IsISVMemberNormal;
            result.Data.OnceExistISVMember = statusResult.Data.OnceExistISVMember;

            if (!statusResult.Data.IsISVMemberNormal)
            {
                var asyncResult = await _userServiceProxy.GetAsyncOpenCardAsync(request.MallID, request.UID, request.Mobile);
                if (asyncResult.IsNotSuccess())
                {
                    return result.With(asyncResult);
                }

                if (asyncResult.IsSuccess() && asyncResult.Data?.SyncState == SyncState.Success)
                {
                    statusResult = await _userServiceProxy.GetMallCardStatusAsync(request.MallID, request.UID, request.OpenID);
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
            }

            return result.WithOK();
        }

        public async Task<EnvelopeResult<YunshanfuActivateUrlApplyData>> GetCardActivateUrlAsync(YunshanfuActivateUrlApplyRequest request)
        {
            var result = EnvelopeResult<YunshanfuActivateUrlApplyData>.Empty();

            // 从Service获取卡模板ID
            var templateResult = await _userServiceProxy.GetTemplateIDAsync(request.MallID);
            if (templateResult.IsNotSuccess())
            {
                return result.With(templateResult);
            }

            // 从OP获取领卡地址链接
            var templateID = templateResult.Data;
            var cardActivateUrlResult = await _opServiceProxy.GetCardActivateUrlApplyAsync(request.MallID, templateID);
            if (cardActivateUrlResult.IsNotSuccess())
            {
                return result.With(cardActivateUrlResult);
            }
            result.Data.CardActivateUrl = cardActivateUrlResult.Data;
            return result.WithOK();
        }

        public async Task<EnvelopeResult> CardActivateAsync(YunshanfuCardActivateRequest request)
        {
            var result = EnvelopeResult.Empty();
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }
            if (!request.IsValidSign())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), "OpenID验签校验失败");
            }

            return await _userServiceProxy.CardActivateAsync(request.MallID, request.UserID, request.OpenID);
        }

        private async Task<EnvelopeResult<YunshanfuLoginData>> LoginByMobileAsync(long mallID, string mobile, string openID, string lightUID = "")
        {
            var result = EnvelopeResult<YunshanfuLoginData>.Empty();
            var response = await _userServiceProxy.LoginByMobileAndOpenIDAsync(mallID, mobile, openID,lightUID);
            if (response.IsNotSuccess())
            {
                return result.With(response);
            }

            result.Data = YunshanfuLoginData.From(response.Data, openID);
            result.Data.Mobile = mobile;
            result.Data.SignID = AesOpenIdUtil.FromDecrypt(openID).EncryptID;
            return result.With(response);
        }

        private async Task<EnvelopeResult<UserTokenModel>> GetUserTokenAsync(long mallID, string authCode, string appID)
        {
            var result = EnvelopeResult<UserTokenModel>.Empty();
            var response = await _opServiceProxy.GetUserTokenAsync(mallID, authCode, appID);
            // if (response.IsSuccess())
            // {
            //     var notifyRequest = new UserSNSTokenNotifyRequest()
            //     {
            //         APPID = appID,
            //         AccessToken = response.Data.access_token,
            //         MallID = mallID,
            //         OpenID = response.Data.openid,
            //         SNSType = _snsTypeDefault,
            //         UserID = 0L,
            //         AuthCode = authCode
            //     };
            //     await _userServiceProxy.SaveUserSNSTokenAsync(notifyRequest);
            // }

            result.Data = response.Data;
            return result.With(response);
        }
    }
}