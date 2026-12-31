using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.MP.Service.Info;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Mc.Coupon.API.ContractModel.DTO.V1.LifeCycle;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 券生命周期
    /// </summary>
    public class CouponLifeController : BaseController
    {
        #region 获取券对应的生命周期列表
        /// <summary>
        /// 获取券对应的生命周期列表
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_VoucherDetailsList)]
        [HttpPost]
        public async Task<MPResponse<List<GetLifeListByCouponModel>>> GetLifeListByCoupon(GetListByIDOrVCodeParam request)
        {
            return await CouponLifeService.GetInstance.GetLifeListByCoupon(request);
        }
        #endregion
    }
}