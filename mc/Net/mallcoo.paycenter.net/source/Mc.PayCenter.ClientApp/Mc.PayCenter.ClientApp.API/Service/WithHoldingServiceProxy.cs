using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;

namespace Mc.PayCenter.ClientApp.API
{
    /// <summary>
    /// 
    /// </summary>
    public interface IWithHoldingServiceProxy
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<WithHoldingPlanCalculateResponse>> PlanCalculate(WithHoldingPlanCalculateRequest request);
    }

    /// <summary>
    /// 
    /// </summary>
    public class WithHoldingServiceProxy : IWithHoldingServiceProxy
    {
        /// <summary>
        /// 查询分期信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<WithHoldingPlanCalculateResponse>> PlanCalculate(WithHoldingPlanCalculateRequest request)
        {
            return await PayService.Instance.PlanCalculateAsync(request);
        }
    }
}
