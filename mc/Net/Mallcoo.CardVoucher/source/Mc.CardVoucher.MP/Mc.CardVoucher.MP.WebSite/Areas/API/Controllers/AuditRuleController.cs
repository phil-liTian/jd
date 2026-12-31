using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Audit;
using Mc.CardVoucher.MP.Service.Audit;
using Mc.CardVoucher.MP.WebSite.Areas.API.Filters;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 券模板审核 api
    /// </summary>
    public class AuditRuleController : BaseController
    {
        #region 券模板审核
        /// <summary>
        /// 券模板审核
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Config_ShopRuleAudit)]
        [HttpPost]
        public async Task<Result> Audit(AuditRuleRequest request)
        {
            return await AuditRuleService.GetInstance.Audit(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }
        #endregion

        #region 获取要审核的券模板相关信息
        /// <summary>
        /// 获取要审核的券模板相关信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Config_ShopRuleAudit)]
        [HttpPost]
        public async Task<Result<GetAuditRuleInfoModel>> GetAuditRuleInfo(GetAuditRuleInfoRequest request)
        {
            return await AuditRuleService.GetInstance.GetAuditRuleInfo(request);
        }
        #endregion
    }
}