using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    ///线下账号相关 
    /// </summary>
    public partial class PayService
    {
        #region 标记用户签约

        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SignUserAuthResponse>> SignUserAuthAsync(SignUserAuthRequest request)
        {
            return await _client.PostAsync<SignUserAuthRequest, PayResponse<SignUserAuthResponse>>(Resource.OfflineAccountSignUserAuth, request);
        }

        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<SignUserAuthResponse> SignUserAuth(SignUserAuthRequest request)
        {
            return _client.Post<SignUserAuthRequest, PayResponse<SignUserAuthResponse>>(Resource.OfflineAccountSignUserAuth, request);
        }

        #endregion



        #region 查询用户授权状态

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserAuthStatusResponse>> QueryUserAuthStatusAsync(QueryUserAuthStatusRequest request)
        {
            return await _client.PostAsync<QueryUserAuthStatusRequest, PayResponse<QueryUserAuthStatusResponse>>(Resource.OfflineAccountQueryUserAuthStatus, request);
        }

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<QueryUserAuthStatusResponse> QueryUserAuthStatus(QueryUserAuthStatusRequest request)
        {
            return _client.Post<QueryUserAuthStatusRequest, PayResponse<QueryUserAuthStatusResponse>>(Resource.OfflineAccountQueryUserAuthStatus, request);
        }

        #endregion

        #region  查询用户待提交积分状态

        /// <summary>
        /// 同步查询用户待提交积分状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<QueryUserPointCommitStatusResponse> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            return _client.Post<QueryUserPointCommitStatusRequest, PayResponse<QueryUserPointCommitStatusResponse>>(Resource.OfflineAccountQueryUserPointCommitStatus, request);
        }

        /// <summary>
        /// 异步查询用户待提交积分状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatusAsync(QueryUserPointCommitStatusRequest request)
        {
            return await _client.PostAsync<QueryUserPointCommitStatusRequest, PayResponse<QueryUserPointCommitStatusResponse>>(Resource.OfflineAccountQueryUserPointCommitStatus, request);
        }
        #endregion
    }
}
