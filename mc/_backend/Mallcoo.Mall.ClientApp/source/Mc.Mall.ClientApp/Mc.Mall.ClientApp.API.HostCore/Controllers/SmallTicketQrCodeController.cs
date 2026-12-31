using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    public class SmallTicketQrCodeController: BaseApiController
    {
        /// <summary>
        /// 获取小票二维码扫码后的信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<GetSTQRCodeInfoModel>> GetSTQRCodeInfo(GetSTQRCodeInfoParam request)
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
        public async Task<ResponseModel> Use(GetSTQRCodeInfoParam request)
        {
            var response = await SmallTicketQrCodeService.GetInstance.UseByID(request, UID, Util.WebConfig.Service_Lottery);
            return response;
        }

        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<Mall.Service.ContractModel.GetPQRTCodeCouponInfoBySTQCIDModel>> GetInfoByID(GetPQRTCodeCouponInfoParam request)
        {
            var result = new ResponseModel<Mall.Service.ContractModel.GetPQRTCodeCouponInfoBySTQCIDModel>();
            var param = new Mall.Service.ContractModel.GetPQRTCodeCouponInfoBySTQCID()
            {
                STQCID = request.ID
            };
            var getResult = await Mc.Mall.Client.APIClient.GetInstance.GetCardVoucherRuleBySCIID(request: param);
            result.Code = getResult.Code;
            result.Message = getResult.Message;
            if (getResult.Code == 1)
            {
                result.Data = getResult.Data;
            }
            return result;
        }
    }
}
