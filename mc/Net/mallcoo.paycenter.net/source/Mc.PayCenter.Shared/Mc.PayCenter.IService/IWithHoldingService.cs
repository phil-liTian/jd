using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 
    /// </summary>
    public interface IWithHoldingService
    {
        /// <summary>
        /// 确认用户是否开通代扣账户
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<WithHoldingCheckUserStatusResponse>> CheckUserStatus(WithHoldingCheckUserStatusRequest request);

        /// <summary>
        /// 获取白条开通相关参数
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<WithHoldingGetOpenParamsResponse>> GetOpenParams(WithHoldingGetOpenParamsRequest request);

        /// <summary>
        /// 分期试算
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<WithHoldingPlanCalculateResponse>> PlanCalculate(WithHoldingPlanCalculateRequest request);

        /// <summary>
        /// 验证码发送，适用于验证环节
        /// </summary>
        /// <returns></returns>
        Task<PayResponse<WithHoldingAuthCodeSendResponse>> AuthCodeSend(WithHoldingAuthCodeSendRequest request);
    }
}
