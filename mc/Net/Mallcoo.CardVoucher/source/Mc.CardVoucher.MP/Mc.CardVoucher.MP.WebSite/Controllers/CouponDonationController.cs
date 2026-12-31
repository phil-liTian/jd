using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.Donation;
using Mc.CardVoucher.MP.Service.Info;
using Mc.CardVoucher.MP.WebSite.ControllerPublic;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 券转赠Controller
    /// </summary>
    public class CouponDonationController : BaseController
    {
        /// <summary>
        /// 券明细Controller公用能力
        /// </summary>
        private static CouponInfoPublic couponInfoPublic = new CouponInfoPublic();

        /// <summary>
        /// 券转赠记录列表页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_VoucherDetailsList)]
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 券转赠记录列表页面 - table
        /// </summary>
        /// <param name="param">查询对象</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_VoucherDetailsList)]
        public async Task<ActionResult> ListView(DonationPageListView param)
        {
            var data = await CouponDonationService.GetInstance.GetPage(param, Identity.CMSUser);

            ViewBag.pager = new Pager().GetJumperForAjax(param.PageIndex, param.PageSize, data.Count, "donationList.getList({0})");

            ViewBag.Data = data;
            ViewBag.VCodeShow = couponInfoPublic.GetVCodeShow(param.VCode);

            return View();
        }

        /// <summary>
        /// 券转增列表导出excel
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_DonationList_Export)]
        public async Task<JsonResult> RequestExport(DonationPageListView param)
        {
            Result result = await CouponDonationService.GetInstance.RequestExport(param, int.Parse(WebConfig.Search_Minute), currentUser.ID);
            return Json(result);
        }
    }
}