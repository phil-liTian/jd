using System.Threading.Tasks;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Yunshanfu;

namespace Mc.ClientUser.API.HostCore
{
    public interface IYunshanfuService
    {
        Task<EnvelopeResult> AutoIntegralAuthAsync(AutoIntegralAuthRequest request);
        Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQueryAsync(AutoIntegralQueryRequest request);
        
        /// <summary>
        /// 激活云闪付会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<EnvelopeResult> CardActivateAsync(YunshanfuCardActivateRequest request);
        Task<EnvelopeResult<YunshanfuAppData>> GetAppIDAsync(YunshanfuAppRequest request);
        Task<EnvelopeResult<YunshanfuLoginData>> LoginAsync(YunshanfuLoginRequest request);
        Task<EnvelopeResult<YunshanfuLoginData>> RegisterIsLoginAsync(YunshanfuRegisterIsLoginRequest request);
        Task<EnvelopeResult<YunshanfuUserTokenData>> GetUserTokenAsync(YunshanfuLoginRequest request);
        Task<EnvelopeResult<YunshanfuOpenCardConfig>> GetOpenCardConfigAsync(GetMallConfigRequest request);
        Task<EnvelopeResult<YunshanfuOpenCardStatusData>> GetOpenCardStatusAsync(YunshanfuOpenCardStatusRequest request);
        Task<EnvelopeResult<YunshanfuActivateUrlApplyData>> GetCardActivateUrlAsync(YunshanfuActivateUrlApplyRequest request);
    }
}