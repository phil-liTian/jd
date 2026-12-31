using Mc.Mobile.API.Util.Filters;
using Mc.PayCenter.Client;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 线下账号接口
    /// </summary>
    public class OfflineAccountController: ApiControllerBase
    {
        static PayApplication _app;
        public OfflineAccountController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _app = ObjectFactory.GetInstance<PayApplication>(_services);
        }


        /// <summary>
        /// 标记线下渠道用户授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<SignUserAuthResponse>> SignOfflineUserAuth(SignUserAuthRequest request)
        {
            request.UserId = UID;
            var result = await BusinessCircleService.Instance.SignUserAuthAsync(request);
            return transform(result);
        }


        /// <summary>
        /// 标记线下渠道用户授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<QueryUserAuthStatusResponse>> QueryUserAuthStatus(QueryUserAuthStatusRequest request)
        {
            request.UserId = UID;
            var result = await BusinessCircleService.Instance.QueryUserAuthStatusAsync(request);
            return transform(result);
        }


        /// <summary>
        /// 查询用户积分带提交状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            var result = await BusinessCircleService.Instance.QueryUserPointCommitStatusAsync(request);
            return transform(result);
        }
    }
}
