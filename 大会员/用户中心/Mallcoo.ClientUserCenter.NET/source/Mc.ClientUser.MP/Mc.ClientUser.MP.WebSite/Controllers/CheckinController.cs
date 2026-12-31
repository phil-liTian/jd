using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    [MallPermission]
    public class CheckinController : BaseController
    {
        ExportExcelRepo exportExcelRepo = RepositoryContainer.Resolve<ExportExcelRepo>();
        private CheckinRecordRepo checkinRecordRepo => RepositoryContainer.Resolve<CheckinRecordRepo>();
        private AutoIncrementedRepo autoIncrementedRepo => RepositoryContainer.Resolve<AutoIncrementedRepo>();
        private CheckinActivityRepo checkinActivityRepo => RepositoryContainer.Resolve<CheckinActivityRepo>();
        
        /// <summary>
        /// 签到积分规则编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CheckinActivityList)]
        public async Task<ActionResult> Edit(long mallID)
        {
            var checkinact = (await checkinActivityRepo.GetListAsync(t => t.MallID == mallID)).FirstOrDefault();

            if (checkinact == null) //新增
            {
                ViewBag.isNew = 1;
                ViewBag.LastEffectTime = DateTime.Now.ToString("yyyy-MM-dd");
                ViewBag.IsEffect = 0;
            }
            else //编辑
            {
                ViewBag.isNew = 2;

                //时间是否可编辑
                if (checkinact.EffectTime < DateTime.Now)
                {
                    ViewBag.IsEffect = 1;
                }
                else
                {
                    ViewBag.IsEffect = 0;
                }

                ViewBag.LastEffectTime = checkinact.EffectTime.ToString("yyyy-MM-dd");
                ViewBag.CheckinActivity = checkinact;

                var currentRewardPlanList = await ConvertToViewModelList(checkinact?.RewardPlanList);
                ViewBag.RewardPlanList = currentRewardPlanList.OrderBy(o => o.StartDay).ToList();
                // 设置相应的其他奖励规则数据, 当前选中的奖励规则计划从RewardPlanList中取
                if (checkinact.CheckinRewardRuleType == CheckinRewardRuleType.Continuity)
                {
                    ViewBag.ContinuityRewardPlanList = currentRewardPlanList.OrderBy(o => o.StartDay).ToList();
                    var cumulativeRewardPlanList = await ConvertToViewModelList(checkinact?.CumulativeRewardPlanList);
                    ViewBag.CumulativeRewardPlanList = cumulativeRewardPlanList.OrderBy(o => o.EndDay).ToList();
                }
                else if (checkinact.CheckinRewardRuleType == CheckinRewardRuleType.Cumulative)
                {
                    var continuityRewardPlanList = await ConvertToViewModelList(checkinact?.ContinuityRewardPlanList);
                    ViewBag.ContinuityRewardPlanList = continuityRewardPlanList.OrderBy(o => o.StartDay).ToList();
                    ViewBag.CumulativeRewardPlanList = currentRewardPlanList.OrderBy(o => o.EndDay).ToList();
                }
            }

            var memberCardList = await MemberCardBusiness.GetMemberCardList(mallID);
            ViewBag.MemberCardList = memberCardList;
            var memberProCardList = await MemberCardBusiness.GetMemberProCardLevelList(mallID);
            ViewBag.MemberProCardList = memberProCardList;
            return View();
        }

        private static async Task<List<VoucherBonusViewModel>> ConvertToViewModelList( List<RewardPlan> rewardPlanList)
        {
            var newRewardPlanList = new List<VoucherBonusViewModel>();
            if (rewardPlanList?.Count > 0)
            {
                foreach (var rpvm in rewardPlanList)
                {
                    var vm = new VoucherBonusViewModel();
                    vm.ID = rpvm.ID;
                    vm.StartDay = rpvm.StartDay;
                    vm.EndDay = rpvm.EndDay;
                    vm.CardVoucherID = rpvm.CardVoucherID;
                    vm.CardVoucherTypeID = rpvm.CardVoucherTypeID;
                    vm.UseNumber = rpvm.UseNumber;
                    vm.PerDayLimite = rpvm.PerDayLimite;
                    vm.BalancePerDayLimite = rpvm.BalancePerDayLimite;
                    vm.RewardType = rpvm.RewardType;
                    vm.RefID = rpvm.RefID;
                    vm.PerLimit = rpvm.PerLimit;

                    if (rpvm.RewardType == RewardType.Bonus)
                    {
                        vm.Count = rpvm.Points.HasValue ? Convert.ToInt32(rpvm.Points.Value) : 0;
                        vm.GetLimit = rpvm.GetLimit;
                        vm.CardVoucherTypeName = "积分";
                    }
                    else if (rpvm.RewardType == RewardType.CardVoucher)
                    {
                        vm.Count = 1;
                    }
                    else if (rpvm.RewardType == RewardType.Lottery)
                    {
                        vm.CardVoucherNo = rpvm.LotteryID.ToString();
                        vm.LotteryTimeBegin = rpvm.LotteryTimeBegin;
                        vm.LotteryTimeEnd = rpvm.LotteryTimeEnd;
                        vm.RewardTitle = rpvm.LotteryName;
                        vm.Count = rpvm.LotteryCount;
                        vm.CardVoucherTypeName = string.IsNullOrWhiteSpace(rpvm.CardVoucherTypeName) ? GetCardVoucherTypeNameForLegacy(rpvm.CardVoucherTypeID) : rpvm.CardVoucherTypeName;
                        vm.LotteryVersion = rpvm.LotteryVersion;
                        vm.LotteryUrl = rpvm.LotteryUrl;
                    }

                    newRewardPlanList.Add(vm);
                }

                //调用卡券接口获取信息
                await CardVoucherBusiness.GetCardVoucherDetail(newRewardPlanList.Where(t => t.RewardType == RewardType.CardVoucher).ToList());
            }

            return newRewardPlanList;
        }

        /// <summary>
        /// 获取抽奖机会类型显示名称（旧版）
        /// </summary>
        /// <param name="cardVoucherTypeId">旧版抽奖机会类型ID</param>
        /// <returns></returns>
        private static string GetCardVoucherTypeNameForLegacy(int cardVoucherTypeId)
        {
            switch (cardVoucherTypeId)
            {
                case 4: return "大转盘";
                case 5: return "刮刮乐";
                case 6: return "老虎机";
                case 9: return "摇一摇";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// 签到积分规则编辑
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CheckinActivityEdit)]
        [ValidateInput(false)]
        [HttpPost]
        public async Task<ActionResult> DoEdit(string formData, string rewardPlanData, string checkinActivityRemark,List<MemberCardTypeObj> memberCardList, List<MemberCardTypeObj> memberProCardLevelList)
        {
            var flag = false;

            try
            {
                if (!string.IsNullOrEmpty(formData))
                {
                    var model = JsonConvert.DeserializeObject<CheckinActivity>(formData, settings);
                    if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(model.MallID, Identity.CMSUser))
                    {
                        return Json(new { success = false, err = "没有权限" });
                    }

                    model.CheckinRuleDescribe = checkinActivityRemark;//.Replace("<script","").Replace("","");
                    model.EffectEndTime = model.EffectEndTime.Date.AddDays(1).AddMilliseconds(-1);
                    var vbvmlist = JsonConvert.DeserializeObject<IList<VoucherBonusViewModel>>(rewardPlanData, settings);
                    var checkinactivity = await checkinActivityRepo.GetAsync(t => t.MallID == model.MallID);
                    
                    if (model.ID > 0 || checkinactivity != null)//编辑
                    {
                        // 是否更改奖励规则设置: changeCheckinRewardRuleType
                        var changeCheckinRewardRuleType = checkinactivity != null && model.CheckinRewardRuleType != checkinactivity.CheckinRewardRuleType;
                        var checkinActivity = await checkinActivityRepo.GetAsync(model.ID);
                        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(checkinActivity.MallID, Identity.CMSUser))
                        {
                            return Json(new { success = false, err = "没有权限" });
                        }

                        #region { 保存非选中的奖励规则设置，当奖励规则发生变更的时候 }

                        if (changeCheckinRewardRuleType)
                        {
                            if (checkinactivity.CheckinRewardRuleType == CheckinRewardRuleType.Continuity)
                            {
                                checkinActivity.RewardPlanList = ModelConverter.ConvertObject<List<RewardPlan>, List<RewardPlan>>(checkinActivity.CumulativeRewardPlanList ?? new List<RewardPlan>());
                                checkinActivity.ContinuityRewardPlanList = ModelConverter.ConvertObject<List<RewardPlan>, List<RewardPlan>>(checkinactivity.RewardPlanList ?? new List<RewardPlan>());
                                checkinActivity.CumulativeRewardPlanList = new List<RewardPlan>();
                            }
                            else if (checkinactivity.CheckinRewardRuleType == CheckinRewardRuleType.Cumulative)
                            {
                                checkinActivity.RewardPlanList = ModelConverter.ConvertObject<List<RewardPlan>, List<RewardPlan>>(checkinActivity.ContinuityRewardPlanList ?? new List<RewardPlan>());
                                checkinActivity.ContinuityRewardPlanList = new List<RewardPlan>();
                                checkinActivity.CumulativeRewardPlanList = ModelConverter.ConvertObject<List<RewardPlan>, List<RewardPlan>>(checkinactivity.RewardPlanList ?? new List<RewardPlan>());
                            }
                        }

                        #endregion

                        var oldomcc = checkinActivity.ToBsonDocument();

                        //领取条件更新
                        if (true)
                        {
                            var newRewardPlanList = vbvmlist.Where(n => n.ID == 0).ToList();//新增
                            var updateRewardPlanList = vbvmlist.Where(o => o.ID > 0).ToList();//编辑
                            var deleteRewardPlanList = new List<RewardPlan>();//删除

                            Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam putinCouponList = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                            putinCouponList.MallID = model.MallID;
                            putinCouponList.UserID = Identity.CMSUser.ID;
                            putinCouponList.UserName = Identity.CMSUser.Name;
                            putinCouponList.DeletePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                            putinCouponList.UpdatePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                            putinCouponList.AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                            //更新、删除操作
                            if (checkinActivity.RewardPlanList != null && checkinActivity.RewardPlanList.Count > 0)
                            {
                                foreach (var sf in checkinActivity.RewardPlanList)
                                {
                                    if (updateRewardPlanList.All(o => o.ID != sf.ID) && !changeCheckinRewardRuleType)
                                    {
                                        deleteRewardPlanList.Add(sf);
                                    }
                                }

                                //删除操作
                                foreach (var sf in deleteRewardPlanList)
                                {
                                    if (sf.RewardType == RewardType.CardVoucher)
                                    {
                                        //删除券投放量参数
                                        putinCouponList.DeletePutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                                        {
                                            ID = sf.RefID,
                                            CardVoucherRuleID = sf.CardVoucherID,
                                            // MallID = Identity.MallID,
                                            PutInChannelID = 6,
                                            StoreCount = (int)sf.UseNumber,
                                            //EDMaxGet = (int)sf.PerDayLimite,
                                            // EPMaxGet = (int)sf.PerLimit,
                                            ThirdPartyID = checkinActivity.ID,
                                            ThirdPartyName = checkinActivity.Name,
                                            ThirdPartyItemID = sf.ID,

                                            Type = (Mc.CouponCenter.Enum.CardVoucherType)sf.CardVoucherTypeID,
                                            //UpdateID = Identity.CMSUser.ID,
                                            //UpdateName = Identity.CMSUser.Name,
                                            IsEDMaxGetInfinite = true,
                                            IsEPMaxGetInfinite = true
                                        });
                                    }
                                }

                                //获取券更新项
                                foreach (var sf in updateRewardPlanList)
                                {
                                    var updateRewartPlan = checkinActivity.RewardPlanList.FirstOrDefault(o => o.ID == sf.ID);
                                    if (updateRewartPlan != null)
                                    {
                                        if (updateRewartPlan.RewardType == RewardType.CardVoucher)
                                        {
                                            //计算券投放变化量
                                            var changeNumber = sf.UseNumber - updateRewartPlan.UseNumber;
                                            //修改券投放量参数
                                            putinCouponList.UpdatePutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                                            {
                                                CardVoucherRuleID = sf.CardVoucherID,
                                                ID = updateRewartPlan.RefID,
                                                // MallID = Identity.MallID,
                                                PutInChannelID = 6,
                                                StoreCount = (int)changeNumber,
                                                //EDMaxGet = (int)sf.PerDayLimite,
                                                // EPMaxGet = (int)sf.PerLimit,
                                                ThirdPartyID = checkinActivity.ID,
                                                ThirdPartyName = checkinActivity.Name,
                                                ThirdPartyItemID = updateRewartPlan.ID,

                                                Type = (Mc.CouponCenter.Enum.CardVoucherType)updateRewartPlan.CardVoucherTypeID,
                                                //UpdateID = Identity.CMSUser.ID,
                                                //UpdateName = Identity.CMSUser.Name,
                                                IsEDMaxGetInfinite = true,
                                                IsEPMaxGetInfinite = true
                                            });
                                        }
                                    }
                                }
                            }
                            else
                            {
                                checkinActivity.RewardPlanList = new List<RewardPlan>();
                            }

                            //新增操作
                            foreach (var sf in newRewardPlanList)
                            {
                                sf.ID = await autoIncrementedRepo.GetIncValue(Identity.MallID, "RewardPlan", "ID", def: 1);
                            }
                            var newRPList = newRewardPlanList.Where(t => t.RewardType == RewardType.CardVoucher).ToList();
                            if (newRPList != null && newRPList.Count > 0)
                            {
                                newRPList.ForEach((t) =>
                                {
                                    //新增券投放量参数
                                    putinCouponList.AddPutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                                    {
                                        CardVoucherRuleID = t.CardVoucherID,
                                        // MallID = mallID,
                                        PutInChannelID = 6,
                                        StoreCount = (int)t.UseNumber,
                                        ThirdPartyID = checkinActivity.ID,
                                        ThirdPartyName = checkinActivity.Name,
                                        ThirdPartyItemID = t.ID,
                                        Type = (Mc.CouponCenter.Enum.CardVoucherType)t.CardVoucherTypeID,
                                        EPMaxGet = 0,//(int)t.PerLimit,
                                        EDMaxGet = 0,//(int)t.PerDayLimite,
                                        IsEDMaxGetInfinite = true,
                                        IsEPMaxGetInfinite = true,
                                        // UpdateID = updaterID,
                                        // UpdateName = updater
                                    });
                                });
                            }

                            if (putinCouponList != null && ((putinCouponList.DeletePutInCoupon != null && putinCouponList.DeletePutInCoupon.Count > 0) || (putinCouponList.UpdatePutInCoupon != null && putinCouponList.UpdatePutInCoupon.Count > 0) || (putinCouponList.AddPutInCoupon != null && putinCouponList.AddPutInCoupon.Count > 0)))
                            {
                                var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putinCouponList);
                                if (res.Code != Coupon.API.ClientCode.APIClientCode.Success)
                                {
                                    if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey))
                                    {
                                        foreach (var sf in deleteRewardPlanList)
                                        {
                                            if (sf.RewardType == RewardType.CardVoucher)
                                            {
                                                var key = string.Format("{0}{1}", checkinActivity.ID, sf.ID);
                                                if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey) && res.Data.FailKey == key)
                                                {
                                                    return Json(new
                                                    {
                                                        success = flag,
                                                        err = sf.CouponRewardTitle + res.Message
                                                    });
                                                }
                                            }
                                        }

                                        foreach (var sf in updateRewardPlanList)
                                        {
                                            if (sf.RewardType == RewardType.CardVoucher)
                                            {
                                                var key = string.Format("{0}{1}", checkinActivity.ID, sf.ID);
                                                if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey) && res.Data.FailKey == key)
                                                {
                                                    return Json(new
                                                    {
                                                        success = flag,
                                                        err = sf.RewardTitle + res.Message
                                                    });
                                                }
                                            }
                                        }

                                        foreach (var sf in newRewardPlanList)
                                        {
                                            if (sf.RewardType == RewardType.CardVoucher)
                                            {
                                                var key = string.Format("{0}{1}", checkinActivity.ID, sf.ID);
                                                if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey) && res.Data.FailKey == key)
                                                {
                                                    return Json(new
                                                    {
                                                        success = flag,
                                                        err = sf.RewardTitle + res.Message
                                                    });
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        return Json(new
                                        {
                                            success = flag,
                                            err = res.Message
                                        });
                                    }
                                }
                                else
                                {
                                    foreach (var sf in newRewardPlanList)
                                    {
                                        if (sf.RewardType == RewardType.CardVoucher)
                                        {
                                            var key = string.Format("{0}{1}", checkinActivity.ID, sf.ID);
                                            if (res.Data.ItemResult != null && res.Data.ItemResult.ContainsKey(key))
                                            {
                                                var item = res.Data.ItemResult[key];
                                                sf.RefID = item.PutInID;
                                            }
                                        }
                                    }
                                }
                            }

                            foreach (var sf in deleteRewardPlanList)
                            {
                                checkinActivity.RewardPlanList.Remove(sf);
                            }

                            //更新操作
                            foreach (var sf in updateRewardPlanList)
                            {
                                var updateRewartPlan = checkinActivity.RewardPlanList.FirstOrDefault(o => o.ID == sf.ID);
                                if (updateRewartPlan != null)
                                {
                                    updateRewartPlan.CouponRewardTitle = sf.RewardTitle;
                                    updateRewartPlan.RewardType = sf.RewardType;
                                    updateRewartPlan.StartDay = sf.StartDay;
                                    updateRewartPlan.EndDay = sf.EndDay;

                                    // 重置抽奖配置（若奖励类型变化则有效）
                                    updateRewartPlan.CardVoucherTypeID = 0;
                                    updateRewartPlan.CardVoucherTypeName = string.Empty;
                                    updateRewartPlan.LotteryUrl = string.Empty;
                                    updateRewartPlan.LotteryVersion = 0;
                                    
                                    if (updateRewartPlan.RewardType == RewardType.Bonus)
                                    {
                                        updateRewartPlan.Points = sf.Count;
                                    }
                                    else if (updateRewartPlan.RewardType == RewardType.CardVoucher)
                                    {
                                        if (putinCouponList.UpdatePutInCoupon.Count > 0)
                                        {
                                            updateRewartPlan.UseNumber = sf.UseNumber;
                                        }
                                        else
                                        {
                                            updateRewartPlan.PerDayLimite = sf.PerDayLimite;
                                            updateRewartPlan.BalancePerDayLimite = sf.BalancePerDayLimite;
                                            updateRewartPlan.PerLimit = sf.PerLimit;
                                        }
                                    }
                                    else if (updateRewartPlan.RewardType == RewardType.Lottery)
                                    {
                                        long lotteryid = 0;
                                        long.TryParse(sf.CardVoucherNo, out lotteryid);
                                        updateRewartPlan.LotteryID = lotteryid;
                                        updateRewartPlan.LotteryName = sf.RewardTitle;
                                        updateRewartPlan.LotteryTimeBegin = sf.LotteryTimeBegin;
                                        updateRewartPlan.LotteryTimeEnd = sf.LotteryTimeEnd;
                                        updateRewartPlan.LotteryCount = sf.Count;
                                        
                                        updateRewartPlan.CardVoucherTypeID = sf.CardVoucherTypeID;
                                        updateRewartPlan.CardVoucherTypeName = sf.CardVoucherTypeName;
                                        updateRewartPlan.LotteryUrl = sf.LotteryUrl;
                                        if (sf.LotteryVersion == 2 || !string.IsNullOrWhiteSpace(sf.LotteryUrl))
                                        {
                                            updateRewartPlan.LotteryVersion = 2;
                                        }
                                    }
                                }
                            }

                            foreach (var sf in newRewardPlanList)
                            {
                                long lotteryid = 0;

                                var replan = new RewardPlan();
                                replan.CardVoucherID = sf.CardVoucherID;
                                replan.CardVoucherTypeID = sf.CardVoucherTypeID;
                                replan.CardVoucherTypeName = sf.CardVoucherTypeName;
                                replan.CouponRewardTitle = sf.RewardTitle;
                                replan.StartDay = sf.StartDay;
                                replan.EndDay = sf.EndDay;
                                replan.GetLimit = sf.GetLimit;
                                replan.ID = sf.ID;
                                replan.PerDayLimite = sf.PerDayLimite;
                                replan.RewardType = sf.RewardType;
                                replan.UseNumber = sf.UseNumber;
                                replan.BalancePerDayLimite = sf.BalancePerDayLimite;
                                replan.RefID = sf.RefID;
                                replan.PerLimit = sf.PerLimit;

                                if (sf.RewardType == RewardType.Bonus)
                                {
                                    replan.Points = sf.Count;
                                }
                                else if (sf.RewardType == RewardType.CardVoucher)
                                {

                                }
                                else if (sf.RewardType == RewardType.Lottery)
                                {
                                    long.TryParse(sf.CardVoucherNo, out lotteryid);
                                    replan.LotteryID = lotteryid;
                                    replan.LotteryName = sf.RewardTitle;
                                    replan.LotteryTimeBegin = sf.LotteryTimeBegin;
                                    replan.LotteryTimeEnd = sf.LotteryTimeEnd;
                                    replan.LotteryCount = sf.Count;
                                    replan.LotteryVersion = sf.LotteryVersion;
                                    replan.LotteryUrl = sf.LotteryUrl;
                                }
                                checkinActivity.RewardPlanList.Add(replan);
                            }
                        }

                        checkinActivity.CheckinRewardRuleType = model.CheckinRewardRuleType;
                        checkinActivity.CheckinRuleDescribe = model.CheckinRuleDescribe;
                        checkinActivity.Name = model.Name;
                        checkinActivity.EffectTime = model.EffectTime;
                        checkinActivity.EffectEndTime = model.EffectEndTime;
                        checkinActivity.IsOpenCheckin = model.IsOpenCheckin;
                        checkinActivity.IsOpenLoop = model.IsOpenCheckin && model.IsOpenLoop;
                        checkinActivity.IsOpenCheckinForGroup = model.IsOpenCheckin && model.IsOpenCheckinForGroup;
                        checkinActivity.IsOpenCheckinForPosition = model.IsOpenCheckinForPosition;
                        checkinActivity.PositionAreaLimit = model.PositionAreaLimit;
                        checkinActivity.IsOpenCheckinForWecom = model.IsOpenCheckinForWecom;
                        checkinActivity.WecomConfigInfo = model.WecomConfigInfo;
                        checkinActivity.GroupTips = !string.IsNullOrWhiteSpace(model.GroupTips) ? model.GroupTips : string.Empty;
                        checkinActivity.IsOpenMemberCard= model.IsOpenCheckin && model.IsOpenMemberCard;
                        checkinActivity.MemberCardList = memberCardList;
                        checkinActivity.MemberProCardLevelList = memberProCardLevelList;

                        checkinActivity.UpdateTime = DateTime.Now;
                        checkinActivity.UpdatorID = Identity.CMSUser.ID;
                        checkinActivity.Updator = Identity.CMSUser.Name;

                        await checkinActivityRepo.UpdateAsync(x => x.ID == checkinActivity.ID, checkinActivity, oldomcc);
                        flag = true;
                    }
                    else//新增
                    {
                        //领取条件
                        if (vbvmlist.Count > 0)
                        {
                            await checkinActivityRepo.InsertAsync(model, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                            //新增操作
                            foreach (var sf in vbvmlist)
                            {
                                sf.ID = await autoIncrementedRepo.GetIncValue(Identity.MallID, "RewardPlan", "ID", def: 1);
                            }
                            //投放新增券
                            var newRPList = vbvmlist.Where(t => t.RewardType == RewardType.CardVoucher).ToList();
                            if (newRPList != null && newRPList.Count > 0)
                            {
                                Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam putinCouponList = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam();
                                putinCouponList.MallID = model.MallID;
                                putinCouponList.UserID = Identity.CMSUser.ID;
                                putinCouponList.UserName = Identity.CMSUser.Name;

                                putinCouponList.AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
                                newRPList.ForEach((t) =>
                                {
                                    putinCouponList.AddPutInCoupon.Add(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                                    {
                                        CardVoucherRuleID = t.CardVoucherID,
                                        // MallID = mallID,
                                        PutInChannelID = 6,
                                        StoreCount = (int)t.UseNumber,
                                        ThirdPartyID = model.ID,
                                        ThirdPartyName = model.Name,
                                        ThirdPartyItemID = t.ID,
                                        Type = (Mc.CouponCenter.Enum.CardVoucherType)t.CardVoucherTypeID,
                                        EPMaxGet = 0,//(int)t.PerLimit,
                                        EDMaxGet = 0,//(int)t.PerDayLimite,
                                        IsEDMaxGetInfinite = true,
                                        IsEPMaxGetInfinite = true,
                                        // UpdateID = updaterID,
                                        // UpdateName = updater
                                    });
                                });

                                var res = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putinCouponList);
                                if (res.Code != Coupon.API.ClientCode.APIClientCode.Success)
                                {
                                    foreach (var sf in vbvmlist)
                                    {
                                        if (sf.RewardType == RewardType.CardVoucher)
                                        {
                                            var key = string.Format("{0}{1}", model.ID, sf.ID);
                                            if (res.Data != null && !string.IsNullOrEmpty(res.Data.FailKey) && res.Data.FailKey == key)
                                            {
                                                return Json(new
                                                {
                                                    success = flag,
                                                    err = sf.RewardTitle + res.Message
                                                });
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var sf in vbvmlist)
                                    {
                                        if (sf.RewardType == RewardType.CardVoucher)
                                        {
                                            var key = string.Format("{0}{1}", model.ID, sf.ID);
                                            if (res.Data.ItemResult != null && res.Data.ItemResult.ContainsKey(key))
                                            {
                                                var item = res.Data.ItemResult[key];
                                                sf.RefID = item.PutInID;
                                            }
                                        }
                                    }
                                }
                            }

                            foreach (var sf in vbvmlist)
                            {
                                long lotteryid = 0;

                                var replan = new RewardPlan();
                                replan.CardVoucherID = sf.CardVoucherID;
                                replan.CardVoucherTypeID = sf.CardVoucherTypeID;
                                replan.CardVoucherTypeName = sf.CardVoucherTypeName;
                                replan.CouponRewardTitle = sf.RewardTitle;
                                replan.StartDay = sf.StartDay;
                                replan.EndDay = sf.EndDay;
                                replan.GetLimit = sf.GetLimit;
                                replan.ID = sf.ID;
                                replan.PerDayLimite = sf.PerDayLimite;
                                replan.RewardType = sf.RewardType;
                                replan.UseNumber = sf.UseNumber;
                                replan.BalancePerDayLimite = sf.BalancePerDayLimite;
                                replan.RefID = sf.RefID;
                                replan.PerLimit = sf.PerLimit;

                                if (sf.RewardType == RewardType.Bonus)
                                {
                                    replan.Points = sf.Count;
                                }
                                else if (sf.RewardType == RewardType.CardVoucher)
                                {

                                }
                                else if (sf.RewardType == RewardType.Lottery)
                                {
                                    long.TryParse(sf.CardVoucherNo, out lotteryid);
                                    replan.LotteryID = lotteryid;
                                    replan.LotteryName = sf.RewardTitle;
                                    replan.LotteryTimeBegin = sf.LotteryTimeBegin;
                                    replan.LotteryTimeEnd = sf.LotteryTimeEnd;
                                    replan.LotteryCount = sf.Count;
                                    replan.LotteryVersion = sf.LotteryVersion;
                                    replan.LotteryUrl = sf.LotteryUrl;
                                }
                                model.RewardPlanList.Add(replan);
                            }
                        }

                        model.MemberCardList = memberCardList;
                        model.MemberProCardLevelList = memberProCardLevelList;
                        model.CreateTime = DateTime.Now;
                        model.CreatorID = Identity.CMSUser.ID;
                        model.Creator = Identity.CMSUser.Name;
                        model.UpdateTime = DateTime.Now;
                        model.UpdatorID = Identity.CMSUser.ID;
                        model.Updator = Identity.CMSUser.Name;

                        await checkinActivityRepo.UpdateAsync(t => t.ID == model.ID, model, null);
                        flag = true;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            string msg = "";
            return Json(new
            {
                success = flag,
                data = msg
            });
        }

        [HttpPost]
        public async Task<JsonResult> GetLotteryList(long mallid)
        {
            Dictionary<string, string> paramers = new Dictionary<string, string>();
            paramers.Add("mallID", mallid.ToString());
            paramers.Add("type", "1");
            Raven.Rpc.HttpProtocol.RpcHttpClient rpcclient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_LotteryApi);
            try
            {
                var result = await rpcclient.GetAsync<LotteryModelResult>(url: "api/lottery/GetLotteryList", urlParameters: paramers);
                if (result != null && result.d != null && result.d.Count > 0)
                {
                    foreach (var d in result.d)
                    {
                        d.TypeName = string.IsNullOrWhiteSpace(d.TypeName) ? GetCardVoucherTypeNameForLegacy(d.Type) : d.TypeName;
                    }
                }
                return Json(new { success = result?.m, err = result?.e, data = result?.d });
            }
            catch (Exception ex)
            {
                return Json(new { success = "0", err = ex.Message });
            }

        }


        #region 签到记录
        /// <summary>
        /// 用户列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CheckInRecordList)]
        public ActionResult CheckInRecordList()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 猫酷会员-数据列表
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CheckInRecordList)]
        public async Task<ActionResult> CheckInRecordListView(long? mallid, string nickName, string mobile, string cardno, DateTime? checkintimestart, DateTime? checkintimeend, int? giveStatus, int? GetStatus, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            //获取CMSUser信息
            var cmsUser = Identity.CMSUser;
            ViewBag.CMSUser = cmsUser;

            var list = await checkinRecordRepo.GetList(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus, pageIndex, pageSize);
            var count = await checkinRecordRepo.GetCount(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 导出用户列表(按条件导出)
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        public async Task<JsonResult> ExportCheckInRecordByCondition(long? mallid, string nickName, string mobile, string cardno, DateTime? checkintimestart, DateTime? checkintimeend, int? giveStatus, int? GetStatus)
        {
            if (!mallid.HasValue)
            {
                mallid = Identity.MallID;
            }
            long count = await checkinRecordRepo.GetCount(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus);

            if (count > 0)
            {
                SearchCheckInRecordViewModel vm = new SearchCheckInRecordViewModel
                {
                    MallID = mallid.Value,
                    Mobile = mobile,
                    NickName = nickName,
                    CardNo = cardno,
                    CheckinTimeStart = checkintimestart.HasValue ? checkintimestart.Value.ToString() : "",
                    CheckinTimeEnd = checkintimeend.HasValue ? checkintimeend.Value.ToString() : "",
                    GetStatus = GetStatus.HasValue ? GetStatus.Value.ToString() : "",
                    GiveStatus = giveStatus.HasValue ? giveStatus.Value.ToString() : ""
                };

                Mall.Entity.ExportExcel exportexcel = new Mall.Entity.ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallid.Value;
                exportexcel.ExportExcelType = ExportExcelType.CheckInRecordList;
                exportexcel.FilterExp = vm.ToJson();
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);


                try
                {
                    int pagesize = 10000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                    var list = await checkinRecordRepo.GetListExport(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus, pagesize, null);
                    if (list != null && list.Count > 0)
                    {
                        //导出Excel文件
                        var title = "签到记录列表";
                        DateTime dt = DateTime.Now;
                        string filePath = Request.GetServerMapPath("~/Temp/Checkin/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        var uidlist = list.Select(x => x.ID).ToList();
                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(DownExcelBLL.GetCheckinRecordExcelDataTable(list, Identity.CMSUser), filePath, fileName);

                        var tempid = list[list.Count - 1].ID;

                        for (int i = 1; i < pagecount; i++)
                        {
                            var _list = await checkinRecordRepo.GetListExport(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus, pagesize, tempid);

                            if (_list != null && _list.Count() > 0)
                            {
                                int index = i + 1;
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + index + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel(DownExcelBLL.GetCheckinRecordExcelDataTable(_list, Identity.CMSUser), filePath, _fileName);

                                tempid = _list[_list.Count() - 1].ID;
                            }
                            else
                            {
                                break;
                            }
                        }
                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/Checkin/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }


                            var path = Request.GetServerMapPath("~/Temp/Checkin/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            //var dpath = "Checkin/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            //var ossUrl = WebConfig.Site_Oss;
                            var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "Checkin", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                    }
                    else
                    {
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                catch (Exception ex)
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }


        }

        public async Task<JsonResult> CheckInReward(long mallId, long checkInId)
        {
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ReCheckInRewardAsync(new Service.ContractModel.ReCheckInRewardRequest()
            {
                MallID = mallId,
                CheckInRecordID = checkInId
            });

            if (res.Code != Mc.Mall.Code.CodeEnum.Success.GetValue())
            {
                return Json(new { success = false, err = res.Message });
            }

            return Json(new { success = true });
        }
        #endregion

    }
}