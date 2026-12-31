using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mc.ClientUser.API.Business.Model;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;

namespace Mc.ClientUser.API.HostCore
{
    public class UserServiceProxy : IUserServiceProxy
    {
        private SNSType _snsType;

        public UserServiceProxy(SNSType snsType)
        {
            _snsType = snsType;
        }

        public IUserServiceProxy With(SNSType snsType)
        {
            _snsType = snsType;
            return this;
        }

        /// <summary>
        /// 获取猫酷轻用户ID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openID"></param>
        /// <param name="dataSource"></param>
        /// <returns></returns>
        public async Task<string> GetLightUserIDAsync(long mallID, string openID, DataSource dataSource)
        {
            var request = new GetLightUIDRequest()
            {
                AppType = dataSource,
                APPUUID = openID,
                MallID = mallID
            };
            var lightUserResponse = await Service.Client.APIClient.GetInstance.GetLightUIDAsync(request);
            if (lightUserResponse.IsSuccess())
            {
                return lightUserResponse.Data?.LightUID ?? string.Empty;
            }

            return string.Empty;
        }

        /// <summary>
        /// 根据手机号查找用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<UserGetResponse> GetUserByMobileAsync(long mallID, string mobile)
        {
            var request = new UserGetRequest()
            {
                MallID = mallID,
                Mobile = mobile
            };
            return await Service.Client.APIClient.GetInstance.GetUserAsync(request);
        }

        /// <summary>
        /// 保存用户Token信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> SaveUserSNSTokenAsync(UserSNSTokenNotifyRequest request)
        {
            var result = await Service.Client.APIClient.GetInstance.UserSNSTokenNotifyAsync(request);
            return EnvelopeResult.Of(result.Code, result.Message);
        }

        /// <summary>
        /// 用户手机号登录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="lightUID"></param>
        /// <returns></returns>
        public async Task<UserLoginCModelResponse> LoginByMobileAsync(long mallID, string mobile, string lightUID = "", string ip = "")
        {
            var request = new UserLoginCModelRequest
            {
                MallID = mallID,
                Mobile = mobile,
                SNSType = _snsType,
                OauthID = string.Empty,
                AuthToken = string.Empty,
                LoginType = LoginType.Other,
                LightUID = lightUID,
                IP = GetIPUtil.GetUserIPByDefault(ip)
            };
            var response = await Service.Client.APIClient.GetInstance.LoginAsync(request);
            if (response.IsSuccess() && response.Data != null && response.Data.Mobile.IsFalsy())
            {
                response.Data.Mobile = mobile;
            }

            return response;
        }

        /// <summary>
        /// 用户手机号和OpenID登录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="openID"></param>
        /// <param name="lightUID"></param>
        /// <returns></returns>
        public async Task<UserLoginCModelResponse> LoginByMobileAndOpenIDAsync(long mallID, string mobile, string openID, string lightUID = "", string ip = "")
        {
            var request = new UserLoginCModelRequest
            {
                MallID = mallID,
                Mobile = mobile,
                SNSType = _snsType,
                OauthID = openID,
                AuthToken = string.Empty,
                LoginType = LoginType.Other,
                LightUID = lightUID,
                IP = GetIPUtil.GetUserIPByDefault(ip)
            };
            return await Service.Client.APIClient.GetInstance.LoginAsync(request);
        }

        /// <summary>
        /// 根据云闪付OpenID登录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openID"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<EnvelopeResult<YunShanFuMiniUserLoginCModel>> LoginByYunshanfuAsync(long mallID, string openID, string accessToken, string lightUID = "", string ip = "")
        {
            var result = EnvelopeResult<YunShanFuMiniUserLoginCModel>.Empty();
            // 对接云闪付OpenID登录接口
            var request = new LoginYunShanFuMiniRequest()
            {
                AccessToken = accessToken,
                MallID = mallID,
                MiniOpenID = openID,
                LightUID = lightUID,
                IP = GetIPUtil.GetUserIPByDefault(ip)
            };
            var response = await Service.Client.APIClient.GetInstance.LoginYunShanFuMiniAsync(request);
            result.Data = response.Data;
            return result.With(response);
        }

