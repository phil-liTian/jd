using Amazon.Runtime.Internal.Transform;
using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business.ProductPromotion.Model;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Mongo.PointsCash;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using System.Collections.Generic;
using System.Diagnostics;

namespace ShoppingMall.ClientApp.Business.ProductPromotion
{
    /// <summary>
    /// 积分抵现
    /// </summary>
    [PromotionOrder(Order = 99)]
    public class PromotionByPointsCashService : ProductPromotionAbstract, IProductPromotionService
    {

        #region GetInstance

        private static Lazy<PromotionByPointsCashService> _instance = new Lazy<PromotionByPointsCashService>(() => new PromotionByPointsCashService());
        public static PromotionByPointsCashService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        private PointsCashActivityRepository pointsCashActivityRep => RepositoryContainer.Resolve<PointsCashActivityRepository>();

        private PointsCashUserRecordRepository pointsCashUserRecordRep => RepositoryContainer.Resolve<PointsCashUserRecordRepository>();

        private PointsCashConfigRepository pointsCashConfigRep => RepositoryContainer.Resolve<PointsCashConfigRepository>();

        #endregion
        public void GetPromotion(long mallId, List<ProductSModel> sModels, int version)
        {
            var shopIds = sModels.Select(x => x.ShopID).ToList();
            var activities = PointsCashActivityBusiness.Instance.GetListByShopIds(mallId, shopIds);
            if (activities.Count == 0) { return; }
            Dictionary<long, string> actRuleDict = new Dictionary<long, string>();
            foreach (var item in sModels)
            {
                if (item.SourceMallID > 0 || item.SourceShopID > RepositoryConfig.VirtulShopID)
                {
                    continue;
                }
                foreach (var activity in activities)
                {
                    if (activity.JoinType != PointsCashJoinType.AllShop && !(activity.ShopIDList?.Contains(item.ShopID) ?? false))
                    {
                        continue;
                    }

                    if (!actRuleDict.ContainsKey(activity.ID))
                    {
                        actRuleDict.Add(activity.ID, PromotionRuleDescHelper.PointsCashRuleDesc(activity));
                    }
                    item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                    ///可叠加活动类型
                    List<PromotionCatetory> foldCatetoryList = GetFoldCatetory(activity);
                    item.PromotionTypeList.Add(new PromotionInfo
                    {
                        PromotionType = PromotionCatetory.PointsCash,
                        PromotionName = actRuleDict[activity.ID],
                        RefId = activity.ID,
                        FoldCatetoryList = foldCatetoryList
                    });
                }

            }

        }

        /// <summary>
        ///  可叠加活动类型
        /// </summary>
        /// <param name="activity"></param>
        /// <returns></returns>
        private static List<PromotionCatetory> GetFoldCatetory(PointsCashActivity activity)
        {

            var foldCatetoryList = new List<PromotionCatetory>();
            foreach (var foldType in activity.FoldConfigList ?? new List<PromotionFlodType>())
            {
                switch (foldType)
                {
                    case PromotionFlodType.MoneyOff_PointsCash:
                        foldCatetoryList.Add(PromotionCatetory.MoneyOff);
                        break;
                    case PromotionFlodType.Coupon_PointsCash:
                        foldCatetoryList.Add(PromotionCatetory.Promotion);
                        break;
                    case PromotionFlodType.Medal_PointsCash:
                        foldCatetoryList.Add(PromotionCatetory.Medal);
                        break;
                    case PromotionFlodType.Seckill_PointsCash:
                        foldCatetoryList.Add(PromotionCatetory.Seckill);
                        break;
                    case PromotionFlodType.Group_PointsCash:
                        foldCatetoryList.Add(PromotionCatetory.Group);
                        break;
                    case PromotionFlodType.Member_PointsCash:
                        foldCatetoryList.Add(PromotionCatetory.MemberPromoton);
                        break;
                    default:
                        break;
                }
            }

            return foldCatetoryList;
        }

        public override RefType REF_TYPE => RefType.PointsCash;

        public override Tuple<bool, List<long>, List<long>> GetShopIdsByRefIds(List<long> refIds, RefType refType)
        {
            if (refType != REF_TYPE)
            {
                return null;
            }
            List<long> shopIds = new List<long>();
            List<long> productIds = new List<long>();
            bool isPointsCash = IsPromotion(refIds, refType);
            if (isPointsCash)
            {
                var _list = pointsCashActivityRep.GetByIds(refIds);
                if (_list.Count == 0)
                {
                    return new Tuple<bool, List<long>, List<long>>(!isPointsCash, shopIds, productIds);
                }
                bool isAll = _list.Exists(x => x.JoinType == PointsCashJoinType.AllShop);

                shopIds = isAll ? null : _list.Where(x => x.JoinType == PointsCashJoinType.PartShop && x.ShopIDList != null).SelectMany(x => x.ShopIDList).ToList();
            }
            return new Tuple<bool, List<long>, List<long>>(!isPointsCash, shopIds, productIds);
        }

