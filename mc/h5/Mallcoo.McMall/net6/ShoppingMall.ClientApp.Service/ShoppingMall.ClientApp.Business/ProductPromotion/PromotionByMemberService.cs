using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 会员折扣
    /// </summary>
    [PromotionOrder(Order = 5)]
    public class PromotionByMemberService : ProductPromotionAbstract, IProductPromotionService
    {

        #region GetInstance

        private static Lazy<PromotionByMemberService> _instance = new Lazy<PromotionByMemberService>(() => new PromotionByMemberService());
        public static PromotionByMemberService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 会员权益活动
        /// </summary>
        private MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();

        #endregion


        public void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList)
        {
            var list = new List<ExtendOut_Member>();
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(request.ExtendIn);
            if (extendInData == null)
            {
                return;
            }
            var skuIds = extendInData.ExtendIn_Items.Select(x => x.PropertyValueIds).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var productSpecList = work.ProductSpecRep.GetList(x => skuIds.Contains(x.PropertyValueIds)).Select(x => new { x.ID, x.PropertyValueIds }).ToList();
                var productSpecIds = productSpecList.Select(x => x.ID).ToList();
                var specExpensesList = work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(request.MallID, productSpecIds).ToList();
                foreach (var item in specExpensesList)
                {
                    var skuId = productSpecList.FirstOrDefault(x => x.ID == item.ProductSpecID)?.PropertyValueIds ?? "";
                    var extendInItem = extendInData.ExtendIn_Items.FirstOrDefault(x => x.PropertyValueIds == skuId);
                    if (extendInItem != null)
                    {
                        extendInItem.Price = item.Price;
                        extendInItem.SumPrice = item.SumPrice;
                    }
                }
            }

            var shopIds = extendInData.ExtendIn_Items.Select(x => x.ShopID).ToList();

            if (outList.Any(x => x.ExtendOut_PointsItems != null
            && x.ExtendOut_PointsItems.Count > 0
            && x.ExtendOut_PointsItems.Any(x => x.Amount != 0)))
            {
                return;
            }
            var activities = PromotionBusiness.Instance.GetMedalActivites(request.MallID, skuIds, shopIds, new List<MedalRuleType> { MedalRuleType.CycleMoneyOff, MedalRuleType.StepMoneyOff }, type: MemberActivityType.Member);
            if (activities.Count == 0) { return; }
            var rules = PromotionBusiness.Instance.GetActivityRules(request.MallID, activities.Select(x => x.ID).ToList());

            var obj = JsonConvert.DeserializeObject<ExtendIn>(request.ExtendIn) ?? new ExtendIn();
            List<Tuple<long, string>> fiterList = obj.ExtendIn_Items?.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList() ?? new List<Tuple<long, string>>();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(request.MallID, fiterList);

            Tuple<long, long> cardIdTup = GetUserCard(request);

            //积分动态抵扣 不叠加
            if (extendInData?.ExtendIn_Items.Any(x => x.RightsID == DataDict.BonusToMoney.ToString()) ?? false)
            {
                return;
            }
            if (cardIdTup.Item1 == 0 && cardIdTup.Item2 == 0)
            {
                return;
            }
            List<ExtendOut_Member> extendOut_MedalItems = new List<ExtendOut_Member>();
            foreach (var act in activities)
            {
                if (act.OpenBudget && act.RemainBudget <= 0)
                {
                    continue;
                }
                var skuIdList = extendInData.ExtendIn_Items.Select(x => x.PropertyValueIds).ToList();
                var foldPromotions = GetFoldCatetory(act);

                //若用户使用了优惠券，但不可叠加 
                if ((foldPromotions.Count == 0 || !foldPromotions.Contains(PromotionCatetory.Promotion)) && outList.Exists(x => x.ExtendOut_Coupons != null && x.ExtendOut_Coupons.Count > 0))
                {
                    var couponSkuIds = outList.Where(x => x.ExtendOut_Coupons != null && x.ExtendOut_Coupons.Count > 0).SelectMany(x => x.ExtendOut_Coupons).SelectMany(x => x.PropertyValueIdList).ToList();
                    skuIdList = skuIdList.Except(couponSkuIds).ToList();
                    if (skuIdList.Count == 0)
                    {
                        continue;
                    }
                }
                //若用户使用了勋章优惠，但不可叠加 
                if ((foldPromotions.Count == 0 || !foldPromotions.Contains(PromotionCatetory.Medal)) && outList.Exists(x => x.ExtendOut_MedalItems != null && x.ExtendOut_MedalItems.Count > 0))
                {
                    var medalSkuIds = outList.Where(x => x.ExtendOut_MedalItems != null && x.ExtendOut_MedalItems.Count > 0).SelectMany(x => x.ExtendOut_MedalItems).SelectMany(x => x.SkuIdList).ToList();
                    skuIdList = skuIdList.Except(medalSkuIds).ToList();
                    if (skuIdList.Count == 0)
                    {
                        continue;
                    }
                }
                //若用户使用了满减，但不可叠加 
                if ((foldPromotions.Count == 0 || !foldPromotions.Contains(PromotionCatetory.MoneyOff)) && outList.Exists(x => x.ExtendOut_MoneyOffItems != null && x.ExtendOut_MoneyOffItems.Count > 0))
                {
                    var moneyOffSkuIds = outList.Where(x => x.ExtendOut_MoneyOffItems != null && x.ExtendOut_MoneyOffItems.Count > 0).SelectMany(x => x.ExtendOut_MoneyOffItems).SelectMany(x => x.PropertyValueIdList).ToList();
                    skuIdList = skuIdList.Except(moneyOffSkuIds).ToList();
                    if (skuIdList.Count == 0)
                    {
                        continue;
                    }
                }

                //拼团情况下， 不可以叠加
                if (request.isGroup && (foldPromotions.Count == 0 || !foldPromotions.Contains(PromotionCatetory.Group)))
                {
                    continue;
                }

                var ruleList = rules.Where(x => x.ActivityId == act.ID).OrderByDescending(x => x.ID).ToList();

                MemberRule targetRule = null;
                targetRule = ruleList.FirstOrDefault(x => x.ConditionList.Any(x => x.Id == cardIdTup.Item2 && x.IsPro)) ?? null;
                if (targetRule == null)
                {
                    targetRule = ruleList.FirstOrDefault(x => x.ConditionList.Any(x => x.Id == cardIdTup.Item1 && !x.IsPro));
                }

                //for (int i = ruleList.Count - 1; i >= 0; i--)
                //{
                //    var rule = ruleList[i];
                //    if (!rule.ConditionList.Any(x => x.Id == cardIdTup.Item1 && !x.IsPro) && !rule.ConditionList.Any(x => x.Id == cardIdTup.Item2 && x.IsPro))
                //    {
                //        continue;
                //    }
                //    targetRule = rule;
                //    break;
                //}
                if (targetRule == null)
                {
                    continue;
                }
                var memberPromotion = new ExtendOut_Member();
                memberPromotion.ActivityId = act.ID;
                memberPromotion.OpenBudget = act.OpenBudget;
                memberPromotion.SkuIdList = new List<string>();
                memberPromotion.ShopIdList = new List<long>();
                memberPromotion.FoldPromotionList = foldPromotions;
                memberPromotion.RuleStr = JsonConvert.SerializeObject(targetRule);
                if (cardIdTup.Item1 > 0)
                {

                    var card = targetRule.ConditionList.FirstOrDefault(x => !x.IsPro && x.Id == cardIdTup.Item1);
                    if (card != null)
                    {
                        memberPromotion.MemberDtos.Add(new ExtendOut_MemebrItem
                        {
                            ID = card.Id,
                            IsPro = card.IsPro,
                            Name = card.Name,
                            RuleType = act.RuleType
                        });
                    }
                }
                if (cardIdTup.Item2 > 0)
                {

                    var card = targetRule.ConditionList.FirstOrDefault(x => x.IsPro && x.Id == cardIdTup.Item2);
                    if (card != null)
                    {
                        memberPromotion.MemberDtos.Add(new ExtendOut_MemebrItem
                        {
                            ID = card.Id,
                            IsPro = card.IsPro,
                            Name = card.Name,
                            RuleType = act.RuleType
                        });
                    }
                }
                List<string> _skuIds = new List<string>();
                List<long> _shopIds = new List<long>();
                if (act.JoinType == MedalJoinType.Shop)
                {
                    _shopIds = act.JoinItems.Where(x => shopIds.Contains(x.ShopId)).Select(x => x.ShopId).ToList();
                    _skuIds = extendInData.ExtendIn_Items.Where(x => _shopIds.Contains(x.ShopID)&& skuIdList.Contains(x.PropertyValueIds)).Select(x => x.PropertyValueIds).ToList();
                }
                else if (act.JoinType == MedalJoinType.Product)
                {
                    _skuIds = act.JoinItems.Where(x => skuIdList.Contains(x.SkuId)).Select(x => x.SkuId).ToList();
                    _shopIds = extendInData.ExtendIn_Items.Where(x => _skuIds.Contains(x.PropertyValueIds)).Select(x => x.ShopID).ToList();
                }
                if (_skuIds.Count == 0)
                {
                    continue;
                }
                //秒杀过滤
                if (seckillPropertyValueIds.Count > 0 && (act.FoldConfigList == null || !act.FoldConfigList.Contains(PromotionFlodType.Seckill_Member)))
                {
                    _skuIds = _skuIds.Where(x => !seckillPropertyValueIds.Contains(x)).ToList();
                }
                if (_skuIds.Count == 0)
                {
                    continue;
                }
                var totalPrice = extendInData.ExtendIn_Items.Where(x => _skuIds.Contains(x.PropertyValueIds)).Sum(x => x.Price * x.BuyCount);
                memberPromotion.TheoryAmount = GetPrmotionPrice(act, targetRule, totalPrice);
                memberPromotion.Amount = memberPromotion.TheoryAmount;
                if (memberPromotion.Amount <= 0)
                {
                    continue;
                }
                memberPromotion.SkuIdList = _skuIds;
                memberPromotion.ShopIdList = _shopIds;
                if (act.OpenBudget && act.RemainBudget < Convert.ToInt64(memberPromotion.TheoryAmount * 100))
                {
                    memberPromotion.Amount = Convert.ToDecimal(act.RemainBudget / 100.0);
                }
                extendOut_MedalItems.Add(memberPromotion);
            }

            outList.Add(new ExtendOut
            {
                ExtendOut_Members = extendOut_MedalItems
            });
        }

        /// <summary>
        /// 计算优惠金额
        /// </summary>
        /// <param name="rule"></param>
        /// <param name="totalPrice"></param>
        /// <returns></returns>
        private decimal GetPrmotionPrice(MemberActivity act, MemberRule rule, decimal totalPrice)
        {
            //注解
            //最高优惠金额一定大于优惠金额
            //折扣无循环满减
            //无门槛的情况无循环,若金额优惠，不管上限
            //若ConditionPrice==PromotionLimit 并且是金额优惠的 就没有循环满减
            //若ConditionPrice==0 & PromotionLimit>0,均无循环
            //若ConditionPrice>0 & PromotionLimit=0,仅金额循环满减

            for (int i = rule.RuleList.Count - 1; i >= 0; i--)
            {
                var item = rule.RuleList[i];
                if (totalPrice < Convert.ToDecimal(item.ConditionPrice)) { continue; }
                //无门槛
                if (item.ConditionPrice == 0)
                {
                    //无上限
                    if (item.PromotionLimit == 0)
                    {
                        if (item.PromotionType == MedalPromotionType.Discount)//折扣
                        {
                            return Math.Min(totalPrice, Math.Floor(Convert.ToDecimal(10 - item.Promotion) * totalPrice * 10) / 100);
                        }
                        return Math.Min(totalPrice, Convert.ToDecimal(item.Promotion));//金额
                    }
                    //有上限的情况
                    decimal discount = 0;
                    if (item.PromotionType == MedalPromotionType.Discount)
                    {
                        discount = Math.Min(totalPrice, Math.Floor(Convert.ToDecimal(10 - item.Promotion) * totalPrice * 10) / 100);
                        return Math.Min(discount, Convert.ToDecimal(item.PromotionLimit));
                    }
                    discount = Math.Min(totalPrice, Convert.ToDecimal(item.Promotion));
                    return Math.Min(discount, Convert.ToDecimal(item.PromotionLimit));
                }

                //有门槛
                decimal promotion = 0;
                if (item.PromotionType == MedalPromotionType.Money)
                {
                    if (act.RuleType == MedalRuleType.StepMoneyOff)
                    {
                        promotion = Convert.ToDecimal(item.Promotion);
                    }
                    else if (act.RuleType == MedalRuleType.CycleMoneyOff)
                    {
                        //金额优惠有循环
                        int times = (int)Math.Floor(totalPrice / Convert.ToDecimal(item.ConditionPrice));
                        promotion = Convert.ToDecimal(item.Promotion) * times;
                    }
                }
                else if (item.PromotionType == MedalPromotionType.Discount)
                {
                    //折扣无循环
                    promotion = Math.Floor(Convert.ToDecimal(10 - item.Promotion) * totalPrice * 10) / 100;
                }
                //有上限 
                if (item.PromotionLimit > 0)
                {
                    promotion = Math.Min(Convert.ToDecimal(promotion), Convert.ToDecimal(item.PromotionLimit));
                }
                return Math.Min(promotion, totalPrice);
            }
            return 0;
        }

        /// <summary>
        /// 获取用户会员卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Tuple<long, long> GetUserCard(GetExtendOutResultRequest request)
        {
            long proCardLevelId = 0;
            long cardLevelId = 0;

            var getInfoByUIDRequest = new GetInfoByUIDRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            };
            try
            {
                //var response = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(getInfoByUIDRequest);
                //proCardLevelId = response.Data?.CardLevelID ?? 0;
                //if (proCardLevelId > 0 && response.Data.MemberPlusStatus != Mc.MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                //{
                //    proCardLevelId = 0;
                //}
                proCardLevelId = 0;

            }
            catch (Exception ex)
            {
            }

            try
            {
                var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(new MallCardGetRequest { MallID = request.MallID, UserID = request.UID });
                cardLevelId = res.Data?.CardTypeID ?? 0;
            }
            catch (Exception ex)
            {
            }

            return new Tuple<long, long>(cardLevelId, proCardLevelId);
        }

        /// <summary>
        ///  可叠加活动类型
        /// </summary>
        /// <param name="activity"></param>
        /// <returns></returns>
        private List<PromotionCatetory> GetFoldCatetory(MemberActivity activity)
        {

            var foldCatetoryList = new List<PromotionCatetory>();
            foreach (var foldType in activity.FoldConfigList ?? new List<PromotionFlodType>())
            {
                switch (foldType)
                {
                    case PromotionFlodType.MoneyOff_Member:
                        foldCatetoryList.Add(PromotionCatetory.MoneyOff);
                        break;
                    case PromotionFlodType.Coupon_Member:
                        foldCatetoryList.Add(PromotionCatetory.Promotion);
                        break;
                    case PromotionFlodType.Medal_Member:
                        foldCatetoryList.Add(PromotionCatetory.Medal);
                        break;
                    case PromotionFlodType.Seckill_Member:
                        foldCatetoryList.Add(PromotionCatetory.Seckill);
                        break;
                    case PromotionFlodType.Group_Member:
                        foldCatetoryList.Add(PromotionCatetory.Group);
                        break;
                    case PromotionFlodType.PointsCash_Member:
                        foldCatetoryList.Add(PromotionCatetory.PointsCash);
                        break;
                    default:
                        break;
                }
            }

            return foldCatetoryList;
        }


        public void GetPromotion(long mallId, List<ProductSModel> sModels, int version)
        {
            if (version < 2)
            {
                return;
            }
            var productIds = sModels.Select(x => x.ID).ToList();
            var shopIds = sModels.Select(x => x.ShopID).ToList();
            var activities = PromotionBusiness.Instance.GetMedalActivites(mallId, productIds, shopIds, new List<MedalRuleType> { MedalRuleType.StepMoneyOff, MedalRuleType.CycleMoneyOff }, type: MemberActivityType.Member);
            if (activities.Count == 0)
            {
                return;
            }
            var rules = PromotionBusiness.Instance.GetActivityRules(mallId, activities.Select(x => x.ID).ToList());
            foreach (var item in sModels)
            {
                foreach (var act in activities)
                {
                    if (act.OpenBudget && act.RemainBudget <= 0) {
                        continue;
                    }
                    if ((act.JoinItems.Any(t => t.ProductId == item.ID) && act.JoinType == MedalJoinType.Product) ||
                (act.JoinItems.Any(t => t.ShopId == item.ShopID) && act.JoinType == MedalJoinType.Shop))
                    {
                        var extent = new PromotionExtent();
                        if (act.JoinType == MedalJoinType.Shop)
                        {
                            extent.IsAll = true;
                        }
                        else if (item.SkuList != null)
                        {
                            extent.PropertyValueIds = act.JoinItems.Select(x => x.SkuId).ToList().Intersect(item.SkuList.Select(x => x.PropertyValueIds).ToList()).ToList();
                        }
                        var _rules = rules.Where(x => x.ActivityId == act.ID).ToList();
                        var promotionDescList = new List<string>();
                        foreach (var rule in _rules)
                        {
                            promotionDescList.Add(PromotionBusiness.Instance.GetRuleDescriptionForMember(rule, act));
                        }
                        item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                        item.PromotionTypeList.Add(new PromotionInfo
                        {
                            PromotionType = PromotionCatetory.MemberPromoton,
                            PromotionName = string.Join("", promotionDescList) + act.BudgetDesc,
                            RefId = act.ID,
                            Extent = extent,
                            FoldCatetoryList = GetFoldCatetory(act)
                        });
                    }
                }
            }
        }


        public override RefType REF_TYPE => RefType.Member;

        public override Tuple<bool, List<long>, List<long>> GetShopIdsByRefIds(List<long> refIds, RefType refType)
        {
            if (refType != REF_TYPE)
            {
                return null;
            }
            List<long> shopIds = new List<long>();
            List<long> productIds = new List<long>();
            bool isMedal = IsPromotion(refIds, refType);
            if (isMedal)
            {
                var _list = memberActivityRep.GetMedalIds(refIds, activityType: MemberActivityType.Member);
                if (_list.Count == 0)
                {
                    return new Tuple<bool, List<long>, List<long>>(!isMedal, shopIds, productIds);
                }
                shopIds = _list.Where(x => x.JoinType == MedalJoinType.Shop).SelectMany(x => x.JoinItems.Select(t => t.ShopId)).ToList();
                productIds = _list.Where(x => x.JoinType == MedalJoinType.Product).SelectMany(x => x.JoinItems.Select(t => t.ProductId)).ToList();
            }

            return new Tuple<bool, List<long>, List<long>>(!isMedal, shopIds, productIds);
        }
    }
}