        /// <summary>
        /// 验证短信验证码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> CheckCodeAsync(long mallID, string mobile, string code, SMSType smsType)
        {
            var result = new EnvelopeResult();
            if (smsType == 0)
            {
                smsType = SMSType.Register;
            }
            var request = new VerSMSCodeRequest
            {
                MallID = mallID,
                Mobile = mobile,
                SMSType = smsType,
                VCode = code
            };
            //验证参数
            if (request.MallID.IsFalsy() || request.Mobile.IsFalsy() || request.VCode.IsFalsy() || request.SMSType <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            //验证短信验证码
            //10008压测专用 TODO: 是否还保留？
            if (request.MallID == 10008 && request.VCode == "123456")
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }

            var resCode = await Service.Client.APIClient.GetInstance.VerSMSCodeAsync(request);
            result.Code = resCode.Code;
            result.Message = resCode.Message;
            return result;
        }

        /// <summary>
        /// 创建用户
        /// </summary>
        /// <param name="spec"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> CreateUserByBaseAsync(UserBaseInfoCreateSpec spec)
        {
            var request = new UserPostRequestV2
            {
                UserPostCModel = new UserPostCModel
                {
                    ID = 0,
                    MallID = spec.MallID,
                    Mobile = spec.Mobile,
                    OpenID = spec.OpenID,
                    SNSType = _snsType,
                    LightUID = spec.LightUID,
                    DataSource = spec.DataSource,
                    BusinessSourceID = spec.BusinessSourceID,
                    BusinessSourceData = spec.BusinessSourceData,
                    IP = GetIPUtil.GetUserIPByDefault(spec.IP)
                },
                UserInfo = string.Empty
            };
            var result = await Service.Client.APIClient.GetInstance.PostUserV2Async(request);
            return EnvelopeResult.Of(result.Code, result.Message);
        }

        /// <summary>
        /// 获取会员卡状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="openID"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<MemberStateCModel>> GetMallCardStatusAsync(long mallID, long userID, string openID)
        {
            var request = new GetMallCardStatusRequest()
            {
                MallID = mallID,
                OauthID = openID,
                SNSType = _snsType,
                UserID = userID
            };
            var result = await Service.Client.APIClient.GetInstance.GetMallCardStatusV2Async(request);
            return EnvelopeResult<MemberStateCModel>.Of(result.Code, result.Message, result.Data);
        }

        /// <summary>
        /// 获取用户异步开卡状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult<AsyncOpenCardCModel>> GetAsyncOpenCardAsync(long mallID, long userID, string mobile)
        {
            var request = new GetAsyncOpenCardRequest()
            {
                MallID = mallID,
                Mobile = mobile,
                UserID = userID
            };
            var result = await Service.Client.APIClient.GetInstance.GetAsyncOpenCardAsync(request);
            return EnvelopeResult<AsyncOpenCardCModel>.Of(result.Code, result.Message, result.Data);
        }

        public async Task<EnvelopeResult<MallCardCModel>> GetMallCardAsync(long mallID, string mobile)
        {
            var request = new MallCardGetRequest()
            {
                Mobile = mobile,
                MallID = mallID
            };
            var response = await Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
            return EnvelopeResult<MallCardCModel>.Of(response, response.Data);
        }

        public async Task<EnvelopeResult<UserLoginData>> UpsertMallCardAsync(string mobile, WechatLoginRequest spec)
        {
            var request = new MallCardPostRequestV2()
            {
                MallCardPostCModel = new MallCardPostCModel()
                {
                    Mobile = mobile,
                    MallID = spec.MallID,
                    DataSource = spec.DataSource,
                    BusinessSourceID = spec.BusinessSourceID,
                    BusinessSourceData = spec.BusinessSourceData,
                }
            };
            var response = await Service.Client.APIClient.GetInstance.PostMallCardAsync(request);
            return GetUserLoginData(mobile, response);
        }

