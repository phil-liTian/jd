using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{
    /// <summary>
    /// 代扣相关状态是否确认
    /// </summary>
    [Route("[controller]/[action]")]
    public class WithHoldingController : ApiControllerBase
    {
        private IWithHoldingService withHoldingService;

        public WithHoldingController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            withHoldingService = ObjectFactory.GetInstance<IWithHoldingService>(_services);
        }

        /// <summary>
        /// 分期试算
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Task<PayResponse<WithHoldingPlanCalculateResponse>> PlanCalculate(WithHoldingPlanCalculateRequest request)
        {
            return withHoldingService.PlanCalculate(request);
        }
               
    }
}
