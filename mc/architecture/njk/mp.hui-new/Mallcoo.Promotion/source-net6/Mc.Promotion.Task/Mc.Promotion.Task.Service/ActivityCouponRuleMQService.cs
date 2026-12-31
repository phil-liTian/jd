using Mc.Mall.Entity;
using Mc.Mall.Entity.Activity;
using Mc.Mall.Enum;
using Mc.Promotion.Service.ContractModel.CouponConsume;
using Mc.Promotion.TaskCore.Repository;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Shared;
using NPOI.Util;
using RabbitMQ.Client.Framing.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ActEn = Mc.Mall.Entity.Promotion;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 券规则
    /// </summary>
    public class ActivityCouponRuleMQService
    {
        #region 仓储与构造
        private static PromotionRepo _promotionRepo;
        private static ActivityConsumeRecordRepo _activityConsumeRecordRepo;
        private static ActivityCouponTaskRepo _activityCouponTaskRepo;
        public ActivityCouponRuleMQService(PromotionRepo promotionRepo, ActivityConsumeRecordRepo activityConsumeRecordRepo,
            ActivityCouponTaskRepo activityCouponTaskRepo)
        {
            _promotionRepo = promotionRepo;
            _activityConsumeRecordRepo = activityConsumeRecordRepo;
            _activityCouponTaskRepo = activityCouponTaskRepo;
        }
        #endregion

        #region 券MQ的配置
        private static string QUNEUE_NAME = "CouponCenter.RuleChange.ActivityCouponRuleChange";
        private static string RouteKey = "CouponCenter.RuleChange";
        private static string Exchange = "CouponCenter";
        #endregion

        private Func<string, bool> onRecived = json =>
        {
            try
            {
                if (!string.IsNullOrEmpty(json))
                {
                    RuleChangeNotifyMqModel model = JsonConvert.DeserializeObject<RuleChangeNotifyMqModel>(json);
                    // 活动2与优惠3
                    if (model.PICIDList != null && model.PICIDList.Count > 0 && (model.PICIDList.Contains(2) || model.PICIDList.Contains(3)))
                    {
                        _activityConsumeRecordRepo.Insert(new ActivityConsumeRecord()
                        {
                            ConsumeType = 3, //券规则变更
                            MallID = model.MallID,
                            UserID =0,
                            VCode ="",
                            CreateTime = DateTime.Now,
                            NotifyInfoJson = json
                        });

                        if (model.PICIDList.Contains(2))
                        {
                            // 活动
                            var actList = _promotionRepo.GetListByCouponRule(mallID: model.MallID, usedForType: Mall.Enum.PromotionUsedForType.Activity, couponRuleID: model.RuleID);
                            ExecuteChangeRuleList(actList,usedForType: PromotionUsedForType.Activity);
                        }
                        if (model.PICIDList.Contains(3))
                        {
                            // 优惠
                            var proList = _promotionRepo.GetListByCouponRule(mallID: model.MallID, usedForType: Mall.Enum.PromotionUsedForType.Promotion, couponRuleID: model.RuleID);
                            ExecuteChangeRuleList(proList, usedForType: PromotionUsedForType.Promotion);
                        }
                    }
                    else
                    {
                        _activityConsumeRecordRepo.Insert(new ActivityConsumeRecord()
                        {
                            ConsumeType = 4, //不包含
                            MallID = model.MallID,
                            UserID = 0,
                            VCode = "不属于活动优惠的变更",
                            CreateTime = DateTime.Now,
                            NotifyInfoJson = json
                        });
                    }
                }
            }
            catch
            {
                _activityConsumeRecordRepo.Insert(new ActivityConsumeRecord()
                {
                    ConsumeType = 5, //券规则变更转换错误
                    MallID =0,
                    UserID = 0,
                    VCode = "",
                    CreateTime = DateTime.Now,
                    NotifyInfoJson = json
                });
            }
            return true;
        };

        private static void ExecuteChangeRuleList(List<ActEn> list, PromotionUsedForType usedForType)
        {
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    ExecuteChangeRule(item, usedForType);
                }
            }
        }

        private static void ExecuteChangeRule(ActEn actEn, PromotionUsedForType usedForType)
        {
            if (usedForType == PromotionUsedForType.Promotion)
                ExecutePromotion(actEn);
            else
                ExecuteActivity(actEn);
        }

        #region 活动变更
        private static void ExecuteActivity(ActEn actEn)
        {
            if (actEn.RewardPlanList != null && actEn.RewardPlanList.Count > 0)
            {
                // 获取券模板ID集合
                var couponIDList = actEn.RewardPlanList.Select(o => o.CardVoucherID).ToList();
                // 查询券接口
                // 判断是否有券为商家核销，如果是 则范围类型改为商家并且筛选出所有的商家集合
                actEn.CouponRuleIdList = couponIDList;
                try
                {
                    var couponResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRules(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                    {
                        MallID = actEn.MallID,
                        RuleIDList = couponIDList
                    });
                    if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null)
                    {
                        var couponData = couponResult.Data.FirstOrDefault();
                        if (couponData.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                        {
                            actEn.ScopeType = 2;
                            actEn.PromotionCoupons = new List<PromotionCoupon>()
                                {
                                    new PromotionCoupon()
                                    {
                                        CouponRuleID = couponIDList.FirstOrDefault(),
                                        ShopIDList = couponData.JoinShopList.Select(o => o.ID).ToList(),
                                        IsMallCoupon = false
                                    }
                                };
                            actEn.ShopIDList = couponData.JoinShopList.Select(o => o.ID).ToList();
                        }
                        else
                        {
                            actEn.ScopeType = 1;
                            actEn.PromotionCoupons = new List<PromotionCoupon>()
                                {
                                    new PromotionCoupon()
                                    {
                                        CouponRuleID = couponIDList.FirstOrDefault(),
                                        ShopIDList = new List<long>(),
                                        IsMallCoupon = true
                                    }
                                };
                            actEn.ShopIDList = new List<long>();
                        }
                    }
                }
                catch
                {
                    var model = new ActivityCouponTask()
                    {
                        MallID = actEn.MallID,
                        ActID = actEn.ID,
                        TryCount = 0,
                        Status = PromotionTaskStatus.Queue,
                        CreateTime = DateTime.Now
                    };
                    _activityCouponTaskRepo.Insert(model);
                }
            }
            else
            {
                actEn.CouponRuleIdList = new List<long>();
                actEn.ScopeType = 1;
                actEn.PromotionCoupons = new List<PromotionCoupon>();
                actEn.ShopIDList = new List<long>();
            }
            _promotionRepo.ModifyCouponScopeSync(actEn: actEn);
        }
        #endregion

        #region 优惠变更
        private static void ExecutePromotion(ActEn actEn)
        {
            try
            {
                if (actEn.RewardPlanList != null && actEn.RewardPlanList.Count > 0)
                {
                    // 获取券模板ID集合
                    var couponIDList = actEn.RewardPlanList.Select(o => o.CardVoucherID).ToList();
                    // 券模板ID集合分组，每组最多20
                    var couponIdGroupList = GetPromotionCouponIDList(couponIdList: couponIDList, maxLength: 20);
                    // 判断是否有券为商家核销，如果是 则范围类型改为商家并且筛选出所有的商家集合
                    var couponTuple = ExecutePromotion(mallID: actEn.MallID, couponList: couponIdGroupList);
                    if (couponTuple.Item1.Count < 1)
                    {
                        // 若失败 怎么处理
                        var model = new ActivityCouponTask()
                        {
                            MallID = actEn.MallID,
                            ActID = actEn.ID,
                            TryCount = 0,
                            Status = PromotionTaskStatus.Queue,
                            CreateTime = DateTime.Now
                        };
                        _activityCouponTaskRepo.Insert(model);
                        return;
                    }
                    actEn.CouponRuleIdList = couponIDList;
                    actEn.ScopeType = couponTuple.Item2.Count > 0 ? 2 : 1;
                    actEn.PromotionCoupons = couponTuple.Item1;
                    actEn.ShopIDList = GetDistinctShopIDList(couponTuple.Item2);
                }
                else
                {
                    actEn.CouponRuleIdList = new List<long>();
                    actEn.ScopeType = 1;
                    actEn.PromotionCoupons = new List<PromotionCoupon>();
                    actEn.ShopIDList = new List<long>();
                }
                _promotionRepo.ModifyCouponScopeSync(actEn: actEn);
            }
            catch
            {
                var model = new ActivityCouponTask()
                {
                    MallID = actEn.MallID,
                    ActID = actEn.ID,
                    TryCount = 0,
                    Status = PromotionTaskStatus.Queue,
                    CreateTime = DateTime.Now
                };
                _activityCouponTaskRepo.Insert(model);
            }
        }
        #endregion

        #region 私有
        private static Tuple<List<PromotionCoupon>, List<long>> ExecutePromotion(long mallID, List<List<long>> couponList)
        {
            var promotionCouponList = new List<PromotionCoupon>();
            var shopList = new List<long>();
            try
            {
                if (couponList == null || couponList.Count < 1)
                {
                    return new Tuple<List<PromotionCoupon>, List<long>>(promotionCouponList, shopList);
                }
                foreach (var couponIds in couponList)
                {
                    var couponResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRules(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                    {
                        MallID = mallID,
                        RuleIDList = couponIds
                    });
                    if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null && couponResult.Data.Count > 0)
                    {
                        foreach (var item in couponResult.Data)
                        {
                            promotionCouponList.Add(new PromotionCoupon()
                            {
                                IsMallCoupon = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? false : true,
                                CouponRuleID = item.RuleID,
                                ShopIDList = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            });
                            if (item.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                            {
                                shopList.AddRange(item.JoinShopList.Select(o => o.ID).ToList());
                            }
                        }
                    }
                }
            }
            catch
            {
                promotionCouponList = new List<PromotionCoupon>();
                shopList = new List<long>();
            }
            return new Tuple<List<PromotionCoupon>, List<long>>(promotionCouponList, shopList);
        }

        // 由于优惠可以设置多张，而查询最多20 所以需要判断是否需要分多次
        private static List<List<long>> GetPromotionCouponIDList(List<long> couponIdList, int maxLength)
        {
            List<List<long>> list = new List<List<long>>();
            if (couponIdList.Count > maxLength)
            {
                var promotionCouponIDList = new List<long>();
                foreach (var couponId in couponIdList)
                {
                    if (promotionCouponIDList.Count == maxLength)
                    {
                        list.Add(promotionCouponIDList);
                        promotionCouponIDList = new List<long>();
                    }
                    promotionCouponIDList.Add(couponId);
                }
                if (promotionCouponIDList.Count > 0)
                {
                    list.Add(promotionCouponIDList);
                }
            }
            else
            {
                list.Add(couponIdList);
            }
            return list;
        }

        /// <summary>
        /// 去重
        /// </summary>
        /// <param name="shops"></param>
        /// <returns></returns>
        private static List<long> GetDistinctShopIDList(List<long> shops)
        {
            HashSet<long> uniqueNumbers = new HashSet<long>(shops);
            // 将去重后的结果转回List
            List<long> distinctNumbers = new List<long>(uniqueNumbers);

            return distinctNumbers;
        }

        #endregion

        #region 订阅数据
        /// <summary>
        /// 订阅--推送数据
        /// </summary>
        public void SubScribeRuleEngine()
        {
            RabbitMQClient.GetInstance.Subscribe(QUNEUE_NAME, Exchange, RouteKey, onRecived);
        }
        #endregion
    }
}
