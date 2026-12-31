using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.MP.HostApi.Util;
using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class CsTicketBonusController : BaseApiController
    {
        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusList)]
        public async Task<CsTicketBonusListResponse> List(CsTicketBonusListRequest request)
        {
            return await CsTicketBonusService.List(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusListExcel)]
        public async Task<CsTicketBonusExportResponse> Export(CsTicketBonusExportRequest request)
        {
            return await CsTicketBonusService.Export(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<CsTicketBonusEditResponse> Edit(CsTicketBonusEditRequest request)
        {
            return await CsTicketBonusService.Edit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<CsTicketBonusDetailResponse> Detail(CsTicketBonusDetailRequest request)
        {
            return await CsTicketBonusService.Detail(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<CsTicketBonusDoEditResponse> DoEdit(CsTicketBonusDoEditRequest request)
        {
            if (request.ForceSubmit && !CheckLoginUtil.IsHasPermission(PermissionList.CsTicketBonusForce))
            {
                var res = new CsTicketBonusDoEditResponse();
                res.Code = -199;
                res.Message = "抱歉，您暂无强制积分权限！";
                return res;
            }
            return await CsTicketBonusService.DoEdit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<CsTicketBonusReSubmitResponse> DoReSubmit(CsTicketBonusReSubmitRequest request)
        {
            return await CsTicketBonusService.ReSubmit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<CsTicketBonusBatchReSubmitResponse> DoBatchReSubmit(CsTicketBonusBatchReSubmitRequest request)
        {
            return await CsTicketBonusService.BatchReSubmit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<ResponseModel<string>> ExtSave(CsTicketBonusExtSaveRequest request)
        {
            return await CsTicketBonusService.ExtSave(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<CsConsumeBonusCheckResponse> ConsumeBonusCheck(CsConsumeBonusCheckRequest request)
        {
            return await CsTicketBonusService.ConsumeBonusCheck(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 按店名查店铺。客服台/拍照编辑权限，或猫管家代传权限。
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit, PermissionList.PosTicketBonusEdit, PermissionList.MgAddPosTicket)]
        public async Task<ShopSearchResponse> ShopSearch(ShopSearchRequest request)
        {
            return await CsTicketBonusService.ShopSearch(request);
        }

        /// <summary>
        /// 同小票历史录入查询(最近一笔已审核记录)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<SameReceiptHistoryResponse> GetSameReceiptHistory(SameReceiptHistoryRequest request)
        {
            return await CsTicketBonusService.GetSameReceiptHistory(request);
        }
    }
}
