using Mc.ClientUser.Service.ContractModel;
//using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.MP.Repository;
using Mc.Park.MP.WebSite.Filters;
using Mc.Park.MP.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;
using System.Threading;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class ParkV3Controller : BaseController
    {
        private static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        //private static MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();
        private static InterfaceConfigRepo configRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        private static ParkingButtonDictRepo buttonRepo = RepositoryContainer.Resolve<ParkingButtonDictRepo>();
        private static ParkDemoInfoRepo parkDemoInfoRepo = RepositoryContainer.Resolve<ParkDemoInfoRepo>();
        private static ParkAuthConfigRepo parkAuthConfigRepo = RepositoryContainer.Resolve<ParkAuthConfigRepo>();
        private static ParkPurchaseBenefitsRepo parkPurchaseBenefitsRepo = RepositoryContainer.Resolve<ParkPurchaseBenefitsRepo>();

        /// <summary>
        /// 商场权益配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> MallProfitEdit(string ids = "")
        {
            if (!string.IsNullOrWhiteSpace(ids))
            {
                var Ids = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                if (Ids.Count == 1)
                {
                    var park = await parkRepo.GetAsync(Ids[0]);
                    ViewBag.Park = park;

                    //add by wulefu 2018-01-17
                    var purchaseBenefit = await parkPurchaseBenefitsRepo.GetAsync(x => x.MallID == park.MallID && x.ParkID == park.ID && x.Status == Enum.Status.Normal);
                    ViewBag.PurchaseBenefit = purchaseBenefit;
                }
            }

            var memberCardConfigList = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new MemberCardConfigRequest() { MallID = Identity.MallID });
            if (memberCardConfigList.Data != null)
                ViewBag.CardLevels = memberCardConfigList.Data.Select(x => x.Title).ToList();
            ViewBag.Ids = ids;
            return View();
        }

        /// <summary>
        /// 页面配置
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> PageEdit()
        {
            return View();
        }

        /// <summary>
        /// 停车场配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkEdit(string ids = "")
        {
            var parkList = await parkRepo.GetList(Identity.MallID, DateTime.Now.AddYears(-10), DateTime.Now, Enum.Status.Normal, "", 1, 50);
            ViewBag.ParkList = parkList;
            ViewBag.ParkAuthConfig = parkList != null && parkList.Count > 0 ? await parkAuthConfigRepo.GetAsync(x => x.MallID == Identity.MallID && x.ParkID == parkList[0].ID) : new ParkAuthConfig();
            return View();
        }

        /// <summary>
        /// 新增停车场模板
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkList()
        {
            return View();
        }

        /// <summary>
        /// 新版积分兑换规则视图
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkBonusRulesView(string jsFunc, string ids = "", int pageIndex = 1, int pageSize = 5)
        {
            if (!string.IsNullOrWhiteSpace(ids))
            {
                var Ids = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                if (Ids.Count == 1)
                {
                    var park = await parkRepo.GetAsync(Ids[0]);
                    //老版本积分数据迁移
                    if (park.PaymentSupportTypes.Contains(PaymentSupporType.Bonus))
                    {
                        var bonusRulesID = 0;
                        var oldPark = park.ToBsonDocument();
                        bonusRulesID = park.ParkBonusRulesList.Count + 1;
                        var leastBonus = Math.Floor(park.BonusConvertUnit / park.BaseBonusConvertUnit * park.BonusConvertRules);//最少兑换单位：元→积分
                        ParkBonusRules parkBonusRules = new ParkBonusRules(bonusRulesID: bonusRulesID, bonusConvertTimeType: BonusConvertTimeType.AllTime, planEndTime: DateTime.Now, planStartTime: DateTime.Now,
                            maxBonbus: 0, leastBonus: leastBonus, newBonusConvertTime: 0, newBonusConvertRules: park.BonusConvertRules,
                            deductionType: 0, newBonusConvertUnit: park.BaseBonusConvertUnit, newIsOpenBonusUnit: park.IsOpenBonusUnit, bonusLimitType: 1, number: 0, newBonusConvertTimeUnit: 0);
                        park.ParkBonusRulesList.Add(parkBonusRules);
                        park.PaymentSupportTypes.Remove(PaymentSupporType.Bonus);
                        park.PaymentSupportTypes.Add(PaymentSupporType.NewBonus);

                        await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);
                    }

                    var count = park.ParkBonusRulesList == null ? 0 : park.ParkBonusRulesList.Where(x => x.BonusRulesStatus != Enum.Status.Deleted).ToList().Count;
                    var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, count, jsFunc + "({0})");
                    ViewBag.pager = pager;
                    ViewBag.parkid = Ids[0];
                    if (park.ParkBonusRulesList != null && park.ParkBonusRulesList.Count > 0)
                    {
                        ViewBag.ParkBonusRulesList = park.ParkBonusRulesList.Where(x => x.BonusRulesStatus != Enum.Status.Deleted).OrderByDescending(x => x.BonusRulesID).Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                    }
                }
            }
            return View();
        }

        /// <summary>
        /// 返回积分规则生效时间集合
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<JsonResult> GetTimeTypeList(string ids = "")
        {
            List<int> list = new List<int>();
            if (!string.IsNullOrWhiteSpace(ids))
            {
                var Ids = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                if (Ids.Count == 1)
                {
                    var park = await parkRepo.GetAsync(Ids[0]);

                    if (park.ParkBonusRulesList != null && park.ParkBonusRulesList.Count > 0)
                    {
                        park.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Enum.Status.Normal).ToList().ForEach(y => list.Add((int)y.BonusConvertTimeType));
                    }
                }
            }
            return Json(list);
        }

        /// <summary>
        /// 新版积分规则编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> ParkBonusRulesEdit()
        {
            return View();
        }

        /// <summary>
        /// 新版积分规则保存
        /// </summary>
        /// <returns></returns>
        [CheckPermission(ParkPermission.MallParkEdit)]
        public async Task<ActionResult> SaveParkBonusRules(BonusConvertTimeType bonusConvertTimeType, DateTime? startTime, DateTime? endTime, int deductionType, double newBonusConvertRules,
            double newBonusConvertUnit, double newBonusConvertTime, bool newIsOpenBonusUnit, int bonusLimitType, string ids = "", double leastBonus = 1, int number = 1, double maxBonbus = 0, int newBonusConvertTimeUnit = 0)
        {
            var flag = true;
            try
            {
                if (!string.IsNullOrEmpty(ids))
                {
                    var idList = ids.Split(',').ToList().ConvertAll(x => long.Parse(x));
                    var errorIds = new List<long>();

                    foreach (var id in idList)
                    {
                        if (id > 0)
                        {
                            var park = await parkRepo.GetAsync(id);
                            var count = 0;
                            var oldPark = park.ToBsonDocument();
                            if (park.ParkBonusRulesList == null || park.ParkBonusRulesList.Count == 0)
                                park.ParkBonusRulesList = new List<ParkBonusRules>();
                            count = park.ParkBonusRulesList.Count + 1;
                            ParkBonusRules parkBonusRules = new ParkBonusRules(bonusRulesID: count, bonusConvertTimeType: bonusConvertTimeType, planStartTime: startTime, planEndTime: endTime,
                                maxBonbus: maxBonbus, leastBonus: leastBonus, newBonusConvertTime: newBonusConvertTime, newBonusConvertRules: newBonusConvertRules,
                                deductionType: deductionType, newBonusConvertUnit: newBonusConvertUnit, newIsOpenBonusUnit: newIsOpenBonusUnit, bonusLimitType: bonusLimitType, number: number, newBonusConvertTimeUnit: newBonusConvertTimeUnit);
                            park.ParkBonusRulesList.Add(parkBonusRules);

                            await parkRepo.UpdateAsync(x => x.ID == park.ID, park, oldPark);
                        }
                        else
                        {
                            errorIds.Add(id);
                        }
                    }

                    if (errorIds.Count > 0)
                        return Json(new { success = !flag, err = string.Format("停车场ID为(0)未找到,更新失败", string.Join(",", errorIds)) });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = !flag,
                    err = ex.Message
                });
            }
            return Json(new { success = flag });
        }

    }
}