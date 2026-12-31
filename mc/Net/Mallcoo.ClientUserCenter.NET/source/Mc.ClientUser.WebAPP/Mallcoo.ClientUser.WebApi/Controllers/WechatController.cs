using Mc.ClientUser.API.Business.Model;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class WechatController : BaseApiController
    {
        private readonly IWechatService _wechatService;
        
        public WechatController() => _wechatService = new WechatService();
        // public WechatController(IWechatService wechatService) => _wechatService = wechatService ?? new WechatService();
        
        
        /// <summary>
        /// 1.1 普通商场加密手机号注册会员开卡并登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<UserLoginData>> MemberRegisterIsLogin(WechatLoginRequest request)
            => await _wechatService.MemberRegisterIsLoginAsync(request);

        /// <summary>
        /// 1.2 根据微信加密手机号返回解密后的手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<WechatDecryptedMobileResult>> DecryptedMobile(WechatDecryptedMobileRequest request)
            => await _wechatService.DecryptedMobileAsync(request);

        /// <summary>
        /// 1.3 根据微信AuthCode登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<WechatLoginByAuthCodeData>> LoginByAuthCode(WechatLoginByAuthCodeRequest request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WechatLoginByAuthCodeData>.Empty();

                return result.With(CodeEnum.ParamsError);
            }
            return await _wechatService.LoginByAuthCodeAsync(request);
        }


        /// <summary>
        /// 1.3 根据微信AuthCode登录（风控版）
        /// </summary>
        [HttpPost]
        public async Task<EnvelopeResult<WechatLoginByAuthCodeData>> LoginByAuthCode_Risk(WechatLoginByAuthCodeRequest request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WechatLoginByAuthCodeData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }
            request.UseRiskControl = true;
            return await _wechatService.LoginByAuthCodeAsync(request);
        }

        /// <summary>
        /// 2. 注册即登录（经典开卡）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<WechatLoginData>> RegisterIsLogin(WechatRegisterIsLoginRequest request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WechatLoginData>.Empty();

                return result.With(CodeEnum.ParamsError);
            }

            return await _wechatService.RegisterIsLoginAsync(request);
        }

        /// <summary>
        /// 2.1 注册即登录（经典开卡）（风控版）
        /// </summary>
        [HttpPost]
        public async Task<EnvelopeResult<WechatLoginData>> RegisterIsLogin_Risk(WechatRegisterIsLoginRequest request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<WechatLoginData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }
            request.UseRiskControl = true;
            return await _wechatService.RegisterIsLoginAsync(request);
        }

    }
}