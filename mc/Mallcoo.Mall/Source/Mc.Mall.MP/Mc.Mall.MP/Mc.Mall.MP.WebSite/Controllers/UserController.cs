using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using MongoDB.Bson;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class UserController : BaseController
    {
        private GiftPackageRepo giftPackageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftPackageRepo>();
            }
        }

        private PromotionRepo promotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionRepo>();
            }
        }

        #region 新人大礼包
        [CheckPermission(PermissionList.GiftPackage)]
        public async Task<ActionResult> GiftPackage(long? mallID)
        {
            if (mallID.HasValue)
            {
                mallID = Identity.MallID;
            }

            var giftPackage = await giftPackageRepo.GetAsync(t => t.MallID == mallID.Value&&t.GiftPackageType== GiftPackageType.Register);
            if (giftPackage != null)
            {
                var promotion = await promotionRepo.GetAsync(t => t.ID == giftPackage.PID);
                ViewBag.promotion = promotion;
            }
            ViewBag.giftPackage = giftPackage;
            ViewBag.MallID = mallID.Value;
            ViewBag.GiftPackageType = 1;

            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionList.GiftPackageEdit)]
        public async Task<ActionResult> DoGiftPackageEdit(string formData)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<GiftPackage>(formData, settings);

                    if (model.ID > 0)
                    {
                        //用户礼包
                        var giftPackage = await giftPackageRepo.GetAsync(x => x.ID == model.ID);
                        var otherGiftPackage = await giftPackageRepo.GetAsync(x=>x.ID!= giftPackage.ID&&x.MallID== giftPackage.MallID&&x.PID== giftPackage.PID);
                        if (otherGiftPackage == null)
                        {
                            //之前选择的优惠
                            var promotion = await promotionRepo.GetAsync(x => x.ID == giftPackage.PID);
                            if (promotion != null)
                            {
                                var poldomcc = promotion.ToBsonDocument();
                                promotion.IsGiftPackage = false;
                                promotion.Updator = Identity.CMSUser.Name;
                                promotion.UpdatorID = Identity.CMSUser.ID;
                                //修改之前选择的优惠为普通优惠
                                await promotionRepo.UpdateAsync(x => x.ID == giftPackage.PID, promotion, poldomcc);
                            }
                        }

                        //var oldomcc = giftPackage.ToBsonDocument();
                        giftPackage.PID = model.PID;
                        giftPackage.StartDate = model.StartDate;
                        giftPackage.EndDate = model.EndDate;
                        giftPackage.GetCondition = model.GetCondition;
                        giftPackage.IsOpenPackage = model.IsOpenPackage;
                        giftPackage.UpdatorID = Identity.CMSUser.ID;
                        giftPackage.Updator = Identity.CMSUser.Name;
                        giftPackage.UpdateTime = DateTime.Now;
                        giftPackage.GetDays = model.GetDays;

                        //修改礼包
                        //await giftPackageRepo.UpdateAsync(x => x.ID == model.ID, giftPackage, oldomcc);
                        await giftPackageRepo.UpdateGiftPackage(giftPackage.ID,giftPackage,Identity.CMSUser.ID,Identity.CMSUser.Name);

                        //获取当前礼包选择的优惠
                        var giftPromotion = await promotionRepo.GetAsync(x => x.ID == model.PID);
                        if (giftPromotion != null)
                        {
                            var giftPoldomcc = giftPromotion.ToBsonDocument();
                            giftPromotion.IsGiftPackage = true;
                            giftPromotion.Updator = Identity.CMSUser.Name;
                            giftPromotion.UpdatorID = Identity.CMSUser.ID;

                            //修改优惠为礼包优惠
                            await promotionRepo.UpdateAsync(x => x.ID == model.PID, giftPromotion, giftPoldomcc);
                        }

                        flag = true;
                    }
                    else
                    {
                        //model.GiftPackageType = GiftPackageType.Register;
                        model.Status = Status.Normal;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.CreateTime = DateTime.Now;

                        await giftPackageRepo.InsertAsync(model);

                        var promotion = await promotionRepo.GetAsync(x => x.ID == model.PID);
                        if (promotion != null)
                        {
                            var oldomcc = promotion.ToBsonDocument();
                            promotion.IsGiftPackage = true;
                            promotion.Updator = Identity.CMSUser.Name;
                            promotion.UpdatorID = Identity.CMSUser.ID;

                            //修改选择的优惠为用户礼包优惠
                            await promotionRepo.UpdateAsync(x => x.ID == model.PID, promotion, oldomcc);
                        }

                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }
            return Json(new { success = flag });
        }

        [CheckPermission(PermissionList.GiftPackage)]
        public async Task<ActionResult> PerfectDataGiftPackage(long? mallID)
        {
            if (mallID.HasValue)
            {
                mallID = Identity.MallID;
            }

            var giftPackage = await giftPackageRepo.GetAsync(t => t.MallID == mallID.Value&&t.GiftPackageType== GiftPackageType.PerfectData);
            if (giftPackage != null)
            {
                var promotion = await promotionRepo.GetAsync(t => t.ID == giftPackage.PID);
                ViewBag.promotion = promotion;
            }
            ViewBag.giftPackage = giftPackage;
            ViewBag.MallID = mallID.Value;
            ViewBag.GiftPackageType = 2;

            return View("GiftPackage");
        }
        #region 优惠数据列表


        /// <summary>
        /// 优惠活动数据列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.FocusPhotos, PermissionList.DailyPicksManage)]
        [HttpPost]
        public async Task<ActionResult> PromotionListView(long mallID, string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            long count = 0;
            var user = Identity.CMSUser;
            string sf = "_id";
            string sd = "desc";

            ViewBag.PromotionList = await promotionRepo.GetList(PromotionUsedForType.Promotion, mallID, Enum.Status.Normal, keyword, sf, sd, pageIndex, pageSize);
            count = await promotionRepo.GetCount(PromotionUsedForType.Promotion, mallID, Enum.Status.Normal, keyword);

            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");

            ViewBag.pager = pager;
            sf = string.IsNullOrEmpty(sf) ? "_id" : sf;
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            ViewBag.SortFiled = sf;
            ViewBag.SortDirection = sd;
            return View("GiftPackagePromotionListView");

        }
        #endregion

        #endregion
    }
}