        public async Task<UserLoginCModelResponse> LoginWXAsync(long mallID, string openID, bool isNotCreateUser, string lightUID = "",string ip="")
        {
            var request = new WXLoginRequest()
            {
                MallID = mallID,
                OauthID = openID,
                IsNotCreateUser = isNotCreateUser,
                LightUID = lightUID,
                IP= GetIPUtil.GetUserIPByDefault(ip)
            };
            var response = await Service.Client.APIClient.GetInstance.LoginWXAsync(request);
            return response;
        }

        private static EnvelopeResult<UserLoginData> GetUserLoginData(string mobile, UserLoginCModelResponse response)
        {
            var result = EnvelopeResult<UserLoginData>.Empty();
            result.Data.Mobile = mobile;
            result.Data.Token = response.Data.Token;
            result.Data.ProjectType = response.Data.ProjectType;
            result.Data.MallID = response.Data.MallID;
            result.Data.UID = response.Data.UID;
            result.Data.LightUID = string.Empty;

            return result.With(response);
        }

        /// <summary>
        /// 查询用户是否自动积分授权
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="appID"></param>
        /// <param name="openID"></param>
        /// <returns></returns>
        public async Task<bool> IsAutoIntegralAuthAsync(long mallID, string appID, string openID)
        {
            // 对接云闪付自动积分查询接口
            var request = new AutoIntegralAuthSNSExistsRequest
            {
                AppID = appID,
                MallID = mallID,
                OpenID = openID,
                SNSType = _snsType
            };
            var result = await Service.Client.APIClient.GetInstance.AutoIntegralAuthSNSExistsAsync(request);
            return result.IsSuccess() && result.Data;
        }

        /// <summary>
        /// 保存用户自动积分授权记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="appID"></param>
        /// <param name="userID"></param>
        /// <param name="openID"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> SaveAutoIntegralAuthAsync(long mallID, string appID, long userID, string openID)
        {
            // 对接云闪付自动积分记录接口
            var request = new AutoIntegralAuthSNSCreateRequest
            {
                AppID = appID,
                MallID = mallID,
                OpenID = openID,
                SNSType = _snsType,
                UserID = userID
            };
            var result = await Service.Client.APIClient.GetInstance.AutoIntegralAuthSNSCreateAsync(request);
            return EnvelopeResult.Of(result.Code, result.Message);
        }

        /// <summary>
        /// 获取商场第三方模版ID
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> GetTemplateIDAsync(long mallID)
        {
            var result = EnvelopeResult.Empty();
            var request = new GetMemberCardConfigSNSRequest
            {
                MallID = mallID,
                SNSType = _snsType
            };
            var response = await Service.Client.APIClient.GetInstance.GetMemberCardConfigSNSAsync(request);

            if (!response.Data.Any())
            {
                return result.With(response);
            }

            if (response.Data.Any(x => x.IsDefault))
            {
                result.Data = response.Data.FirstOrDefault(x => x.IsDefault && x.SNSType == _snsType)?.RefID ?? string.Empty;
                return result.With(response);
            }

            result.Data = response.Data.FirstOrDefault(x => x.SNSType == _snsType)?.RefID ?? string.Empty;
            return result.With(response);
        }

        /// <summary>
        /// 激活云闪付会员卡（通过更新会员卡方式）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="openID"></param>
        /// <returns></returns>
        public async Task<EnvelopeResult> CardActivateAsync(long mallID, long userID, string openID)
        {
            var result = EnvelopeResult.Empty();
            var request = new MallCardNotifyRequest
            {
                UserID = userID,
                MallID = mallID,
                AuthToken = string.Empty,
                Act = 1,
                OpenID = openID,
                SNSType = _snsType
            };
            var response = await Service.Client.APIClient.GetInstance.MallCardNotifyAsync(request);
            return result.With(response);
        }

    }
}