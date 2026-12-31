using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 分期controller
    /// </summary>
    public class WithHoldingController : ApiControllerBase
    {
        private readonly PayApplication _app;

        public WithHoldingController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _app = ObjectFactory.GetInstance<PayApplication>(_services);
        }

        /// <summary>
        /// 查询分期信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<WithHoldingPlanCalculateResponse>> PlanCalculate(WithHoldingPlanCalculateRequest request)
        {
            return await _app.PlanCalculate(request);
        }
    }
}