        public void GetExtendOutResult(GetExtendOutResultRequest request, List<ExtendOut> outList)
        {
            return;
        }

        public PointsCashPromotionDto GetOrderPromotion(GetExtendOutResultRequest request, List<OrderDetail> orderDetails, List<OrderPromotionDetail> orderPromotionDetailList, bool deductBudget, bool isGroup = false, List<string> seckillPropertyValueIds = null)
        {
            var res = new PointsCashPromotionDto();
            var orderDetailList = orderDetails.Where(x => (x.MallID > 0 && x.MallID == x.SourceMallID) || (x.SourceMallID == 0 && x.SourceShopID < RepositoryConfig.VirtulShopID)).ToList();
            var shopIds = orderDetailList.Select(x => x.ShopID).ToList();
            var activities = PointsCashActivityBusiness.Instance.GetListByShopIds(request.MallID, shopIds);
            if (activities.Count == 0)
            {
                return res;
            }

            Result<MallCardGetResponse> userCardRes;
            Result<GetInfoByUIDModel> plusCardRes;
            PointsCashConfig pointsCashConfig;
            decimal ratePoints, rateAmount;
            //获取积分兑换比例
            var rateRes = GetRate(request, res, out userCardRes, out plusCardRes, out pointsCashConfig, out ratePoints, out rateAmount);
            string cardId = rateRes.Item1;
            string plusCardId = rateRes.Item2;

            if (request.UseBonusType == 1 && request.UsePoints == 0)
            {

                return res;
            }

            Dictionary<long, List<OrderDetail>> actSkuDict = new Dictionary<long, List<OrderDetail>>();//活动对应商品信息
            Dictionary<long, Tuple<decimal, decimal>> dicountMaxDict = new Dictionary<long, Tuple<decimal, decimal>>();//活动最大优惠  item1 金额  item2 积分

            //活动校验,返回是否超预算
            var checkTup = CheckActivity(request, orderDetailList, orderPromotionDetailList, isGroup, res, activities, ratePoints, rateAmount, actSkuDict, dicountMaxDict, seckillPropertyValueIds);
            var overBudget = checkTup.Item1;
            if (dicountMaxDict.Count == 0)
            {
                return res;
            }

            //需要使用的最多积分
            decimal usingPoints = dicountMaxDict.Sum(x => x.Value.Item2);
            //排序
            List<long> actSortList = dicountMaxDict.OrderBy(x => x.Value.Item1).Select(x => x.Key).ToList();

            //用户可用积分
            decimal usePoints = usingPoints;
            if (request.UsePoints > 0 && usingPoints > request.UsePoints)
            {
                usePoints = request.UsePoints;
            }
            if (usePoints > request.UserPoints)
            {
                usePoints = request.UserPoints;
            }
            if (request.UseBonusType == 0)
            {
                usePoints = Math.Min(request.UserPoints, usePoints);
            }

            //活动优惠计算
            var tup = ActDiscountCalcu(request, orderDetailList, orderPromotionDetailList, res, activities, userCardRes, plusCardRes, pointsCashConfig, ratePoints, rateAmount, cardId, plusCardId, actSkuDict, dicountMaxDict, actSortList, usePoints);
            Dictionary<long, PointsCashActivity> actDict = tup.Item1;
            res.FriendlyTips = tup.Item2;
            if (orderPromotionDetailList.SelectMany(x => x.PromotionItems).Any(x => x.Type == PromotionType.PointsCash))
            {
                res.ShowTypeDict = new Dictionary<int, string>();
            }

            if (orderPromotionDetailList.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.PromotionPoints) == 0)
            {
                res.RatePoints = ratePoints;
                res.RateMoney = rateAmount;
                res.ShowTypeDict.Add(1, $"满{ratePoints}积分可参与");
                return res;
            }
            foreach (var item in actDict)
            {
                if (!item.Value.OpenBudget) { continue; }
                if ((item.Value.RemainBudget * 1.0 / item.Value.TotalBudget) < 0.05)
                {
                    res.Under5Percent = true;
                    break;
                }
            }
            if (deductBudget)
            {
                DeductBudget(request, orderDetailList, orderPromotionDetailList, res, actDict);
            }
            if (overBudget)
            {
                res.ShowTypeDict.Add(999, $"当前积分抵现活动有优惠预算上限，实际优惠金额以活动剩余预算金额为准。");
            }
            if (request.UseBonusType == 0)
            {
                res.InputTips = $"{checkTup.Item2}，当前最多可使用{Math.Abs(orderPromotionDetailList.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.PromotionPoints))}积分";
            }
            return res;
        }

