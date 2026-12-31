using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;

namespace Mc.PayCenter.ClientApp.API
{
    /// <summary>
    /// 线下账号相关
    /// </summary>
    public interface IOfflineAccountServiceProxy
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<SignUserAuthResponse>> SignUserAuth(SignUserAuthRequest request);

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<QueryUserAuthStatusResponse>> QueryUserAuthStatus(QueryUserAuthStatusRequest request);
        /// <summary>
        /// 查询用户待积分提交状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request);
    }

    /// <summary>
    /// 线下账号相关接口
    /// </summary>
    public class OfflineAccountServiceProxy: IOfflineAccountServiceProxy
    {
        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserAuthStatusResponse>> QueryUserAuthStatus(QueryUserAuthStatusRequest request)
        {
            return await PayService.Instance.QueryUserAuthStatusAsync(request);
        }

        /// <summary>
        /// 标记用户签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SignUserAuthResponse>> SignUserAuth(SignUserAuthRequest request)
        {
            return await PayService.Instance.SignUserAuthAsync(request);
        }


        /// <summary>
        /// 查询用户待积分提交状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            return await PayService.Instance.QueryUserPointCommitStatusAsync(request);
        }
    }
}
