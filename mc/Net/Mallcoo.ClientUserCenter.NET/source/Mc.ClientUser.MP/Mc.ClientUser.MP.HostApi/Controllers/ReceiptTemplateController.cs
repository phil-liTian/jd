using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel.MPAPI;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class ReceiptTemplateController : BaseApiController
    {
        [HttpPost]
        // 拍照审核页（PosTicketBonusEdit）也消费对内模板图；猫管家代传共用
        [CheckPermission(PermissionList.CsTicketBonusEdit, PermissionList.PosTicketBonusEdit, PermissionList.MgAddPosTicket)]
        public async Task<ShopReceiptTemplateGetResponse> GetShopTemplate(ShopReceiptTemplateGetRequest request)
        {
            return await ReceiptTemplateService.GetShopTemplate(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit, PermissionList.ConsumeBonusCheckList)]
        public async Task<DiscardReasonListResponse> DiscardReasonList(DiscardReasonListRequest request)
        {
            return await ReceiptTemplateService.DiscardReasonList(request);
        }
    }
}
