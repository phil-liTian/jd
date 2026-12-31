using System.Threading.Tasks;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore
{
    public interface IAlipayService
    {
        Task<EnvelopeResult<AlipayLoginData>> LoginAsync(AlipayLoginRequest request, bool isTd = false);
        Task<EnvelopeResult> GroupLoginAsync(GroupLoginAliPayMiniRequest request);
        Task<EnvelopeResult<AlipayAppData>> GetAppIDAsync(AlipayAppRequest request);
        Task<EnvelopeResult<AlipayOpenCardConfig>> GetConfigAsync(GetMallConfigRequest request);
        Task<EnvelopeResult<AlipayUserTokenData>> GetUserTokenAsync(AlipayLoginRequest request);

        EnvelopeResult<AlipayActivateUrlApplyData> GetCardActivateUrl(AlipayActivateUrlApplyRequest request);
        Task<EnvelopeResult<AlipayOpenCardParamsData>> GetOpenCardParams(AlipayActivateUrlApplyRequest request);
        Task<EnvelopeResult> OpenCardFromAliAsync();
        Task<EnvelopeResult<AlipayOpenCardStatusData>> GetOpenCardStatusAsync(AlipayOpenCardStatusRequest request);
        Task<EnvelopeResult> AutoIntegralAuthAsync(AutoIntegralAuthRequest request);
        Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQueryAsync(AutoIntegralQueryRequest request);
        Task<EnvelopeResult<AlipayLoginData>> RegisterIsLoginAsync(AlipayRegisterIsLoginRequest request, bool isTd = false);
        
        /// <summary>
        /// 根据猫酷MallID换取支付宝MallID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<EnvelopeResult<AlipayMallIDData>> GetAlipayMallIDAsync(AlipayMallIDRequest request);
    }
}