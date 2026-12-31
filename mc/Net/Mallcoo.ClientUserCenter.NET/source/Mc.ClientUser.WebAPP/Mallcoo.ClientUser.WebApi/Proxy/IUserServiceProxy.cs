using System.Threading.Tasks;
using Mc.ClientUser.API.Business.Model;
using Mc.ClientUser.API.HostCore.Models;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;

namespace Mc.ClientUser.API.HostCore
{
    public interface IUserServiceProxy
    {
        IUserServiceProxy With(SNSType snsType);
        
        Task<EnvelopeResult> CheckCodeAsync(long mallID, string mobile, string code, SMSType smsType = SMSType.Register);
        Task<EnvelopeResult> CreateUserByBaseAsync(UserBaseInfoCreateSpec spec);
        Task<EnvelopeResult> SaveUserSNSTokenAsync(UserSNSTokenNotifyRequest request);

        /// <summary>
        /// 用户手机号和OpenID登录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <param name="openID"></param>
        /// <param name="lightUID"></param>
        /// <returns></returns>
        Task<UserLoginCModelResponse> LoginByMobileAndOpenIDAsync(long mallID, string mobile, string openID, string lightUID = "", string ip = "");

        /// <summary>
        /// 激活云闪付会员卡（通过更新会员卡方式）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="openID"></param>
        /// <returns></returns>
        Task<EnvelopeResult> CardActivateAsync(long mallID, long userID, string openID);
        
        Task<UserLoginCModelResponse> LoginByMobileAsync(long mallID, string mobile, string lightUID = "", string ip = "");
        Task<EnvelopeResult<YunShanFuMiniUserLoginCModel>> LoginByYunshanfuAsync(long mallID, string openID, string accessToken, string lightUID = "", string ip = "");
        
        Task<bool> IsAutoIntegralAuthAsync(long mallID, string appID, string openID);
        Task<EnvelopeResult> SaveAutoIntegralAuthAsync(long mallID, string appID, long userID, string openID);

        Task<string> GetLightUserIDAsync(long mallID, string openID, DataSource dataSource);
        Task<EnvelopeResult> GetTemplateIDAsync(long mallID);
        Task<UserGetResponse> GetUserByMobileAsync(long mallID, string mobile);
        Task<EnvelopeResult<MemberStateCModel>> GetMallCardStatusAsync(long mallID, long userID, string openID);
        Task<EnvelopeResult<AsyncOpenCardCModel>> GetAsyncOpenCardAsync(long mallID, long userID, string mobile);
        
        /// <summary>
        /// 获取用户会员信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        Task<EnvelopeResult<MallCardCModel>> GetMallCardAsync(long mallID, string mobile);

        /// <summary>
        /// 开通会员卡（如果不存在则创建会员，用户不存在则也会创建用户）
        /// </summary>
        /// <param name="mobile"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        Task<EnvelopeResult<UserLoginData>> UpsertMallCardAsync(string mobile, WechatLoginRequest spec);

        /// <summary>
        /// 根据OpenID登录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="openID"></param>
        /// <param name="isNotCreateUser">是否不创建用户</param>
        /// <param name="lightUID">轻用户ID</param>
        /// <returns></returns>
        Task<UserLoginCModelResponse> LoginWXAsync(long mallID, string openID, bool isNotCreateUser = false, string lightUID = "", string ip = "");
    }
}