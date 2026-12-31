using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{

    [Route("[controller]/[action]")]
    /// <summary>
    /// 线下渠道签约账户
    /// </summary>
    public class OfflineAccountController : ApiControllerBase
    {
        /// <summary>
        /// offlineService
        /// </summary>
        private IOfflineAccountService OfflineAccountService;

        public OfflineAccountController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            OfflineAccountService = ObjectFactory.GetInstance<IOfflineAccountService>(_services);
        }



        /// <summary>
        /// 标记用户签约，需要验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<SignUserAuthResponse>> SignUserAuth(SignUserAuthRequest request)
        {
            return await OfflineAccountService.SignUserAuth(request);
        }

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<QueryUserAuthStatusResponse>> QueryUserAuthStatus(QueryUserAuthStatusRequest request)
        {
            return await OfflineAccountService.QueryUserAuthStatus(request);
        }


        /// <summary>
        /// 查询用户积分待提交状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            return await OfflineAccountService.QueryUserPointCommitStatus(request);
        }
    }
}
