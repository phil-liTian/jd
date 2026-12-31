using System.Threading.Tasks;
using Mc.ClientUser.API.ContractModel;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.API.HostCore.Models.Alipay;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.HostCore
{
    /// <summary>
    /// 微信会员卡接口
    /// </summary>
    public interface IWeixinMemberService
    {
        Task<EnvelopeResult<WxMemberCardConfigModel>> GetConfigAsync(GetWxMemberCardConfigRequest request);
        Task<EnvelopeResult> AutoIntegralAuthAsync(AutoIntegralAuthRequest request);
        Task<EnvelopeResult<AutoIntegralQueryData>> AutoIntegralQueryAsync(AutoIntegralQueryRequest request);

        Task<EnvelopeResult<WxMemberLoginData>> LoginAsync(WxMemberLoginRequest request, bool isv2 = false, bool isTd = false);

        Task<EnvelopeResult<WxMemberLoginData>> LoginV2Async(WxMemberLoginRequestV2 request,bool isTd = false, bool checkSlide = false);

        Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardAsync(WxMemberOpenCardRequest request, bool useComponent = true, bool isTd = false);

        Task<EnvelopeResult<OpenOrBindCardCModel>> OpenOrBindCardV2Async(WxMemberOpenCardRequestV2 request, bool isTd = false);

        Task<EnvelopeResult<WxMemberOpenCardStatusData>> GetOpenCardStatusAsync(WxMemberOpenCardStatusRequest request, long uid);
    }
}