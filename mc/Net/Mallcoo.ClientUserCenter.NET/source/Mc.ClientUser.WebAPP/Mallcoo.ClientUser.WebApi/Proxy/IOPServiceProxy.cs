using System.Threading.Tasks;
using Mc.ClientUser.API.Business.Model;
using Mc.ClientUser.API.HostCore.Models.Yunshanfu;
using Mc.OPService.ContractModel;

namespace Mc.ClientUser.API.HostCore
{
    public interface IOPServiceProxy
    {
        Task<EnvelopeResult<UserTokenModel>> GetUserTokenAsync(long mallID, string authCode, string appID);

        Task<EnvelopeResult> GetAppIDAsync(long mallID);
        Task<EnvelopeResult> GetMobileAsync(long mallID, string openID, string accessToken);
        Task<EnvelopeResult> GetCardActivateUrlApplyAsync(long mallID, string templateID);
        
        Task<EnvelopeResult<YunshanfuAppData>> GetAppConfigAsync(long mallID);

        Task<EnvelopeResult<WechatDecryptedMobileResult>> DecryptedMobileAsync(WechatDecryptedMobileRequest spec);
    }
}