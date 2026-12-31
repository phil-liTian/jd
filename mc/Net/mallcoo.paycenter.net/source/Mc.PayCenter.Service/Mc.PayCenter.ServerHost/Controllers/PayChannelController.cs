using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 支付渠道相关能力
    /// </summary>
    [Route("[controller]/[action]")]
    public class PayChannelController : ApiControllerBase
    {
        /// <summary>
        /// payChannelService
        /// </summary>
        private IPayChannelService  payChannelService ;


        public PayChannelController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            payChannelService = ObjectFactory.GetInstance<IPayChannelService>(_services);
        }


        /// <summary>
        /// 查询支持的支付渠道列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<GetPayChannelSupportListResponse>> GetPayChannelSupportList(GetPayChannelSupportListRequest request)
        {
            return await payChannelService.GetPayChannelSupportList(request);
        }
    }
}
