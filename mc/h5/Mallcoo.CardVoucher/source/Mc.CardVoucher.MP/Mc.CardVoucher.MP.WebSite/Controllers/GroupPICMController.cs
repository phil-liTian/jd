using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 集团券投放渠道Controller
    /// </summary>
    public class GroupPICMController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 投放渠道业务
        /// </summary>
        private static PutInChannelService dcService = new PutInChannelService();

        /// <summary>
        /// 投放券管理服务
        /// </summary>
        private static PutInCouponManageService picmService = new PutInCouponManageService();
        #endregion 

        /// <summary>
        /// 卡券投放情况展示页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponList)]
        public async Task<ActionResult> CardVoucherPutInChannel()
        {
            var putinChannel = await dcService.GetAllPutInChannel();
            putinChannel.Insert(0, new PutInChannel() { ID = 0, Name = "全部" });
            ViewBag.slPutInChannel = new SelectList(putinChannel, "ID", "Name");

            ViewBag.Title = "券库存投放渠道";
            return View();
        }

        /// <summary>
        /// 获取卡券投放情况的分页信息
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponList)]
        public async Task<JsonResult> CardVoucherPutInPage(PutInCouponManageParam putinCM)
        {
            var data = await picmService.GetPageList(putinCM);
            data.Page = new Pager().GetJumperForAjax(putinCM.PageIndex, 10, data.Count, "CVP.PageSelect({0})");
            return Json(data);
        }

        /// <summary>
        /// 库存投放渠道数据导出
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_CouponList)]
        public async Task<JsonResult> CardVoucherPutInChannelExport(PutInCouponManageParam putinCM)
        {
            Result result = await picmService.CardVoucherPutInChannelExport(putinCM, int.Parse(WebConfig.Search_Minute), currentUser.ID);
            return Json(new { success = result.Code == Code.Success, mess = result.Message });
        }
    }
}