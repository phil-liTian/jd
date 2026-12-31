using Mallcoo.Liteapp.Intercept.Filter;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    public class AlipayController : BaseApiController
    {
        private readonly IAlipayService _alipayService;
        public AlipayController() => _alipayService = new AlipayService();

        /// <summary>
        /// 1.1 普通商场支付宝登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Intercept]
        [HttpPost]
        public async Task<EnvelopeResult<AlipayLoginData>> Login(AlipayLoginRequest request)
            => await _alipayService.LoginAsync(request);

        /// <summary>
        /// 1.1.1 普通商场支付宝登录（风控版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Intercept]
        [HttpPost]
        public async Task<EnvelopeResult<AlipayLoginData>> Login_Risk(AlipayLoginRequest request)
        {
            request.UseRiskControl = true;
            return await _alipayService.LoginAsync(request);
        }

        /// <summary>
        /// 1.2 集团商场登录（切换集团商场）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult> GroupLogin(GroupLoginAliPayMiniRequest request)
            => await _alipayService.GroupLoginAsync(request);

        /// <summary>
        /// 1.3 获取业务AppID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<AlipayAppData>> GetAppID(AlipayAppRequest request)
            => await _alipayService.GetAppIDAsync(request);

        /// <summary>
        /// 1.4 获取支付宝用户OpenID和AccessToken
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<AlipayUserTokenData>> GetUserToken(AlipayLoginRequest request)
            => await _alipayService.GetUserTokenAsync(request);

        /// <summary>
        /// 1.5 获取支付宝开卡配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<AlipayOpenCardConfig>> GetConfig(GetMallConfigRequest request)
            => await _alipayService.GetConfigAsync(request);

        /// <summary>
        /// 1.6 通过猫酷MallID查询支付宝MallID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<EnvelopeResult<AlipayMallIDData>> GetAlipayMallID(AlipayMallIDRequest request)
            => await _alipayService.GetAlipayMallIDAsync(request);

        /// <summary>
        /// 2. 获取支付宝领卡地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public EnvelopeResult<AlipayActivateUrlApplyData> GetCardActivateUrl(AlipayActivateUrlApplyRequest request)
            => _alipayService.GetCardActivateUrl(request);

        [HttpPost]
        public Task<EnvelopeResult<AlipayOpenCardParamsData>> GetOpenCardParams(AlipayActivateUrlApplyRequest request)
            => _alipayService.GetOpenCardParams(request);

        /// <summary>
        /// 3. 支付宝开卡（支付宝异步回调），使用商户会员卡方式，参考文档：https://opendocs.alipay.com/mini/0137q9
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<EnvelopeResult> OpenCardFromAli() => await _alipayService.OpenCardFromAliAsync();

        /// <summary>
        /// 4. 查询开卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult<AlipayOpenCardStatusData>> GetOpenCardStatus(AlipayOpenCardStatusRequest request)
            => await _alipayService.GetOpenCardStatusAsync(request);

        /// <summary>
        /// 5.1 用户自动积分授权成功通知
        /// </summary>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult> AutoIntegralAuth(AutoIntegralAuthRequest request)
            => await _alipayService.AutoIntegralAuthAsync(request);

        /// <summary>
        /// 5.2 用户自动积分授权查询
        /// </summary>
        /// <returns></returns>
        [HttpPost, CheckUserToken]
        public async Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQuery(AutoIntegralQueryRequest request)
            => await _alipayService.AutoIntegralQueryAsync(request);

        /// <summary>
        /// 6. 注册即登录（经典开卡）
        /// </summary>
        /// <returns></returns>
        [Intercept]
        [HttpPost]
        public async Task<EnvelopeResult<AlipayLoginData>> RegisterIsLogin(AlipayRegisterIsLoginRequest request)
            => await _alipayService.RegisterIsLoginAsync(request);

        /// <summary>
        /// 6.1 注册即登录（风控版）
        /// </summary>
        /// <returns></returns>
        [Intercept]
        [HttpPost]
        public async Task<EnvelopeResult<AlipayLoginData>> RegisterIsLogin_Risk(AlipayRegisterIsLoginRequest request)
        {
            request.UseRiskControl = true;
            return await _alipayService.RegisterIsLoginAsync(request);
        }
    }
}