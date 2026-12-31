using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.HostCore.Controllers;
using Mc.Incentive.Service.Rule;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.Service.HostCore.Area.IncentiveRule.V1
{
    /// <summary>
    /// 满赠规格信息Controller V1
    /// </summary>
    [Route("IncentiveRule/V1")]
    public class IncentiveRuleV1Controller : BaseController
    {
        #region 获取满赠规则列表，支持分页
        /// <summary>
        /// 获取满赠规则列表，支持分页 (提供给IMS额外参与机会)
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [Route("GetRuleInfoList")]
        [HttpPost]
        public async Task<GetRuleInfoListResponse> GetRuleInfoList(GetRuleInfoListRequest request)
        {
            return await RuleInfoService.GetInstance.GetRuleInfoList(request);
        }
        #endregion
    }
}
