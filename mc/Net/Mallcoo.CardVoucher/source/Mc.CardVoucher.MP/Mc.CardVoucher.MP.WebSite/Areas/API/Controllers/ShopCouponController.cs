using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Info;
using Mc.CardVoucher.MP.WebSite.Areas.API.Filters;
using Mc.CardVoucher.MP.WebSite.ControllerPublic;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 商家券明细Api Controller
    /// </summary>
    public class ShopCouponController : BaseController
    {

        #region Init

        /// <summary>
        /// 卡券详细信息服务
        /// </summary>
        private CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// 券明细Controller公用能力
        /// </summary>
        private static CouponInfoPublic couponInfoPublic = new CouponInfoPublic();
        #endregion

        /// <summary>
        /// 分页获取商户券明细列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_VoucherDetailsList)]
        [HttpPost]
        public async Task<Result<List<CouponInfoPageModel>>> GetCouponInfoPage(GetCouponInfoPageRequest request)
        {
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return new Result<List<CouponInfoPageModel>>() { Code = Code.ParameterError, Message = "商场和商户ID必填" };
            }

            VoucherDetailsListView param = Mc.Util.ModelConverter.ConvertObject<GetCouponInfoPageRequest, VoucherDetailsListView>(request);
            param.MPLevelType = MPLevelType.Shop;
            param.BlevelType = BlevelType.Shop;
            await couponInfoPublic.HandleSearchWhere(param);

            return await CouponInfoService.GetInstance.GetCouponInfoPage(param);
        }

        /// <summary>
        /// 根据券ID获取其明细信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_VoucherDetailsList)]
        [HttpPost]
        public async Task<Result<CouponDetailModel>> GetCouponDetail(GetCouponDetailRequest request)
        {
            if (request == null || request.MallID <= 0 || request.ShopID <= 0)
            {
                return new Result<CouponDetailModel>() { Code = Enum.Code.ParameterError, Message = "商场和商户ID必填" };
            }

            return await CouponInfoService.GetInstance.GetCouponDetail(request);
        }
    }
}