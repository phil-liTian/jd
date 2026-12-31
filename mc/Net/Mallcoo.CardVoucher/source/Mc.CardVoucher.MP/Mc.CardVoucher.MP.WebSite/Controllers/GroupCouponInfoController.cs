using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.WebSite.ControllerPublic;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 集团券明细Controller
    /// </summary>
    public class GroupCouponInfoController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// 投放渠道业务
        /// </summary>
        private static PutInChannelService dcService = new PutInChannelService();

        /// <summary>
        /// 卡券详细信息服务
        /// </summary>
        private CardVoucherInfoService cviService = new CardVoucherInfoService();

        /// <summary>
        /// 券明细Controller公用能力
        /// </summary>
        private static CouponInfoPublic couponInfoPublic = new CouponInfoPublic();

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();
        #endregion

        #region 券明细列表

        /// <summary>
        /// 券明细列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_VoucherDetailsList)]
        public async Task<ActionResult> VoucherDetailsList()
        {
            PutInChannel pic = new PutInChannel();
            var data = await dcService.GetPageList(pic, 100, 1);
            ViewBag.PICList = data.Data;

            ViewBag.MallListJson = Newtonsoft.Json.JsonConvert.SerializeObject(await cmsService.GetMallBaseInfoList(ViewBag.mgroupID, 0));

            ViewBag.ptShowList = new SelectList(await PlatformService.GetInstance.GetPTObjShowByMall(0), "ID", "Name");

            return View("~/Views/CardVoucher/VoucherDetailsList.cshtml");
        }

        /// <summary>
        /// 券明细列表
        /// </summary>
        /// <param name="cvi">券实体</param>
        /// <param name="createTimeBegin">开始时间</param>
        /// <param name="createTimeEnd">开始时间</param>
        /// <param name="operatorTimeBegin">操作时间</param>
        /// <param name="operatorTimeEnd">操作时间</param>
        /// <param name="delTimeBegin">删除时间</param>
        /// <param name="delTimeEnd">删除时间</param>
        /// <param name="verdueTimeBegin">过期时间</param>
        /// <param name="verdueTimeEnd">过期时间</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_VoucherDetailsList)]
        public async Task<ActionResult> VoucherDetailsListView(VoucherDetailsListViewNoNumber param)
        {
            await couponInfoPublic.HandleSearchWhere(param);
            var data = await cviService.GetPageWithOutPageNumber(param);

            long prevPageID = 0;
            long nextPageID = 0;
            if (data.Code == Code.Success && data.Data.Count > 0)
            {
                #region 敏感数据处理
                foreach (CardVoucherInfo coupon in data.Data)
                {
                    if (string.IsNullOrEmpty(coupon.Mobile))
                    {
                        coupon.Mobile = "---";
                        continue;
                    }

                    coupon.Mobile = PrivacyDataBusiness.ReplaceMobile(Identity.CMSUser, coupon.Mobile, DataPermissionType.Query);
                }
                #endregion

                prevPageID = data.Data.Max(x => x.ID);
                nextPageID = data.Data.Min(x => x.ID);

                List<long> cav2IDs = data.Data.Select(x => x.CAV2ID).Distinct().ToList();
                ViewBag.CVRuleList = await cvrService.GetPageAffiliateList(cav2IDs);
                ViewBag.PutInChannelList = await dcService.GetAllPutInChannel();
                ViewBag.UseChannelList = await UseChannelService.GetInstance.GetAll();
                ViewBag.VerifiRuleList = await cvrService.GetVerifiRuleListByVersionIDs(data.Data.Select(x => x.VerifiRuleVersionID).Distinct());
            }

            var pager = new Pager().GetJumperForAjaxNoNumber(param.PageIndex, param.PageSize, data.Count
                , prevPageID.ToString(), nextPageID.ToString(), "VDL.getList({0},{1},{2})");

            ViewBag.VCodeShow = couponInfoPublic.GetVCodeShow(param.VCode);
            //是否需要脱敏（不需要脱敏就要展示券码，否则还是以前的券码展示逻辑）
            if (!PrivacyDataBusiness.CheckCouponVCode(Identity.CMSUser, DataPermissionType.Query))
            {
                ViewBag.VCodeShow = false;
            }
            ViewBag.List = data.Data;
            ViewBag.pager = pager;

            ViewBag.IsGroup = 1;

            return View("~/Views/CardVoucher/VoucherDetailsListView.cshtml");
        }

        /// <summary>
        /// 券明细列表导出Excel
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Group_VoucherDetailsExport)]
        public async Task<JsonResult> VoucherDetailExport(VoucherDetailsListViewNoNumber param)
        {
            dynamic result = await couponInfoPublic.VoucherDetailExport(param, currentUser.ID);
            return Json(result);
        }

        #endregion
    }
}