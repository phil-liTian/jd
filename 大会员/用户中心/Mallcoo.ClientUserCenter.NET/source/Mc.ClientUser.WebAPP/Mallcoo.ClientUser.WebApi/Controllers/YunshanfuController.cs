using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.API.HostCore.Models.Yunshanfu;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class YunshanfuController : BaseApiController
    {
        private readonly IYunshanfuService _yunshanfuService;
        public YunshanfuController() 
            => _yunshanfuService = new YunshanfuService();
        //public YunshanfuController(IYunshanfuService yunshanfuService) 
        //    => _yunshanfuService = yunshanfuService ?? new YunshanfuService();

        
        /// <summary>
        /// 1.1 普通商场云闪付登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuLoginData>> Login(YunshanfuLoginRequest request)
            => await _yunshanfuService.LoginAsync(request);

        /// <summary>
        /// 1.1 普通商场云闪付登录（风控版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuLoginData>> Login_Risk(YunshanfuLoginRequest request)
        {
            request.UseRiskControl = true;
            return await _yunshanfuService.LoginAsync(request);
        }

        /// <summary>
        /// 1.2 获取云闪付用户OpenID和AccessToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuUserTokenData>> GetUserToken(YunshanfuLoginRequest request)
            => await _yunshanfuService.GetUserTokenAsync(request);

        /// <summary>
        /// 1.3 获取云闪付开卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuOpenCardConfig>> GetOpenCardConfig(GetMallConfigRequest request)
            => await _yunshanfuService.GetOpenCardConfigAsync(request);

        /// <summary>
        /// 1.4. 获取云闪付领卡地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuActivateUrlApplyData>> GetCardActivateUrl(YunshanfuActivateUrlApplyRequest request)
            => await _yunshanfuService.GetCardActivateUrlAsync(request);

        /// <summary>
        /// 1.3 获取业务AppID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuAppData>> GetAppID(YunshanfuAppRequest request)
        {
            if (request == null)
            {
                var result = EnvelopeResult<YunshanfuAppData>.Empty();
                return result.With(CodeEnum.ParamsError);
            }
            return await _yunshanfuService.GetAppIDAsync(request);
        }

            /// <summary>
            /// 2. 查询开卡状态
            /// </summary>
            /// <param name="request"></param>
            /// <returns></returns>
            [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult<YunshanfuOpenCardStatusData>> GetOpenCardStatus(YunshanfuOpenCardStatusRequest request)
            => await _yunshanfuService.GetOpenCardStatusAsync(request);

        /// <summary>
        /// 3.1 用户自动积分授权成功通知
        /// </summary>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult> AutoIntegralAuth(AutoIntegralAuthRequest request)
            => await _yunshanfuService.AutoIntegralAuthAsync(request);

        /// <summary>
        /// 3.2 用户自动积分授权查询
        /// </summary>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQuery(AutoIntegralQueryRequest request)
            => await _yunshanfuService.AutoIntegralQueryAsync(request);

        /// <summary>
        /// 4. 注册即登录（经典开卡）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuLoginData>> RegisterIsLogin(YunshanfuRegisterIsLoginRequest request)
            => await _yunshanfuService.RegisterIsLoginAsync(request);

        /// <summary>
        /// 4. 注册即登录（经典开卡）（风控版）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<YunshanfuLoginData>> RegisterIsLogin_Risk(YunshanfuRegisterIsLoginRequest request)
        {
            request.UseRiskControl = true;
            return await _yunshanfuService.RegisterIsLoginAsync(request);
        }

        /// <summary>
        /// 5. 激活云闪付会员卡
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult> CardActivate(YunshanfuCardActivateRequest request)
            => await _yunshanfuService.CardActivateAsync(request);
    }
}