        /// <summary>
        /// 活动优惠计算
        /// </summary>
        /// <param name="request"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderPromotionDetailList"></param>
        /// <param name="res"></param>
        /// <param name="activities"></param>
        /// <param name="userCardRes"></param>
        /// <param name="plusCardRes"></param>
        /// <param name="pointsCashConfig"></param>
        /// <param name="ratePoints"></param>
        /// <param name="rateAmount"></param>
        /// <param name="cardId"></param>
        /// <param name="plusCardId"></param>
        /// <param name="actSkuDict"></param>
        /// <param name="dicountMaxDict"></param>
        /// <param name="actSortList"></param>
        /// <param name="usePoints"></param>
        /// <returns></returns>
        private static Tuple<Dictionary<long, PointsCashActivity>, string> ActDiscountCalcu(GetExtendOutResultRequest request, List<OrderDetail> orderDetailList, List<OrderPromotionDetail> orderPromotionDetailList, PointsCashPromotionDto res, List<PointsCashActivity> activities, Result<MallCardGetResponse> userCardRes, Result<GetInfoByUIDModel> plusCardRes, PointsCashConfig pointsCashConfig, decimal ratePoints, decimal rateAmount, string cardId, string plusCardId, Dictionary<long, List<OrderDetail>> actSkuDict, Dictionary<long, Tuple<decimal, decimal>> dicountMaxDict, List<long> actSortList, decimal usePoints)
        {
            //总最大优惠
            var allMaxDiscount = dicountMaxDict.Sum(x => x.Value.Item1);

            var actDict = activities.ToDictionary(x => x.ID, x => x);
            var allProductAmount = orderDetailList.Sum(x => x.SubTotalPrice);

            var index = 1;
            decimal tempUsePoints = usePoints;
            bool hadBudget = false;
            string friendlyTips = "";

            foreach (var actId in actSortList)
            {
                var act = actDict[actId];
                if (!hadBudget && act.OpenBudget)
                {
                    hadBudget = true;
                    if (string.IsNullOrEmpty(friendlyTips) && (act.RemainBudget * 1.0 / act.TotalBudget) < 0.05)
                    {
                        friendlyTips = "可用优惠金额即将抵达上限";
                    }
                }
                var skuIds = actSkuDict[actId].Select(x => x.PropertyValueIds).ToList();
                var _orderDetailList = orderDetailList.Where(x => skuIds.Contains(x.PropertyValueIds)).ToList();
                var orderAmount = _orderDetailList.Sum(x => x.SubTotalPrice);

                decimal tempPoints = 0;

                if (index == actSortList.Count)
                {
                    tempPoints = tempUsePoints;
                }
                else
                {
                    tempPoints = Math.Floor(usePoints * dicountMaxDict[actId].Item1 / allMaxDiscount);
                }
                if (tempPoints > dicountMaxDict[actId].Item2)
                {
                    tempPoints = dicountMaxDict[actId].Item2;
                }

                var rate = Math.Floor(tempPoints / ratePoints);
                var _tempPoints = ratePoints * rate;
                if (tempPoints > _tempPoints)
                {
                    tempPoints = _tempPoints;
                }

                var tempDiscount = Math.Floor(tempPoints * rateAmount * 100 / ratePoints) / 100;
                if (tempDiscount > dicountMaxDict[actId].Item1)
                {
                    tempDiscount = dicountMaxDict[actId].Item1;
                    rate = Math.Floor(tempDiscount / rateAmount);
                    tempPoints = rate * ratePoints;
                    tempDiscount = rate * rateAmount;
                }
                //若超过了 剩余商品金额，需要反算积分
                if (tempDiscount > orderAmount)
                {
                    tempDiscount = orderAmount;
                    rate = Math.Floor(tempDiscount / rateAmount);
                    tempPoints = rate * ratePoints;
                    tempDiscount = rate * rateAmount;
                }

                //按比例计算如果超过实际支付金额 需要调整
                decimal remainDeductMonery = tempDiscount;
                decimal remainUsePoint = tempPoints;
                _orderDetailList = _orderDetailList.OrderBy(x => x.SubTotalPrice).ToList();//金额小的商品先算

                decimal actPoints = 0;//记录实际扣减积分
                var itemIndex = 1;
                foreach (var orderDetail in _orderDetailList)
                {
                    if (itemIndex == _orderDetailList.Count)
                    {
                        //超过订单金额最多优惠订单金额
                        if (remainDeductMonery > orderDetail.SubTotalPrice)
                        {
                            remainDeductMonery = orderDetail.SubTotalPrice;
                            var _tempRate = Math.Floor(remainDeductMonery / rateAmount);
                            remainUsePoint = _tempRate * ratePoints;
                            remainDeductMonery = _tempRate * rateAmount;
                        }
                        actPoints += remainUsePoint;
                        orderDetail.SubTotalPrice -= remainDeductMonery;
                        orderDetail.SubTotalPoints += remainUsePoint;
                        orderDetail.SubTotalPrice2 = (double)(Convert.ToDecimal(orderDetail.SubTotalPrice2) - remainDeductMonery);
                        orderDetail.SubTotalPoints2 = (double)(Convert.ToDecimal(orderDetail.SubTotalPoints2) + remainUsePoint);

                        GetOrderPromotion(request, orderPromotionDetailList, userCardRes, cardId, plusCardRes, plusCardId, rateAmount, ratePoints, act, remainDeductMonery, remainUsePoint, orderDetail);
                        break;
                    }
                    var _tempUsePoints = Math.Floor(orderDetail.SubTotalPrice * tempPoints / orderAmount);

                    var tempRate = Math.Floor(_tempUsePoints / ratePoints);
                    _tempUsePoints = tempRate * ratePoints;
                    var _tempDeductMoney = tempRate * rateAmount;

                    //超过订单金额最多优惠订单金额
                    if (_tempDeductMoney > orderDetail.SubTotalPrice)
                    {
                        _tempDeductMoney = orderDetail.SubTotalPrice;
                        tempRate = Math.Floor(_tempDeductMoney / rateAmount);
                        _tempUsePoints = tempRate * ratePoints;
                        _tempDeductMoney = tempRate * rateAmount;
                    }
                    orderDetail.SubTotalPrice -= _tempDeductMoney;
                    orderDetail.SubTotalPoints += _tempUsePoints;
                    orderDetail.SubTotalPrice2 = (double)orderDetail.SubTotalPrice;
                    orderDetail.SubTotalPoints2 = (double)orderDetail.SubTotalPoints;
                    GetOrderPromotion(request, orderPromotionDetailList, userCardRes, cardId, plusCardRes, plusCardId, rateAmount, ratePoints, act, _tempDeductMoney, _tempUsePoints, orderDetail);
                    remainDeductMonery -= _tempDeductMoney;
                    remainUsePoint -= _tempUsePoints;
                    actPoints += _tempUsePoints;
                    itemIndex++;
                }
                tempUsePoints -= actPoints;
                index++;
            }
            //满足最小扣减颗粒度
            if (tempUsePoints >= ratePoints)
            {
                decimal tempUsePrice = Math.Floor(tempUsePoints / ratePoints) * rateAmount;
                //tempUsePrice -= orderPromotionDetailList.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.PointsCash).Sum(x => x.PromotionPrice);
                orderDetailList = orderDetailList.OrderByDescending(x => x.SubTotalPrice).ToList();//金额大的先补
                foreach (var orderDetail in orderDetailList)
                {
                    if (tempUsePoints < rateAmount)
                    {
                        break;
                    }
                    var act = activities.FirstOrDefault(x => x.JoinType == PointsCashJoinType.AllShop || (x.JoinType == PointsCashJoinType.PartShop && x.ShopIDList.Contains(orderDetail.ShopID)));
                    if (act == null)
                    {
                        continue;
                    }
                    decimal budgetRemain = tempUsePrice;
                    if (act.OpenBudget)
                    {
                        budgetRemain = (act.RemainBudget / 100) - orderPromotionDetailList.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.PointsCash && x.RefId == act.ID).Sum(x => x.PromotionPrice);
                    }
                    if (budgetRemain < tempUsePrice)
                    {
                        tempUsePrice = budgetRemain;
                    }
                    decimal _tempUsePrice = tempUsePrice;
                    decimal _tempUserPoints = tempUsePoints;
                    if (orderDetail.SubTotalPrice < tempUsePrice)
                    {
                        _tempUsePrice = orderDetail.SubTotalPrice;
                    }
                    var rate = Math.Floor(_tempUsePrice / rateAmount);
                    _tempUsePrice = rate * rateAmount;
                    _tempUserPoints = rate * ratePoints;

                    orderDetail.SubTotalPrice -= _tempUsePrice;
                    orderDetail.SubTotalPoints += _tempUserPoints;
                    orderDetail.SubTotalPrice2 = (double)orderDetail.SubTotalPrice;
                    orderDetail.SubTotalPoints2 = (double)orderDetail.SubTotalPoints2;
                    GetOrderPromotion(request, orderPromotionDetailList, userCardRes, cardId, plusCardRes, plusCardId, rateAmount, ratePoints, act, _tempUsePrice, _tempUserPoints, orderDetail);
                    tempUsePoints -= _tempUserPoints;
                    tempUsePrice -= _tempUsePrice;

                }
            }

