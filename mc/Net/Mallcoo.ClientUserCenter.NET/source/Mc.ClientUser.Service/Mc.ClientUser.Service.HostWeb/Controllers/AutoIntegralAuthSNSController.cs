using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 用户自动积分授权
    /// </summary>
    public class AutoIntegralAuthSNSController : BaseApiController
    {
        private readonly IAutoIntegralAuthSNSService _autoIntegralAuthSnsService;

        public AutoIntegralAuthSNSController()
        {
            _autoIntegralAuthSnsService = new AutoIntegralAuthSNSService();
        }

        /// <summary>
        /// 用户自动积分授权创建
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> Create(AutoIntegralAuthSNSCreateRequest request)
        {
            return await _autoIntegralAuthSnsService.CreateAsync(request);
        }

        /// <summary>
        /// 用户自动积分授权是否已授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> Exists(AutoIntegralAuthSNSExistsRequest request)
        {
            return await _autoIntegralAuthSnsService.ExistsAsync(request);
        }
    }
}