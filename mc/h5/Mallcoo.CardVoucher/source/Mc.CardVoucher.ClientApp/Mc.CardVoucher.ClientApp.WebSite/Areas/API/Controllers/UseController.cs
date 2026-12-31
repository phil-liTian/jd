using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.CardVoucher.ClientApp.Service.Lapp;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 平台核销券Api
    /// </summary>
    public class UseController : BaseApiController
    {
        private static UseCouponService useCouponService = new UseCouponService();

        #region 根据券ID获取券明细信息（券详情页面适用）
        /// <summary>
        /// 根据券ID获取券明细信息（券详情页面适用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<GetDetailByIDModel>> GetDetailByCodeAndMpUser(GetDetailByCodeAndMpUserRequest request)
        {
            return await useCouponService.GetDetailByCodeAndMpUser(UID, request, WebConfig.Client_Use_Permission);
        }
        #endregion

        #region 核销券
        /// <summary>
        /// 核销券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse> UseCoupon(UseCouponRequest request)
        {
            return await useCouponService.UseCoupon(UID, request, WebConfig.Client_Use_Permission);
        }
        #endregion
    }
}
