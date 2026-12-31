using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class QuickReplyController : BaseApiController
    {
        [HttpPost]
        [CheckPermission(PermissionList.PosTicketQuickReplyList)]
        public async Task<QuickReplyListResponse> List(QuickReplyListRequest request)
        {
            return await QuickReplyService.List(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        public async Task<ResponseModel<string>> Save(QuickReplySaveRequest request)
        {
            return await QuickReplyService.Save(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        public async Task<ResponseModel<string>> Del(QuickReplyDelRequest request)
        {
            return await QuickReplyService.Del(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketQuickReplyEdit)]
        public async Task<ResponseModel<bool>> CheckExist(QuickReplyCheckExistRequest request)
        {
            return await QuickReplyService.CheckExist(request);
        }
    }
}
