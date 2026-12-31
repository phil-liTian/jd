using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel;
using ShoppingMall.Entity.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using ShoppingMall.ClientApp.ServiceModel;
using Mc.PayCenter.Protocol.LaKaLa.Std;
using Mc.PayCenter.Enum.Std;
using Amazon.Runtime.Internal.Transform;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 券相关优惠计算
    /// </summary>
    public class CouponPromotionService
    {
        #region GetInstance

        private static Lazy<CouponPromotionService> _instance = new Lazy<CouponPromotionService>(() => new CouponPromotionService());
        public static CouponPromotionService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private CouponPromotionService() { }
        #endregion

        /// <summary>
        /// 获取符合的我的券列表数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="discountCouponList"></param>
        /// <returns></returns>
        public List<GetMyCouponListModel> GetMyCouponList(long mallID, long uid, List<DiscountCoupon> discountCouponList)
        {
            var res = GetMyCouponListResult(mallID, uid, new List<string>());
            if (res.Data == null || res.Data.Count == 0)
            {
                return new List<GetMyCouponListModel>();
            }
            return res.Data.Where(x => discountCouponList.Exists(y => (x.RuleNo == y.CouponCode && y.CouponCategory == CouponCategoryEnum.Mall) || (x.GroupRuleNo == y.CouponCode && y.CouponCategory == CouponCategoryEnum.Group))).ToList();
        }

        /// <summary>
        ///  验证使用上限
        /// </summary>
        public Tuple<Dictionary<string, int>, List<DiscountCoupon>, List<GetMyCouponListModel>> VerifyLimit(long mallID, long uid, string orderRecord, List<DiscountCoupon> usableList, List<GetMyCouponListModel> usableMyList)
        {
            //<券编号,使用上限,券种类>
            List<Tuple<string, int, CouponCategoryEnum>> tuple = new List<Tuple<string, int, CouponCategoryEnum>>();
            List<GetMyCouponListModel> newMyCouponListModel = new List<GetMyCouponListModel>();
            foreach (var item in usableList)
            {
                //查询券使用记录数
                var couponUseCount = PromotionBusiness.Instance.CountCouponUsed(mallID, uid, orderRecord, item.CouponCode);
                var perUsedLimit = item.JoinLimitList.FirstOrDefault(x => x.JoinLimitType == Enum.DiscountCouponJoinLimitType.PerUsedLimit);
                var orderUsedLimit = item.JoinLimitList.FirstOrDefault(x => x.JoinLimitType == Enum.DiscountCouponJoinLimitType.OrderUsedLimit);
                //可以使用上限值
                int limit = (int)(perUsedLimit.Quantity - couponUseCount <= orderUsedLimit.Quantity ? perUsedLimit.Quantity - couponUseCount : orderUsedLimit.Quantity);
                //是否超出人均使用上限
                if (couponUseCount >= perUsedLimit.Quantity)
                {
                    continue;
                }

                tuple.Add(new Tuple<string, int, CouponCategoryEnum>(item.CouponCode, limit, item.CouponCategory));
            }

            var couponCodes = tuple.Select(x => x.Item1).ToList();
            //筛选我的券符合上限的
            var _usableList = usableList.Where(x => couponCodes.Contains(x.CouponCode)).ToList();
            //筛选 1.人均上限和订单上限 
            foreach (var item in tuple)
            {
                int limit = item.Item2;
                List<GetMyCouponListModel> take = usableMyList
                    .Where(x => (x.RuleNo == item.Item1 && item.Item3 == CouponCategoryEnum.Mall)
                    || (x.GroupRuleNo == item.Item1 && item.Item3 == CouponCategoryEnum.Group))
                    .Take(limit).ToList();
                newMyCouponListModel.AddRange(take);
            }
            return new Tuple<Dictionary<string, int>, List<DiscountCoupon>, List<GetMyCouponListModel>>(tuple.ToDictionary(x => x.Item1, t => t.Item2), _usableList, newMyCouponListModel);
        }

        /// <summary>
        /// 计算券的价格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="extendInData"></param>
        /// <param name="usableList"></param>
        /// <param name="usableMyList"></param>
        /// <returns></returns>
        public Tuple<Dictionary<string, double>, List<GetMyCouponListModel>> VerifyPrice(long mallID, ExtendIn extendInData, List<DiscountCoupon> usableList, List<GetMyCouponListModel> usableMyList)
        {
            //<券编号,<商品金额（商户核销）>>
            Dictionary<string, double> rulePriceDict = new Dictionary<string, double>();

            List<GetMyCouponListModel> newMyCouponListModel = new List<GetMyCouponListModel>();

            //过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);
            //优惠券支持公共商品库商品 2021-07-19
            var itemsData = extendInData.ExtendIn_Items.Where(o => !seckillPropertyValueIds.Contains(o.PropertyValueIds)).ToList();

            foreach (var item in usableList)
            {
                GetMyCouponListModel? curMyCoupon = usableMyList?.FirstOrDefault(x =>
                (x.RuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Mall)
                || (x.GroupRuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Group)) ?? null;
                if (curMyCoupon == null) { continue; }
                double totalPrice = 0;
                List<long> useShopIds = new List<long>();
                var _itemData = itemsData;
                if (item.SupportProduct)
                {
                    var skuIds = item.SkuList.Select(x => x.PropertyValueIds).ToList();
                    _itemData = itemsData.Where(x => skuIds.Contains(x.PropertyValueIds)).ToList();
                }
                //代金券 筛选达到满减
                if (curMyCoupon.Type == Mc.CouponCenter.Enum.CardVoucherType.Vouchers)
                {
                    if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                    {
                        var items = _itemData;

                        totalPrice = (double)items.Sum(x => x.Amount);
                    }
                    else if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        useShopIds = curMyCoupon.JoinShopList.Select(y => y.ID).ToList();
                        var items = _itemData.Where(x => useShopIds.Contains(x.ShopID));
                        totalPrice = (double)items.Sum(x => x.Amount);
                        //券商户核销 只保留 购买的商品对应的商户id
                        var itemsShopIds = _itemData.Select(x => x.ShopID).Distinct();
                        curMyCoupon.JoinShopList = curMyCoupon.JoinShopList.Where(x => itemsShopIds.Contains(x.ID)).ToList();
                    }
                    if ((!curMyCoupon.Deductible.HasValue || curMyCoupon.Deductible.Value == 0) && totalPrice > 0)
                    {
                        rulePriceDict.Add(item.CouponCode, curMyCoupon.ReduceMoney.Value);
                        continue;
                    }
                    if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice >= curMyCoupon.Deductible.Value)
                    {
                        rulePriceDict.Add(item.CouponCode, curMyCoupon.ReduceMoney.Value);
                        continue;
                    }
                }
                //折扣券 筛选（商户核销，满足条件）
                else if (curMyCoupon.Type == Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon)
                {
                    if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                    {
                        var items = _itemData;
                        totalPrice = (double)items.Sum(x => x.Amount);
                    }
                    else if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        useShopIds = curMyCoupon.JoinShopList.Select(y => y.ID).ToList();
                        var items = _itemData.Where(x => useShopIds.Contains(x.ShopID));
                        totalPrice = (double)items.Sum(x => x.Amount);
                        //券商户核销 只保留 购买的商品对应的商户id
                        var itemsShopIds = _itemData.Select(x => x.ShopID).Distinct();
                        curMyCoupon.JoinShopList = curMyCoupon.JoinShopList.Where(x => itemsShopIds.Contains(x.ID)).ToList();
                    }
                    var price = Math.Round(totalPrice * (1 - curMyCoupon.DiscountAmount.Value / 10), 2);
                    if ((!curMyCoupon.Deductible.HasValue || curMyCoupon.Deductible.Value == 0) && totalPrice > 0)
                    {
                        if (price > 0)
                        {
                            rulePriceDict.Add(item.CouponCode, price);
                        }
                        continue;
                    }
                    if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice >= curMyCoupon.Deductible.Value)
                    {
                        if (price > 0)
                        {
                            rulePriceDict.Add(item.CouponCode, price);
                        }
                        continue;
                    }
                }
            }
            foreach (var item in rulePriceDict)
            {
                if (item.Value > 0)
                {
                    var coupon = usableList.FirstOrDefault(x => x.CouponCode == item.Key);
                    if (coupon == null)
                    {
                        continue;
                    }
                    var take = usableMyList.Where(x => (x.RuleNo == item.Key && coupon.CouponCategory == CouponCategoryEnum.Mall) || (x.GroupRuleNo == item.Key && coupon.CouponCategory == CouponCategoryEnum.Group)).ToList();
                    if (take.Count > 0)
                    {
                        newMyCouponListModel.AddRange(take);
                    }
                }
            }
            var newRulePriceDict = new Dictionary<string, double>();

            foreach (var item in newMyCouponListModel)
            {
                if (!rulePriceDict.ContainsKey(item.RuleNo))
                {
                    continue;
                }
                newRulePriceDict.Add(item.VCode, rulePriceDict[item.RuleNo]);
            }
            return new Tuple<Dictionary<string, double>, List<GetMyCouponListModel>>(newRulePriceDict, newMyCouponListModel);
        }

        /// <summary>
        /// 券中心我的券列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public APIResponse<List<GetMyCouponListModel>> GetMyCouponListResult(long mallID, long uid, List<string> vcodeList)
        {
            GetMyCouponListParam request = new GetMyCouponListParam();
            request.MallID = mallID;
            request.UserID = uid;
            request.CouponTypeList = new List<Mc.CouponCenter.Enum.CardVoucherType>() { Mc.CouponCenter.Enum.CardVoucherType.Vouchers, Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon };
            request.UseState = Mc.CouponCenter.Enum.UseCouponState.Normal;
            request.SearchType = 2;
            request.MinID = 0;
            request.VCodeList = vcodeList;
            request.PageSize = 200;
            var myCouponListRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponList(request);
            myCouponListRes.Data = myCouponListRes.Data ?? new List<GetMyCouponListModel>();
            return myCouponListRes;
        }

        /// <summary>
        /// 获取与满减活动叠加的券
        /// </summary>
        /// <param name="discountCouponList"></param>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public Tuple<bool, List<DiscountCoupon>> FilterCouponList(List<DiscountCoupon> discountCouponList, long mallID, string extend)
        {
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID) ?? new Entity.MallConfig();
            //若开启 满减与优惠券叠加则无法走优惠券叠加的模式
            if (!mallConfig.CouponAndMoneyOff)
            {
                return new Tuple<bool, List<DiscountCoupon>>(false, discountCouponList);
            }
            var moneyOffList = PromotionBusiness.Instance.GetMoneyOff(mallID, MoneyOffType.FullMoney);
            moneyOffList.AddRange(PromotionBusiness.Instance.GetMoneyOff(mallID, MoneyOffType.FullQuantity));
            List<DiscountCoupon> newDiscountCouponList = new List<DiscountCoupon>();
            foreach (var moneyOff in moneyOffList)
            {
                List<ExtendOut_MoneyOff> extendOut_MoneyOffItems = new List<ExtendOut_MoneyOff>();
                PromotionBusiness.Instance.VerifyMoneyOffRule(mallID, extend, moneyOff, extendOut_MoneyOffItems);
                //存在满减有优惠情况，需要过滤不支持与优惠券叠加的活动
                if (extendOut_MoneyOffItems.Count > 0)
                {
                    newDiscountCouponList = discountCouponList.Where(x => x.CouponAndMoneyOff).ToList();
                    break;
                }
            }
            return new Tuple<bool, List<DiscountCoupon>>(newDiscountCouponList.Count > 0, newDiscountCouponList);
        }

    }
}
