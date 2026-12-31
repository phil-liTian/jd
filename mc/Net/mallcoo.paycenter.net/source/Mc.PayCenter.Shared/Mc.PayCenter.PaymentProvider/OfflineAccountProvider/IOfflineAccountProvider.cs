using Mc.PayCenter.Entity;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 线下签约账户
    /// </summary>
    public interface IOfflineAccountProvider
    {
        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<SignUserAuthResponse> SignUserAuth(SignUserAuthRequest request);
        /// <summary>
        /// 查询用户签约信息
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
         //Task<ChannelRspResult> QueryUserSign(QueryUserAuthTask task);


        Task<ChannelRspResult> DoQueryUserSign(QueryUserAuthTask task);

        /// <summary>
        /// 查询用户签约信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<SDK.McNotify.UserAuthQueryResult> QueryUserSign(long mallId, string appId, string channelUserId, long userId = 0);
        /// <summary>
        /// 查询用户待积分提交状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request);
    }
}
