using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 券检查Controller
    /// </summary>
    public class CouponCheckController : BaseApiController
    {
        #region 用户指定券与商场距离校验
        /// <summary>
        /// 用户指定券与商场距离校验
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<LappResponse<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckUseDistModel>> CheckUseDist(CheckUseDistParam request)
        {
            var checkUseDistRequest = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckUseDistParam()
            {
                MallID = request.MallID,
                Loc = Mc.Util.ModelConverter.ConvertObject<Location, Coupon.API.ContractModel.DTO.V1.OperatingCoupon.Location>(request.Loc),
                UserID = UID,
                VCodeList = request.VCodeList,
                CouponIDList = request.CouponIDList,
                CoordinateType = (Coupon.API.ContractModel.Enum.CoordinateType)request.CoordinateType
            };
            var checkUseDistResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckUseDistAsync(checkUseDistRequest);


            LappResponse<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckUseDistModel> response = new LappResponse<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckUseDistModel>()
            {
                Code = (ClientCode.Code)checkUseDistResponse.Code,
                Message = checkUseDistResponse.Message,
                Data = checkUseDistResponse.Data
            };

            return response;
        }
        #endregion
    }
}