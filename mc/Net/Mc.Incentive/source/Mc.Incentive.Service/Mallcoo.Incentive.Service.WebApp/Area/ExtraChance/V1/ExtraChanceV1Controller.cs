using Mc.Incentive.Service.ContractModel.DTO.V1.ExtraChance;
using Mc.Incentive.Service.ExtraChance;
using Mc.Incentive.Service.HostCore.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Service.HostCore.Area.ExtraChance.V1
{
    /// <summary>
    /// 用户额外参与机会Controller V1
    /// </summary>
    [Route("ExtraChance/V1")]
    public class ExtraChanceV1Controller : BaseController
    {
        #region 单次发放用户额外参与机会
        /// <summary>
        /// 单次发放用户额外参与机会
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [Route("SendChance")]
        [HttpPost]
        public async Task<SendChanceResponse> SendChance(SendChanceRequest request)
        {
            return await SendChanceService.GetInstance.SendChance(request);
        }
        #endregion

        #region 批量发放用户额外参与机会
        /// <summary>
        /// 批量发放用户额外参与机会
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [Route("SendChanceBatch")]
        [HttpPost]
        public async Task<SendChanceBatchResponse> SendChanceBatch(SendChanceBatchRequest request)
        {
            return await SendChanceService.GetInstance.SendChanceBatch(request);
        }
        #endregion
    }
}
