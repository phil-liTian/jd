using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using Mc.MemberPro.MP.Service;
using Mc.MemberPro.MP.WebSite.Core;
using Mc.MemberPro.MP.WebSite.Filters;
using Mc.MemberPro.MP.WebSite.Util;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.MemberPro.Entity;
using Mc.MemberPro.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Mc.MemberPro.Business;

namespace Mc.MemberPro.MP.WebSite.Controllers
{
    public class MemberPlusRedeemCodeDetailController : BaseController
    {
        #region 初始化

        private readonly RedeemCodeDetailRepo redeemCodeDetailRepo;

        private readonly RedeemCodeRepo redeemCodeRepo;

        private readonly PriceSpecRepo priceSpecRepo;

        private readonly CardLevelRepo cardLevelRepo;

        private readonly RedeemCodeDetailService redeemCodeDetailService;

        private readonly UserService userService;

        private readonly PriceSpecService priceSpecService;

        public MemberPlusRedeemCodeDetailController(RedeemCodeDetailRepo redeemCodeDetailRepo, RedeemCodeRepo redeemCodeRepo
            , PriceSpecRepo priceSpecRepo, CardLevelRepo cardLevelRepo, RedeemCodeDetailService redeemCodeDetailService, UserService userService, PriceSpecService priceSpecService)
        {
            this.redeemCodeDetailRepo = redeemCodeDetailRepo;
            this.redeemCodeRepo = redeemCodeRepo;
            this.priceSpecRepo = priceSpecRepo;
            this.cardLevelRepo = cardLevelRepo;
            this.redeemCodeDetailService = redeemCodeDetailService;
            this.userService = userService;
            this.priceSpecService = priceSpecService;
        }
        #endregion

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusRedeemCodeDetailList)]
        public ActionResult List(long? redeemCodeID)
        {
            ViewBag.redeemCodeID = redeemCodeID;
            return View();

        }

        /// <summary>
        /// 列表详情页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusRedeemCodeDetailList)]
        public async Task<ActionResult> ListView(long mallID, string cardNo, string mobile, RedeemCodeStatus? redeemCodeStatu, long? redeemCodeID,
            DateTime? startexpireTime, DateTime? endexpireTime,
            DateTime? startenableTime, DateTime? endenableTime,
            DateTime? startredeemTime, DateTime? endredeemTime,
            long cardLevelID, string redeemCode, long autoSkuID,
            string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            try
            {
                //获取卡级对应的规格ID集合
                List<long> skuIDList = await priceSpecService.GetIDsByCardLevel(mallID, cardLevelID);

                long userID = await userService.GetUserIDByCardOrMobile(mallID, 0, mobile, cardNo);
                var list = await redeemCodeDetailRepo.GetList(mallID, userID, redeemCodeStatu, redeemCodeID, startexpireTime, endexpireTime, startenableTime, endenableTime, startredeemTime, endredeemTime, skuIDList, redeemCode, autoSkuID, pageIndex, pageSize);
                await userService.RedeemCodeDetailUserInfo(mallID, list);
                long count = await redeemCodeDetailRepo.GetCount(mallID, userID, redeemCodeStatu, redeemCodeID, startexpireTime, endexpireTime, startenableTime, endenableTime, startredeemTime, endredeemTime, skuIDList, redeemCode, autoSkuID);

                List<long> skuIDs = list.Select(x => x.SkuID).Distinct().ToList();
                var PriceSpecList = await priceSpecRepo.GetByIDs(mallID, skuIDs);

                List<long> cardLevelIDList = PriceSpecList.Select(x => x.CardLevelID).Distinct().ToList();
                var CardLevelList = await cardLevelRepo.GetByIDs(mallID, cardLevelIDList);

                List<long> rcIDs = list.Select(x => x.RedeemCodeID).Distinct().ToList();
                var rcList = await redeemCodeRepo.GetListAsync(A => rcIDs.Contains(A.ID));

                #region 敏感数据处理
                if (list != null && list.Count > 0)
                {
                    foreach (RedeemCodeDetail rcDetail in list)
                    {
                        rcDetail.Mobile = PrivacyDataBusiness.ReplaceMobile(base.CurrentUser, rcDetail.Mobile, DataPermissionType.Query);
                    }
                }
                #endregion

                ViewBag.cardLevelList = CardLevelList;
                ViewBag.priceSpecList = PriceSpecList;
                ViewBag.list = list;
                ViewBag.rcList = rcList;
                ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
                return View();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }



        /// <summary>
        /// 兑换码明细列表导出excel
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.MemberPlusRedeemCodeDetailList)]
        public async Task<JsonResult> Export(long mallID, string cardNo, string mobile, RedeemCodeStatus? redeemCodeStatu, long? redeemCodeID,
            DateTime? startexpireTime, DateTime? endexpireTime,
            DateTime? startenableTime, DateTime? endenableTime,
            DateTime? startredeemTime, DateTime? endredeemTime,
            long cardLevelID, string redeemCode, long autoSkuID)
        {
            //获取卡级对应的规格ID集合
            List<long> skuIDList = await priceSpecService.GetIDsByCardLevel(mallID, cardLevelID);
            long userID = await userService.GetUserIDByCardOrMobile(mallID, 0, mobile, cardNo);
            ResponseModel response = await redeemCodeDetailService.Export(mallID, Identity.CMSUser, CurrentUser.ID, userID, redeemCodeStatu, redeemCodeID
                , startexpireTime, endexpireTime, startenableTime, endenableTime, startredeemTime, endredeemTime, skuIDList, redeemCode, autoSkuID, WebConfig.Export_MaxCount);
            return Json(response);
        }
    }
}