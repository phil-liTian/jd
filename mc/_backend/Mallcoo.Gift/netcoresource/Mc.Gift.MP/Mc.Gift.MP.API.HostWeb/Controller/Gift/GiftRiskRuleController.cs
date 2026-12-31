using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Risk;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    [CheckPermission(PermissionList.GiftRiskRuleManage)]
    public class GiftRiskRuleController : BaseController
    {
        private readonly GiftRiskRuleService service;
        public GiftRiskRuleController(GiftRiskRuleService service)
        {
            this.service = service;
        }

        [HttpPost]
        public Task<BasePageResponse<GiftRiskRuleModel>> GetPageList(GiftRiskRulePageRequest request) => service.GetPageList(request);
        [HttpPost]
        public Task<BaseResponse<GiftRiskRuleModel>> GetInfo(BaseIDRequest request) => service.GetInfo(request);
        [HttpPost]
        public Task<BaseResponse<long>> Save(GiftRiskRuleSaveRequest request) => service.Save(request);
        [HttpPost]
        public Task<BaseResponse<long>> UpdateStatus(GiftRiskRuleStatusRequest request) => service.UpdateStatus(request);
        [HttpPost]
        public Task<BaseResponse<long>> Delete(BaseIDRequest request) => service.Delete(request);
        [HttpPost]
        public Task<BasePageResponse<GiftRiskGiftModel>> GetGiftPageList(GiftRiskGiftPageRequest request) => service.GetGiftPageList(request);
    }
}
