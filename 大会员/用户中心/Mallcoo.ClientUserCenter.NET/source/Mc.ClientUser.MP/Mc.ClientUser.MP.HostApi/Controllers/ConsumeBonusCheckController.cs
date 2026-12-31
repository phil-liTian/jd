using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class ConsumeBonusCheckController : BaseApiController
    {
        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusCheckList)]
        public async Task<ConsumeBonusCheckListResponse> List(ConsumeBonusCheckListRequest request)
        {
            return await ConsumeBonusCheckService.List(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusCheckList)]
        public async Task<ConsumeBonusCheckDetailResponse> Detail(ConsumeBonusCheckDetailRequest request)
        {
            return await ConsumeBonusCheckService.Detail(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusCheckList)]
        public async Task<ConsumeBonusCheckExportResponse> Export(ConsumeBonusCheckExportRequest request)
        {
            return await ConsumeBonusCheckService.Export(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusCheckOperate)]
        public async Task<ResponseModel<string>> Pass(ConsumeBonusCheckPassRequest request)
        {
            return await ConsumeBonusCheckService.Pass(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusCheckOperate)]
        public async Task<ResponseModel<string>> StartReturn(ConsumeBonusCheckStartReturnRequest request)
        {
            return await ConsumeBonusCheckService.StartReturn(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusCheckOperate)]
        public async Task<ResponseModel<string>> ResetReturn(ConsumeBonusCheckResetReturnRequest request)
        {
            return await ConsumeBonusCheckService.ResetReturn(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.ConsumeBonusCheckOperate)]
        public async Task<ResponseModel<string>> Discard(ConsumeBonusCheckDiscardRequest request)
        {
            return await ConsumeBonusCheckService.Discard(request, this.CurrentCMSUser);
        }
    }
}
