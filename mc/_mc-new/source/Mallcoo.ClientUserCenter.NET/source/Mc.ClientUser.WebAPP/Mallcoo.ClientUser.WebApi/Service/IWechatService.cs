using System.Threading.Tasks;
using Mc.ClientUser.API.Business.Model;

namespace Mc.ClientUser.API.HostCore
{
    public interface IWechatService
    {
        Task<EnvelopeResult<UserLoginData>> MemberRegisterIsLoginAsync(WechatLoginRequest request);
        
        /// <summary>
        /// 解密微信手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<EnvelopeResult<WechatDecryptedMobileResult>> DecryptedMobileAsync(WechatDecryptedMobileRequest request);

        /// <summary>
        /// 通过微信AuthCode自动登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<EnvelopeResult<WechatLoginByAuthCodeData>> LoginByAuthCodeAsync(WechatLoginByAuthCodeRequest request);

        /// <summary>
        /// 注册即登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<EnvelopeResult<WechatLoginData>> RegisterIsLoginAsync(WechatRegisterIsLoginRequest request);
    }
}