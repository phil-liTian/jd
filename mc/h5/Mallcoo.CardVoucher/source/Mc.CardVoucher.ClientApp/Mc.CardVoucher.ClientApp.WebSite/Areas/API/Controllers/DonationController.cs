using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Donation;
using Mc.Coupon.API.ClientCode;
using Mc.Mobile.API.Util.Filters;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 券转赠controller
    /// </summary>
    public class DonationController : BaseApiController
    {
        #region 创建转赠
        /// <summary>
        /// 创建转赠
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<LappResponse<Coupon.API.ContractModel.DTO.V1.Donation.CreateDonationModel>> Create(CreateDonationParam request)
        {
            var createRequest = new Coupon.API.ContractModel.DTO.V1.Donation.CreateDonationParam()
            {
                CouponID = request.CouponID,
                VCode = request.VCode,
                MallID = request.MallID,
                UserID = UID
            };
            var createResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CreateDonationAsync(createRequest);

            LappResponse<Coupon.API.ContractModel.DTO.V1.Donation.CreateDonationModel> response = new LappResponse<Coupon.API.ContractModel.DTO.V1.Donation.CreateDonationModel>()
            {
                Code = (ClientCode.Code)createResponse.Code,
                Message = createResponse.Message,
                Data = createResponse.Data
            };
            return response;
        }
        #endregion

        #region 领取转赠
        /// <summary>
        /// 领取转赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<LappResponse> Receive(ReceiveDonationParam request)
        {
            var receiveRequest = new Coupon.API.ContractModel.DTO.V1.Donation.ReceiveDonationParam()
            {
                MallID = request.MallID,
                DonationNo = request.DonationNo,
                UserID = UID
            };
            var receiveResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.ReceiveDonationAsync(receiveRequest);

            LappResponse response = new LappResponse()
            {
                Code = (ClientCode.Code)receiveResponse.Code,
                Message = receiveResponse.Message
            };
            return response;
        }
        #endregion

        #region 获取转赠记录信息
        /// <summary>
        /// 获取指定转赠信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckUserToken(IsThrowException = false)]
        [HttpPost]
        public async Task<LappResponse<GetDonationInfoByNoModel>> GetByNo(GetDonationInfoByNoParam request)
        {
            var getDonationRequest = new Coupon.API.ContractModel.DTO.V1.Donation.GetDonationInfoByNoParam()
            {
                MallID = request.MallID,
                DonationNo = request.DonationNo
            };
            var getDonationResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetDonationInfoByNoAsync(getDonationRequest);

            LappResponse<GetDonationInfoByNoModel> response = new LappResponse<GetDonationInfoByNoModel>()
            {
                Code = (ClientCode.Code)getDonationResponse.Code,
                Message = getDonationResponse.Message,
                Data = ModelConverter.ConvertObject<Coupon.API.ContractModel.DTO.V1.Donation.GetDonationInfoByNoModel, GetDonationInfoByNoModel>(getDonationResponse.Data)
            };
            if (response.Data != null)
            {
                if (response.Data.DonationCouponInfo != null)
                {
                    //券类型描述处理
                    response.Data.DonationCouponInfo.TypeDesc = response.Data.DonationCouponInfo.Type.GetDesc();
                }
                #region 是否登陆验证
                response.Data.IsLogin = UID > 0;
                #endregion
            }
            return response;
        }
        #endregion
    }
}