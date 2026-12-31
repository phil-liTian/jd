using Mallcoo.ClientUser.WebApi.RiskCenter;
using Mc.ClientUser.API.Business.Cache;
using Mc.ClientUser.API.Business.Model;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using System.Reflection;
using PlatForm = Mc.OPService.Enum.PlatForm;

namespace Mc.ClientUser.API.HostCore
{
    public class WechatService : IWechatService
    {
        private readonly IOPServiceProxy _opServiceProxy;
        private readonly IUserServiceProxy _userServiceProxy;
        private readonly RiskDispositionService riskDispositionService;

        public WechatService()
        {
            _opServiceProxy = new OPServiceProxy(PlatForm.WeiXin);
            _userServiceProxy = new UserServiceProxy(0);
            riskDispositionService = new RiskDispositionService();
        }

        public async Task<EnvelopeResult<UserLoginData>> MemberRegisterIsLoginAsync(WechatLoginRequest request)
        {
            var result = EnvelopeResult<UserLoginData>.Empty();
            // 0. 参数校验
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }
            // 校验手机号
            var requestUse = new UserAuthCodeUsedRequest()
            {
                MallID = request.MallID,
                Sign = request.Sign,
                AuthCode = request.AuthCode,
                Timestamp = request.Timestamp
            };
            var responseUse = await Service.Client.APIClient.GetInstance.UserAuthCodeUseAsync(requestUse);
            if (responseUse.IsNotSuccess())
            {
                return result.With(responseUse);
            }
            var mobile = responseUse.Data;
            if (mobile.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), "手机号校验失败");
            }

            // 1. 查询会员是否存在
            var mallCardResult = await _userServiceProxy.GetMallCardAsync(request.MallID, mobile);
            // 1.1 用户已冻结，则直接返回，不创建用户
            if (mallCardResult.Code == CodeEnum.UserIsFreezeForLogin.GetValue())
            {
                return result.With(mallCardResult);
            }

            // 1.2 会员不存在则创建会员（同时创建用户） 
            if (mallCardResult.IsNotSuccess() || mallCardResult.Data == null || mallCardResult.Data.ID < 1)
            {
                UserRiskControlUtil.InterceptRegister(request.MallID, mobile, (int)SNSType.WeiXin);
                return await _userServiceProxy.UpsertMallCardAsync(mobile, request);
            }

            // 2. 登录
            UserRiskControlUtil.InterceptLogin(request.MallID, mobile, (int)SNSType.WeiXin);
            return await LoginByMobileAsync(request.MallID, mobile, request.LightUID);
        }

        public async Task<EnvelopeResult<WechatDecryptedMobileResult>> DecryptedMobileAsync(WechatDecryptedMobileRequest request)
        {
            var result = EnvelopeResult<WechatDecryptedMobileResult>.Empty();
            // 参数校验
            if (request.IsInvalid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            result = await _opServiceProxy.DecryptedMobileAsync(request);
            return result;
        }

        public async Task<EnvelopeResult<WechatLoginByAuthCodeData>> LoginByAuthCodeAsync(WechatLoginByAuthCodeRequest request)
        {
            var result = EnvelopeResult<WechatLoginByAuthCodeData>.Empty();
            // 0. 参数校验
            if (!request.IsValid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            string openID = string.Empty;
            if (request.UseRiskControl && request.RiskVerifyDto != null)
            {
                //如果风控复核，则需要从缓存中获取opendid，否则调用_opServiceProxy.GetUserTokenAsync会报错，AuthCode只能被消耗一次
                openID = await WechatCache.Instance.GetOpenIdByAuthCodeAsync(request.MallID, request.AuthCode, request.AppID);
            }
            else
            {
                var response = await _opServiceProxy.GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
                if (response.IsNotSuccess() || response.Data == null)
                {
                    return result.With(response.Code, response.Message);
                }
                openID = response.Data.openid;
            }
            if (openID.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), $"{CodeEnum.ParamsError.GetDesc()}: OpenID无效");
            }

            result.Data.OpenID = openID;
            result.Data.SignID = AesOpenIdUtil.FromDecrypt(openID).EncryptID;
            var loginResponse = await _userServiceProxy.With(SNSType.WeiXin).LoginWXAsync(request.MallID, openID, true, request.LightUID,request.IP);
            if (loginResponse.IsNotSuccess() || loginResponse.Data == null)
            {
                // 转成前端统一Code处理
                if (loginResponse.Code == CodeEnum.UserIsNull.GetValue())
                {
                    loginResponse.Code = CodeEnum.UserIsNullForLogin.GetValue();
                }
                return result.With(loginResponse.Code, loginResponse.Message);
            }
            try
            {
                UserRiskControlUtil.InterceptLogin(request.MallID, loginResponse.Data.Mobile);
            }catch(Exception ex)
            {
                //特殊处理： 如果黑名单拦截了，不抛出异常，而是返回328
                loginResponse.Code = CodeEnum.UserIsNullForLogin.GetValue();
                return result.With(loginResponse.Code, loginResponse.Message);

            }

            //风控中心验证
            int verifyType = 1;
            if (request.UseRiskControl)
            {
                //需要缓存openid到redis，否则如果触发核验再次调用时， _opServiceProxy.GetUserTokenAsync会失败，AuthCode只能消耗一次
                await WechatCache.Instance.SetOpenIdByAuthCodeAsync(request.MallID, request.AuthCode, request.AppID, openID);

                var riskParam = new RiskCheckParam();
                riskParam.MallId = request.MallID;
                riskParam.UserId = loginResponse.Data.UID.ToString();
                riskParam.Phone = loginResponse.Data.Mobile;
                riskParam.BusinessScene = "LOGIN_SILENT";
                var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1,openID);
                verifyType = checkRiskV2Res != null && checkRiskV2Res.Data != null ? checkRiskV2Res.Data.VerifyType : 1;
            }

            result.Data.UID = loginResponse.Data.UID;
            result.Data.Token = loginResponse.Data.Token;
            result.Data.Mobile = loginResponse.Data.Mobile;
            result.Data.MallID = loginResponse.Data.MallID;
            result.Data.ProjectType = loginResponse.Data.ProjectType;

            if (request.UseRiskControl && verifyType == 1)
            {
                await riskDispositionService.NotifyAllowed(request.MallID, loginResponse.Data.Mobile);
            }

            return result.WithOK();
        }

        public async Task<EnvelopeResult<WechatLoginData>> RegisterIsLoginAsync(WechatRegisterIsLoginRequest request)
        {
            var result = EnvelopeResult<WechatLoginData>.Empty();

            if (!request.IsValidLoginType())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), "登录方式不支持");
            }

            if (!request.IsValid())
            {
                return result.With(CodeEnum.ParamsError);
            }

            if (request.AuthCode.IsFalsy() && (request.SignID.IsFalsy() || AesOpenIdUtil.FromEncrypt(request.SignID).DecryptID != request.OpenID))
            {
                return result.With(CodeEnum.ParamsError.GetValue(), "OpenID验签校验失败");
            }

            var openID = request.OpenID;
           
            if (request.LoginType == LoginType.VCode) // 验证短信验证码
            {
                var checkCodeResponse = await _userServiceProxy.With(SNSType.WeiXin).CheckCodeAsync(request.MallID, request.Mobile, request.VCode);
                if (checkCodeResponse.IsNotSuccess())
                {
                    return result.With(checkCodeResponse);
                }
            }

            // 查找手机号是否存在
            var userResult = await _userServiceProxy.With(SNSType.WeiXin).GetUserByMobileAsync(request.MallID, request.Mobile);
            if (userResult.Code == CodeEnum.UserIsFreezeForLogin.GetValue())
            {
                return result.With(userResult); // 如果用户已冻结，则直接返回，不创建用户
            }

            // 如果用户存在则登录
            if (userResult.IsSuccess())
            {
                UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)SNSType.WeiXin);
                //风控中心验证（登录场景）
                int verifyType = 1;
                if (request.UseRiskControl)
                {
                    var riskParam = new RiskCheckParam();
                    riskParam.MallId = request.MallID;
                    riskParam.UserId = userResult.Data != null ? userResult.Data.ID.ToString() : "";
                    riskParam.Phone = request.Mobile;
                    riskParam.BusinessScene = "LOGIN_SMS_CODE";
                    var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1);
                    verifyType = checkRiskV2Res != null && checkRiskV2Res.Data != null ? checkRiskV2Res.Data.VerifyType : 1;
                }

                if (request.AuthCode.IsTruthy())
                {
                    // 先获取用户的OpenID和AccessToken
                    var userTokenResponse = await _opServiceProxy.GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
                    if (userTokenResponse.IsNotSuccess())
                    {
                        return result.With(userTokenResponse);
                    }

                    openID = userTokenResponse.Data.openid;
                }

                if (openID.IsFalsy())
                {
                    return result.With(CodeEnum.ParamsError.GetValue(), $"{CodeEnum.ParamsError.GetDesc()}: OpenID无效");
                }
                result = await LoginByMobileAndOpenIDAsync(request.MallID, request.Mobile, openID, request.LightUID,request.IP);
                if (request.UseRiskControl && verifyType == 1 && result.IsSuccess())
                {
                    await riskDispositionService.NotifyAllowed(request.MallID, request.Mobile);
                }
                return result;
            }
            UserRiskControlUtil.InterceptRegister(request.MallID, request.Mobile, (int)SNSType.WeiXin);
            //风控中心验证（注册场景）
            int verifyTypeRegister = 1;
            if (request.UseRiskControl)
            {
                var riskParam = new RiskCheckParam();
                riskParam.MallId = request.MallID;
                riskParam.UserId = "";
                riskParam.Phone = request.Mobile;
                riskParam.BusinessScene = "REGISTER";
                var checkRiskV2Res = await riskDispositionService.CheckRiskV2(riskParam, request.RiskVerifyDto, 1, openID);
                verifyTypeRegister = checkRiskV2Res != null && checkRiskV2Res.Data != null ? checkRiskV2Res.Data.VerifyType : 1;
            }
            // 否则进入创建用户并登录
            if (request.AuthCode.IsTruthy())
            {
                // 先获取用户的OpenID和AccessToken
                var userTokenResponse = await _opServiceProxy.GetUserTokenAsync(request.MallID, request.AuthCode, request.AppID);
                if (userTokenResponse.IsNotSuccess())
                {
                    return result.With(userTokenResponse);
                }

                openID = userTokenResponse.Data.openid;
            }

            if (openID.IsFalsy())
            {
                return result.With(CodeEnum.ParamsError.GetValue(), $"{CodeEnum.ParamsError.GetDesc()}: OpenID无效");
            }
            var spec = new UserBaseInfoCreateSpec
            {
                MallID = request.MallID,
                Mobile = request.Mobile,
                OpenID = openID,
                LightUID = request.LightUID,
                DataSource = request.DataSource,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
                IP=request.IP
            };
            var postUserResult = await _userServiceProxy.With(SNSType.WeiXin).CreateUserByBaseAsync(spec);
            if (postUserResult.IsNotSuccess())
            {
                return result.With(postUserResult);
            }
            UserRiskControlUtil.InterceptLogin(request.MallID, request.Mobile, (int)SNSType.WeiXin);
            //注册场景已风控校验，跳过登录风控校验
            result = await LoginByMobileAndOpenIDAsync(request.MallID, request.Mobile, openID, request.LightUID,request.IP);
            if (request.UseRiskControl && verifyTypeRegister == 1 && result.IsSuccess())
            {
                await riskDispositionService.NotifyAllowed(request.MallID, request.Mobile);
            }
            return result;
        }

        /// <summary>
        /// 根据手机号和OpenID登录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="openID"></param>
        /// <param name="lightUID"></param>
        /// <returns></returns>
        private async Task<EnvelopeResult<WechatLoginData>> LoginByMobileAndOpenIDAsync(long mallID, string mobile, string openID, string lightUID = "", string ip = "")
        {
            var result = EnvelopeResult<WechatLoginData>.Empty();
            var response = await _userServiceProxy.LoginByMobileAndOpenIDAsync(mallID, mobile, openID, lightUID, ip);
            if (response.IsNotSuccess())
            {
                return result.With(response);
            }

            result.Data = new WechatLoginData()
            {
                UID = response.Data.UID,
                Token = response.Data.Token,
                MallID = response.Data.MallID,
                Mobile = response.Data.Mobile.IsTruthy() ? response.Data.Mobile : mobile,
                ProjectType = response.Data.ProjectType,
                OpenID = openID,
                LightUID = string.Empty,
            };
            return result.With(response.Code, response.Message);
        }


        /// <summary>
        /// 根据手机号登录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="lightUID"></param>
        /// <returns></returns>
        private async Task<EnvelopeResult<UserLoginData>> LoginByMobileAsync(long mallID, string mobile, string lightUID = "")
        {
            var result = EnvelopeResult<UserLoginData>.Empty();
            var response = await _userServiceProxy.LoginByMobileAsync(mallID, mobile,lightUID);
            if (response.IsNotSuccess())
            {
                return result.With(response);
            }

            return GetUserLoginData(mobile, response);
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
    }
}