using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.SmallTicketQrCode.Model;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.SmallTicketQrCode.Param;
using Mc.CardVoucher.ClientApp.Service.LAPP;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    public class SmallTicketQrCodeController : BaseApiController
    {
        /// <summary>
        /// 获取小票二维码扫码后的信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<GetSTQRCodeInfoModel>> GetSTQRCodeInfo(GetSTQRCodeInfoParam request)
        {
            var response = await SmallTicketQrCodeService.GetInstance.GetSTQrCodeInfo(request);
            return response;
        }

        /// <summary>
        /// 使用小票二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse> Use(UseParam request)
        {
            var response = await SmallTicketQrCodeService.GetInstance.UseByID(request, UID, WebConfig.Service_Lottery);
            return response;
        }
    }
}