            res.HasBudget = hadBudget;
            return new Tuple<Dictionary<long, PointsCashActivity>, string>(actDict, friendlyTips);
        }

        /// <summary>
        /// 预算扣减
        /// </summary>
        /// <param name="request"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderPromotionDetailList"></param>
        /// <param name="res"></param>
        /// <param name="actDict"></param>
        private void DeductBudget(GetExtendOutResultRequest request, List<OrderDetail> orderDetailList, List<OrderPromotionDetail> orderPromotionDetailList, PointsCashPromotionDto res, Dictionary<long, PointsCashActivity> actDict)
        {
            List<PointsCashUserRecord> records = new List<PointsCashUserRecord>();
            var pointsCashPromotionItems = orderPromotionDetailList.SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.PointsCash).ToList();
            bool isError = false;
            Dictionary<long, List<Tuple<PromotionItem, string>>> dict = new Dictionary<long, List<Tuple<PromotionItem, string>>>();
            foreach (var item in orderPromotionDetailList)
            {
                var promotionItem = item.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.PointsCash);
                if (promotionItem == null)
                {
                    continue;
                }
                if (dict.ContainsKey(promotionItem.RefId))
                {
                    dict[promotionItem.RefId].Add(new Tuple<PromotionItem, string>(promotionItem, item.OrderDetailNbr));
                    continue;
                }
                dict.Add(promotionItem.RefId, new List<Tuple<PromotionItem, string>> { new Tuple<PromotionItem, string>(promotionItem, item.OrderDetailNbr) });
            }
            var now = orderDetailList.FirstOrDefault().CreateTime;
            foreach (var item in dict)
            {
                var act = actDict[item.Key];
                decimal budgetDecimal = item.Value.Select(x => x.Item1).Sum(x => x.PromotionPrice);
                decimal points = item.Value.Select(x => x.Item1).Sum(x => x.PromotionPoints);
                var orderDetailNbrList = item.Value.Select(x => x.Item2)?.ToList() ?? new List<string>();
                List<string> orderNoList = orderDetailList.Where(x => orderDetailNbrList.Contains(x.OrderDetailNbr)).Select(x => x.OrderNo).Distinct().ToList();

                long budget = Convert.ToInt64(budgetDecimal * 100);
                if (act.OpenBudget)
                {
                    var entity = pointsCashActivityRep.FindOneAndUpdate(x => x.ID == item.Key && x.RemainBudget >= budget, x => x
                    .Inc(t => t.RemainBudget, -budget)
                    .Set(t => t.UpdateTime, DateTime.Now));
                    if (entity == null)
                    {
                        isError = true;
                        break;
                    }
                }
                records.Add(new PointsCashUserRecord(request.MallID, request.UID, item.Key, now.ToString("yyyyMMdd"), request.OrderTradeNo, orderNoList, points, budgetDecimal, act.OpenBudget));
            }
            if (records.Count > 0)
            {
                pointsCashUserRecordRep.InsertBatch(records);
            }
            if (isError)
            {
                res.ShowTypeDict.Add(999, "扣减预算失败");
            }
        }

        /// <summary>
        ///  活动校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderPromotionDetailList"></param>
        /// <param name="isGroup"></param>
        /// <param name="res"></param>
        /// <param name="activities"></param>
        /// <param name="ratePoints"></param>
        /// <param name="rateAmount"></param>
        /// <param name="actSkuDict"></param>
        /// <param name="dicountMaxDict"></param>
        private Tuple<bool, string> CheckActivity(GetExtendOutResultRequest request, List<OrderDetail> orderDetailList, List<OrderPromotionDetail> orderPromotionDetailList, bool isGroup, PointsCashPromotionDto res, List<PointsCashActivity> activities, decimal ratePoints, decimal rateAmount, Dictionary<long, List<OrderDetail>> actSkuDict, Dictionary<long, Tuple<decimal, decimal>> dicountMaxDict, List<string> seckillPropertyValueIds)
        {
            bool overBudget = false;
            Dictionary<int, string> tipsDict = new Dictionary<int, string>();
            foreach (var activity in activities)
            {
                var productList = orderDetailList.Where(x => activity.JoinType == PointsCashJoinType.AllShop || activity.ShopIDList.Contains(x.ShopID)).ToList();
                var productAmount = productList.Sum(x => x?.OrlSalePrice * x?.Quantity) ?? 0;
                if (productAmount == 0)
                {
                    continue;
                }
                //用户无积分直接返回
                if (request.UserPoints == 0 || request.UserPoints < ratePoints)
                {
                    SetShowType(res, activity, 1, $"满{ratePoints}积分可参与");
                    break;
                }
                //不满足
                if (activity.OrderThreshold.HasValue && productAmount < activity.OrderThreshold)
                {
                    SetShowType(res, activity, 1, $"满{activity.OrderThreshold}元可参与");
                    continue;
                }
                decimal activityLimit_Remain = activity.ActivityMax ?? 0;
                if (activity.ActivityLimit > 0 || activity.ActivityMax > 0)
                {
                    var act_tuple = pointsCashUserRecordRep.GetByActId(request.MallID, activity.ID, request.UID);
                    if (activity.ActivityLimit > 0 && act_tuple.Item1 >= activity.ActivityLimit)
                    {
                        SetShowType(res, activity, 2, $"已达活动参与次数上限");
                        continue;
                    }
                    if (activity.ActivityMax > 0 && act_tuple.Item2 >= activity.ActivityMax)
                    {
                        SetShowType(res, activity, 4, $"已达活动优惠上限");
                        continue;
                    }
                    activityLimit_Remain -= act_tuple.Item2;
                }

                decimal dailyLimit_Reamin = activity.SingleDayMax ?? 0;
                if (activity.DailyLimit > 0 || activity.SingleDayMax > 0)
                {

                    var day_tuple = pointsCashUserRecordRep.GetByDate(request.MallID, activity.ID, request.UID, DateTime.Now.ToString("yyyyMMdd"));
                    if (activity.DailyLimit > 0 && day_tuple.Item1 >= activity.DailyLimit)
                    {
                        SetShowType(res, activity, 5, $"已达单日参与次数上限");
                        continue;
                    }
                    if (activity.SingleDayMax > 0 && day_tuple.Item2 >= activity.SingleDayMax)
                    {
                        SetShowType(res, activity, 6, $"已达单日活动优惠上限");
                        continue;
                    }
                    dailyLimit_Reamin -= day_tuple.Item2;
                }

                List<string> skuIds = GetUseableSkuIDs(orderPromotionDetailList, isGroup, activity, productList, seckillPropertyValueIds);
                if (skuIds.Count == 0)
                {
                    continue;
                }
                var _orderDateilList = orderDetailList.Where(x => skuIds.Contains(x.PropertyValueIds)).ToList();
                var skuAmount = _orderDateilList.Where(x => x.SubTotalPrice > 0).Sum(x => x?.SubTotalPrice) ?? 0;
                if ((_orderDateilList.Sum(x => x?.SubTotalPrice) ?? 0) == 0)
                {
                    continue;
                }
                actSkuDict.Add(activity.ID, _orderDateilList);
                decimal maxDiscount = Math.Floor(productAmount * (activity.DiscountRate ?? 0)) / 100;
                if (!activity.DiscountRate.HasValue)
                {
                    maxDiscount = productAmount;
                }
                SaveTips(tipsDict, 0, $"已达订单优惠上限");
                var productOrderAmount = _orderDateilList.Where(x => skuIds.Contains(x.PropertyValueIds)).Sum(x => x?.SubTotalPrice) ?? 0;
                if (productOrderAmount < maxDiscount)
                {
                    SaveTips(tipsDict, 1, $"已达订单优惠上限");
                    maxDiscount = productOrderAmount;
                }
                //活动上限
                if (activityLimit_Remain > 0)
                {
                    if (maxDiscount < activityLimit_Remain)
                    {
                        SaveTips(tipsDict, 2, $"已达活动期间优惠上限");
                    }
                    maxDiscount = Math.Min(maxDiscount, activityLimit_Remain);
                }
                //单日上限
                if (dailyLimit_Reamin > 0)
                {
                    if (maxDiscount < dailyLimit_Reamin)
                    {
                        SaveTips(tipsDict, 3, $"已达单日优惠上限");
                    }
                    maxDiscount = Math.Min(maxDiscount, dailyLimit_Reamin);

                }
                //单笔限制
                if (activity.SingleOrderMax.HasValue)
                {
                    if (maxDiscount < activity.SingleOrderMax.Value)
                    {
                        SaveTips(tipsDict, 4, $"已达单笔订单最高优惠上限");
                    }
                    maxDiscount = Math.Min(maxDiscount, activity.SingleOrderMax ?? 0);
                }
                //判断是否超预算
                if (activity.OpenBudget && activity.RemainBudget < maxDiscount * 100)
                {
                    maxDiscount = Convert.ToDecimal(activity.RemainBudget / 100);
                    overBudget = true;
                    SaveTips(tipsDict, 5, $"活动优惠金额不足");
                }

                var maxPoints = Math.Floor(maxDiscount * ratePoints / rateAmount);//积分向下取整
                var rate = Math.Floor(maxPoints / ratePoints);
                maxPoints = rate * ratePoints;
                maxDiscount = rate * rateAmount;
                dicountMaxDict.Add(activity.ID, new Tuple<decimal, decimal>(maxDiscount, maxPoints));
            }
            return new Tuple<bool, string>(overBudget, tipsDict.Count > 0 ? tipsDict.OrderByDescending(x => x.Key).FirstOrDefault().Value : "");
        }

        /// <summary>
        /// 保存提示信息
        /// </summary>
        /// <param name="tipsDict"></param>
        /// <param name="type"></param>
        /// <param name="tips"></param>
        private void SaveTips(Dictionary<int, string> tipsDict, int type, string tips)
        {
            if (tipsDict.ContainsKey(type))
            {
                return;
            }
            tipsDict.Add(type, tips);
        }

        /// <summary>
        /// 获取可用的商品sku
        /// </summary>
        /// <param name="orderPromotionDetailList"></param>
        /// <param name="isGroup"></param>
        /// <param name="activity"></param>
        /// <param name="productList"></param>
        /// <returns></returns>
        private List<string> GetUseableSkuIDs(List<OrderPromotionDetail> orderPromotionDetailList, bool isGroup, PointsCashActivity activity, List<OrderDetail> productList, List<string> seckillPropertyValueIds)
        {
            List<string> skuIds = new List<string>();
            foreach (var item in productList)
            {

                var promotionItems = orderPromotionDetailList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds)?.PromotionItems ?? new List<PromotionItem>();
                if (promotionItems.Count > 0 && (activity.FoldConfigList == null || activity.FoldConfigList.Count == 0))
                {
                    //不能叠加不展示
                    continue;
                }
                if (seckillPropertyValueIds != null && seckillPropertyValueIds.Count > 0 && !(activity.FoldConfigList?.Contains(PromotionFlodType.Seckill_PointsCash) ?? false) && seckillPropertyValueIds.Contains(item.PropertyValueIds))
                {
                    //秒杀不能叠加 过滤
                    continue;
                }
                var promotionTypeList = promotionItems.Select(x => x.Type).ToList();
                if (isGroup)
                {
                    promotionTypeList.Add(PromotionType.Group);
                }
                List<PromotionFlodType> foldConfigList = ConvertPromotionFlodType(promotionTypeList);

                var diffFoldConfigList = foldConfigList.Except(activity.FoldConfigList);
                if (diffFoldConfigList.Count() > 0)
                {
                    continue;
                }
                if (promotionItems.Count(x => x.Type == PromotionType.MemberPromotion && !x.MemberEntity.FoldPromotionList.Contains(PromotionCatetory.PointsCash)) > 0)
                {
                    continue;
                }
                skuIds.Add(item.PropertyValueIds);
            }


            return skuIds;
        }

        /// <summary>
        /// 获取卡等级以及 兑换比例
        /// </summary>
        /// <param name="request"></param>
        /// <param name="res"></param>
        /// <param name="userCardRes"></param>
        /// <param name="plusCardRes"></param>
        /// <param name="pointsCashConfig"></param>
        /// <param name="ratePoints"></param>
        /// <param name="rateAmount"></param>
        /// <returns></returns>
        private Tuple<string, string> GetRate(GetExtendOutResultRequest request, PointsCashPromotionDto res, out Result<MallCardGetResponse> userCardRes, out Result<GetInfoByUIDModel> plusCardRes, out PointsCashConfig pointsCashConfig, out decimal ratePoints, out decimal rateAmount)
        {
            userCardRes = MemberBusiness.GetInstance.GetUserMallCardInfo(request.UID, request.MallID);
            string cardId = userCardRes.Data?.Data?.CardTypeID?.ToString() ?? "";
            plusCardRes = MemberBusiness.GetInstance.GetVIPCardInfoByUID(request.UID, request.MallID);
            string plusCardId = plusCardRes.Data?.MemberPlusStatus == Mc.MemberPro.Code.Common.MemberPlusStatusC.Take_Effect ? plusCardRes.Data.CardLevelID.ToString() : "";
            pointsCashConfig = pointsCashConfigRep.Get(x => x.MallID == request.MallID);
            ratePoints = pointsCashConfig.RatePoints;
            rateAmount = pointsCashConfig.RateMoney;
            if (!string.IsNullOrWhiteSpace(cardId))
            {
                var cardConfig = pointsCashConfig.CardRateList.FirstOrDefault(x => x.CardLevelID == cardId && !x.IsPlus);
                ratePoints = cardConfig?.RatePoints ?? 0;
                rateAmount = cardConfig?.RateMoney ?? 0;
            }
            if (!string.IsNullOrWhiteSpace(plusCardId))
            {
                var cardConfig = pointsCashConfig.CardRateList.FirstOrDefault(x => x.CardLevelID == plusCardId && x.IsPlus);
                if (cardConfig != null)
                {
                    ratePoints = cardConfig?.RatePoints ?? 0;
                    rateAmount = cardConfig?.RateMoney ?? 0;
                }
            }

            if (rateAmount == 0 || ratePoints == 0)
            {
                ratePoints = pointsCashConfig.RatePoints;
                rateAmount = pointsCashConfig.RateMoney;
            }
            res.RatePoints = ratePoints;
            res.RateMoney = rateAmount;
            return new Tuple<string, string>(cardId, plusCardId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="res"></param>
        /// <param name="activity"></param>
        /// <param name="type">999 友好提示</param>
        /// <param name="showTips"></param>
        private static void SetShowType(PointsCashPromotionDto res, PointsCashActivity activity, int type, string showTips)
        {
            if (!res.ShowTypeDict.ContainsKey(type))
            {
                res.ShowTypeDict.Add(type, showTips);
            }
        }

        /// <summary>
        /// 获取订单优惠信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="orderPromotionDetailList"></param>
        /// <param name="userCardRes"></param>
        /// <param name="cardId"></param>
        /// <param name="plusCardRes"></param>
        /// <param name="plusCardId"></param>
        /// <param name="pointsCashConfig"></param>
        /// <param name="act"></param>
        /// <param name="pointsMonery"></param>
        /// <param name="points"></param>
        /// <param name="orderDetail"></param>
        private static void GetOrderPromotion(GetExtendOutResultRequest request, List<OrderPromotionDetail> orderPromotionDetailList, Result<MallCardGetResponse> userCardRes, string cardId, Result<GetInfoByUIDModel> plusCardRes, string plusCardId, decimal rateAmount, decimal ratePoints, PointsCashActivity act, decimal pointsMonery, decimal points, OrderDetail orderDetail)
        {
            var orderPromotionDetail = orderPromotionDetailList.FirstOrDefault(x => x.OrderDetailNbr == orderDetail.OrderDetailNbr);
            if (pointsMonery == 0 && points == 0)
            {
                return;
            }
            //添加优惠
            if (orderPromotionDetail != null)
            {
                var promotionItem = orderPromotionDetail.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.PointsCash);
                if (promotionItem == null)
                {
                    orderPromotionDetail.PromotionItems.Add(new PromotionItem
                    {
                        PromotionPrice = pointsMonery,
                        PromotionPoints = -points,
                        SubPromotionPoints = -points,
                        SubPromotionPrice = pointsMonery,
                        RefId = act.ID,
                        OpenBudget = act.OpenBudget,
                        Type = PromotionType.PointsCash,
                        RateMoney = rateAmount,
                        RatePoints = ratePoints,
                        CardLevel = $"{userCardRes.Data?.Data?.CardTitle?.ToString() ?? ""}【{cardId}】",
                        PlusCardLevel = $"{(plusCardRes.Data?.MemberPlusStatus == Mc.MemberPro.Code.Common.MemberPlusStatusC.Take_Effect ? plusCardRes.Data.CardLevelName.ToString() : "")}【{plusCardId}】",
                    });
                }
                else
                {
                    promotionItem.PromotionPrice += pointsMonery;
                    promotionItem.SubPromotionPrice += pointsMonery;
                    promotionItem.PromotionPoints -= points;
                    promotionItem.SubPromotionPoints -= points;

                }
            }
            else
            {
                orderPromotionDetail = new OrderPromotionDetail()
                {
                    ShopID = orderDetail.ShopID,
                    MallID = request.MallID,
                    PropertyValueIds = orderDetail.PropertyValueIds,
                    Type = OrderPromotionDetailType.Order,
                    OrderDetailId = orderDetail.ID,
                    OrderID = orderDetail.OrderID,
                    OrderDetailNbr = orderDetail.OrderDetailNbr,
                    Updator = orderDetail.Updator,
                    UpdatorID = orderDetail.UpdatorID,
                    OrderNo = orderDetail.OrderNo
                };
                orderPromotionDetail.PromotionItems.Add(new PromotionItem
                {
                    PromotionPrice = pointsMonery,
                    PromotionPoints = -points,
                    SubPromotionPoints = -points,
                    SubPromotionPrice = pointsMonery,
                    RefId = act.ID,
                    Type = PromotionType.PointsCash,
                    RateMoney = rateAmount,
                    OpenBudget = act.OpenBudget,
                    RatePoints = ratePoints,
                    CardLevel = $"{userCardRes.Data?.Data?.CardTitle?.ToString() ?? ""}【{cardId}】",
                    PlusCardLevel = $"{(plusCardRes.Data?.MemberPlusStatus == Mc.MemberPro.Code.Common.MemberPlusStatusC.Take_Effect ? plusCardRes.Data.CardLevelName.ToString() : "")}【{plusCardId}】",
                });
                orderPromotionDetailList.Add(orderPromotionDetail);
            }
        }

        private List<PromotionFlodType> ConvertPromotionFlodType(List<PromotionType> promotionTypeList)
        {
            List<PromotionFlodType> promotionFlodTypes = new List<PromotionFlodType>();
            foreach (var type in promotionTypeList)
            {
                switch (type)
                {
                    case PromotionType.Vouchers:
                    case PromotionType.DiscountCoupon:
                        promotionFlodTypes.Add(PromotionFlodType.Coupon_PointsCash);
                        break;
                    case PromotionType.Seckill:
                        promotionFlodTypes.Add(PromotionFlodType.Seckill_PointsCash);
                        break;
                    case PromotionType.FullMoney:
                    case PromotionType.FullQuantity:
                        promotionFlodTypes.Add(PromotionFlodType.MoneyOff_PointsCash);
                        break;
                    case PromotionType.Group:
                        promotionFlodTypes.Add(PromotionFlodType.Group_PointsCash);
                        break;
                    case PromotionType.Medal:
                        promotionFlodTypes.Add(PromotionFlodType.Medal_PointsCash);
                        break;
                    case PromotionType.MemberPromotion:
                        promotionFlodTypes.Add(PromotionFlodType.Member_PointsCash);
                        break;
                    default:
                        break;
                }
            }
            return promotionFlodTypes.Distinct().ToList();
        }
    }
}
