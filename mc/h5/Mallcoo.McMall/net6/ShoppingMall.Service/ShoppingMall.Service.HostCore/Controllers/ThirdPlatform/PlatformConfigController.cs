using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.ContractModel.ThirdPlatform.Response;
using ShoppingMall.Service.ChengQuan;
using ShoppingMall.Service.HostCore.Filters;

namespace ShoppingMall.Service.HostCore.Controllers.ThirdPlatform
{
    /// <summary>
    /// 相关配置
    /// </summary>
    [Route("third/platform")]
    [ApiController]
    [OpenApiExceptionFilter]
    public class PlatformConfigController : ControllerBase
    {
        /// <summary>
        /// 获取账户余额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("get/balance")]
        public async Task<ResponseModel<GetAccountBalanceForCQModel>> GetBalance([FromBody] BaseForVirtualRequest request)
        {
            return await CQConfigService.GetInstance.GetBalance(request);
        }
    }
}
