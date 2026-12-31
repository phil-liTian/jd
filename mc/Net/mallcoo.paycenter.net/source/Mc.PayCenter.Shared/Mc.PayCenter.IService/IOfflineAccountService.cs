using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface IOfflineAccountService
    {
        /// <summary>
        /// 标记用户签约，需要验证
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
        /// 查询用户积分待提交状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request);
    }
}
