using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    public partial class PayService
    {
        #region 代扣身份相关

        /// <summary>
        /// 分期试算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<WithHoldingPlanCalculateResponse>> PlanCalculateAsync(WithHoldingPlanCalculateRequest request)
        {
            return await _client.PostAsync<WithHoldingPlanCalculateRequest, PayResponse<WithHoldingPlanCalculateResponse>>(Resource.WithHoldingPlanCalculate, request);
        }

        /// <summary>
        /// 分期试算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<WithHoldingPlanCalculateResponse> PlanCalculate(WithHoldingPlanCalculateRequest request)
        {
            return _client.Post<WithHoldingPlanCalculateRequest, PayResponse<WithHoldingPlanCalculateResponse>>(Resource.WithHoldingPlanCalculate, request);
        }

        #endregion
    }
}
