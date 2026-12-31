using Mallcoo.PMS.Client;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.HostApi.Filters;
using Mc.ClientUser.MP.HostApi.Util;
using Mc.ClientUser.Util;
using Mc.ClientUser.MP.Service;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.MP.HostApi.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class PosTicketBonusController : BaseApiController
    {
        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusList)]
        public async Task<PosTicketBonusListResponse> List(PosTicketBonusListRequest request)
        {
            return await PosTicketBonusService.List(request);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusListExcel)]
        public async Task<PosTicketBonusExportResponse> Export(PosTicketBonusExportRequest request)
        {
            return await PosTicketBonusService.Export(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<PosTicketBonusEditResponse> Edit(PosTicketBonusEditRequest request)
        {
            return await PosTicketBonusService.Edit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<PosTicketBonusDetailResponse> Detail(PosTicketBonusDetailRequest request)
        {
            return await PosTicketBonusService.Detail(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<PosTicketBonusDoEditResponse> DoEdit(PosTicketBonusDoEditRequest request)
        {
            if (request.ForceSubmit && !CheckLoginUtil.IsHasPermission(PermissionList.CsTicketBonusForce))
            {
                return new PosTicketBonusDoEditResponse { Code = -199, Message = "抱歉，您暂无强制积分权限！" };
            }
            return await PosTicketBonusService.DoEdit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<PosTicketBonusReSubmitResponse> DoReSubmit(PosTicketBonusReSubmitRequest request)
        {
            return await PosTicketBonusService.ReSubmit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<PosTicketBonusBatchReSubmitResponse> DoBatchReSubmit(PosTicketBonusBatchReSubmitRequest request)
        {
            return await PosTicketBonusService.BatchReSubmit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<PosTicketBonusBatchRejectResponse> DoBatchRejectSubmit(PosTicketBonusBatchRejectRequest request)
        {
            return await PosTicketBonusService.BatchRejectSubmit(request, this.CurrentCMSUser);
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<ResponseModel<string>> ExtSave(PosTicketBonusExtSaveRequest request)
        {
            return await PosTicketBonusService.ExtSave(request);
        }

        [HttpGet]
        [CheckPermission(PermissionList.PosTicketBonusList, PermissionList.CsTicketBonusList, PermissionList.ConsBonusHistory)]
        public async Task<FileStreamResult> GetImage(long mallID, long id, string photo, double photoWidth, double photoHeight)
        {
            if (mallID <= 0 || string.IsNullOrEmpty(photo))
            {
                return null;
            }

            if (!photo.StartsWith("sp_mall"))
            {
                photo = WebConfig.img_folder + "/" + photo;
            }

            var imageUrl = ImageUtility.GetPhotoByUrl(photo, photoWidth, photoHeight);

            var imageStram = await ImageTools.GetImageStream(imageUrl);

            return new FileStreamResult(imageStram, "image/jpeg");
        }

        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit, PermissionList.CsTicketBonusEdit)]
        public async Task<Mc.ClientUser.Service.ContractModel.MPAPI.ReceiptDiscernResponse> DoReceiptDiscern(Mc.ClientUser.Service.ContractModel.MPAPI.ReceiptDiscernRequest request)
        {
            return await PosTicketBonusService.DoReceiptDiscern(request);
        }

        /// <summary>
        /// 拍照积分登记页装配（附加1/2、外币、金额提醒）
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit)]
        public async Task<PosTicketBonusRegisterConfigResponse> RegisterConfig(PosTicketBonusRegisterConfigRequest request)
        {
            return await PosTicketBonusService.RegisterConfig(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 拍照积分登记提交（入库待审核，不直接积分）
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionList.PosTicketBonusEdit, PermissionList.MgAddPosTicket)]
        public async Task<PosTicketBonusRegisterResponse> Register(PosTicketBonusRegisterRequest request)
        {
            return await PosTicketBonusService.Register(request, this.CurrentCMSUser);
        }
    }
}
