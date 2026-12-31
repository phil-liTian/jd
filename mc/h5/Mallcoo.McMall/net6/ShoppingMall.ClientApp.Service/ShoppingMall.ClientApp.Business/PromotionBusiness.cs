using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.Rule;
using Mc.Park.DiscountService.ContractModel;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business.ProductPromotion;
using ShoppingMall.ClientApp.BusinessModel.Coupon;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.OpenEntity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Request;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Service;
using ShoppingMall.Web.Util;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Text;

namespace ShoppingMall.ClientApp.Business
{
    public class PromotionBusiness
    {
        #region GetInstance
        private static Lazy<PromotionBusiness> _instance = new Lazy<PromotionBusiness>(() => new PromotionBusiness());

        public static PromotionBusiness Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private PromotionBusiness() { }

        #endregion

        #region 券

        DiscountCouponRepository DiscountCouponRep
        {
            get { return RepositoryContainer.Resolve<DiscountCouponRepository>(); }
        }

        DiscountCouponReceiveRepository DiscountCouponReceiveRep
        {
            get { return RepositoryContainer.Resolve<DiscountCouponReceiveRepository>(); }
        }

        DiscountCouponUseInfoRepository DiscountCouponUseInfoRep
        {
            get { return RepositoryContainer.Resolve<DiscountCouponUseInfoRepository>(); }
        }
        DiscountCouponReceiveRecordRepository DiscountCouponReceiveRecordRep
        {
            get { return RepositoryContainer.Resolve<DiscountCouponReceiveRecordRepository>(); }
        }

        CouponRollbackTaskRepository CouponRollbackTaskRep
        {
            get { return RepositoryContainer.Resolve<CouponRollbackTaskRepository>(); }
        }
        /// <summary>
        /// 订单redis仓储
        /// </summary>
        OrderRepository_Redis rep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// shopShowConfig
        /// </summary>
        ShopShowConfigRepository showConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 券查询
        /// </summary>
        /// <returns></returns>
        public GetStandardRightsResponse GetCouponList(long mallID, long uid, string orderRecord, double needPayAmount, string discountName, string extend, bool isFold, bool calcIsIntellegent = true)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = discountName;
            //仅不可以叠加支持智选
            if (!isFold)
            {
                result.Data.IsIntellegent = true;
                result.Data.IntellegentType = 2;
            }
            try
            {
                var discountCouponList = GetDiscountCouponList(mallID, isFold) ?? new List<DiscountCoupon>();
                if (discountCouponList.Count == 0)
                {
                    result.Data.IsShow = false;
                    return result;
                }
                //筛选 我的券列表的数据
                List<GetMyCouponListModel> usableMyList = CouponPromotionService.GetInstance.GetMyCouponList(mallID, uid, discountCouponList);
                if (usableMyList.Count == 0)
                {
                    result.Data.IsShow = false;
                    return result;
                }
                ////优惠券过滤(若存在满减与优惠券叠加，则过滤不与满减活动叠加优惠券活动)
                //discountCouponList = FilterCouponList(discountCouponList, mallID, uid, extend);


                //筛选 优惠券配置列表
                var usableList = discountCouponList.Where(x => usableMyList.Exists(y => (y.RuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Mall) || (y.GroupRuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Group))).ToList();

                var limitTup = CouponPromotionService.GetInstance.VerifyLimit(mallID, uid, orderRecord, usableList, usableMyList);

                var ruleNoList = limitTup.Item1;
                if (ruleNoList.Count == 0)
                {
                    result.Data.IsShow = false;
                    result.Message = "无券使用";
                    return result;
                }
                usableList = limitTup.Item2;
                usableMyList = limitTup.Item3;
                ExtendIn extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend) ?? new ExtendIn();
                var priceTup = CouponPromotionService.GetInstance.VerifyPrice(mallID, extendInData, usableList, usableMyList);
                usableMyList = priceTup.Item2;
                var rulePriceDict = priceTup.Item1;

                var foldTuple = CouponPromotionService.GetInstance.FilterCouponList(usableList, mallID, extend);
                var foldCouponList = foldTuple.Item2;
                //存在满减与优惠券叠加时，不智选(不可叠加的时候判断叠加是否可以与满减叠加)
                if (!isFold && !foldTuple.Item1)
                {
                    result.Data.IsIntellegent = !CheckFoldWithMoneyOff(mallID, uid, DataDict.CouponFold.ToString(), extend);
                }

                if (foldCouponList.Count > 0 && foldCouponList.Count != usableList.Count)
                {
                    var foldList = usableMyList.Where(y => foldCouponList.Exists(x => (y.RuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Mall) || (y.GroupRuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Group))).ToList();
                    var vcodeList = foldList.Select(x => x.VCode).ToList();
                    var rightsList = GetRights(orderRecord, usableMyList, rulePriceDict.Where(x => vcodeList.Contains(x.Key)).ToDictionary(x => x.Key, x => x.Value));
                    rightsList.AddRange(GetRights(orderRecord, usableMyList, rulePriceDict.Where(x => !vcodeList.Contains(x.Key)).ToDictionary(x => x.Key, x => x.Value)));
                    result.Data.RightsList = rightsList;

                }
                else
                {
                    result.Data.RightsList = GetRights(orderRecord, usableMyList, rulePriceDict);
                }
                result.Data.RightsList = result.Data.RightsList ?? new List<RightsModel>();
                result.Data.IsShow = true;//展示
            }
            catch (Exception e)
            {
                result.Code = (int)Code.CodeEnum.Error;
                result.Data.IsShow = false;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
            }
            result.Data.SelectedMaxCount = 0;
            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无可用优惠券";

            //不可叠加的情况下，智选需要与满减的优惠做对比
            if (!isFold)
            {
                CalcIsInrtellegent(mallID, uid, needPayAmount, extend, calcIsIntellegent, result, DataDict.CouponNoFold);
            }

            return result;
        }

        /// <summary>
        /// 计算是否智选
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="needPayAmount"></param>
        /// <param name="extend"></param>
        /// <param name="calcIsIntellegent"></param>
        /// <param name="result"></param>
        /// <param name="discountType">当前优惠类型，取DataDict中优惠核销标识</param>
        private void CalcIsInrtellegent(long mallID, long uid, double needPayAmount, string extend, bool calcIsIntellegent, GetStandardRightsResponse result, int discountType)
        {
            if (!calcIsIntellegent || result.Data?.RightsList == null || result.Data.RightsList.Count == 0)
            {
                return;
            }
            if (!result.Data?.IsIntellegent ?? false)
            {
                return;
            }
            var maxDiscount = result.Data?.RightsList?.OrderByDescending(x => x.Amount).FirstOrDefault()?.Amount ?? 0;
            if (maxDiscount == 0)
            {
                return;
            }

            //计算优惠券
            if (discountType != DataDict.CouponNoFold)
            {
                var res = GetCouponList(mallID, uid, DataDict.CouponNoFold.ToString(), needPayAmount, "优惠券", extend, false, calcIsIntellegent = false);
                var counponAmount = res.Data?.RightsList?.OrderByDescending(x => x.Amount).FirstOrDefault()?.Amount ?? 0;
                if (counponAmount > maxDiscount)
                {
                    result.Data.IsIntellegent = false;
                    return;
                }
            }

            //计算满减
            if (discountType != DataDict.MoneyOff_FullMoney)
            {
                var res = GetMoneyOffDiscount(mallID, uid, DataDict.MoneyOff_FullMoney.ToString(), needPayAmount, "满减优惠", extend, calcIsIntellegent: false);
                var moneyOffAmount = res.Data?.RightsList?.FirstOrDefault()?.Amount ?? 0;
                if (moneyOffAmount > maxDiscount)
                {
                    result.Data.IsIntellegent = false;
                    return;
                }
            }
            //计算满件
            if (discountType != DataDict.MoneyOff_FullQuantity)
            {
                var res = GetQuantityOffDiscountList(mallID, uid, DataDict.MoneyOff_FullQuantity.ToString(), needPayAmount, "满件优惠", extend, calcIsIntellegent: false);
                var moneyOffAmount = res.Data?.RightsList?.FirstOrDefault()?.Amount ?? 0;
                if (moneyOffAmount > maxDiscount)
                {
                    result.Data.IsIntellegent = false;
                    return;
                }
            }
        }

        private bool CheckFoldWithMoneyOff(long mallID, long uid, string orderRecord, string extend)
        {
            var discountCouponList = GetDiscountCouponList(mallID, true) ?? new List<DiscountCoupon>();
            if (discountCouponList.Count == 0)
            {
                return false;
            }
            //筛选 我的券列表的数据
            var usableMyList = CouponPromotionService.GetInstance.GetMyCouponList(mallID, uid, discountCouponList);
            if (usableMyList.Count == 0)
            {
                return false;
            }


            //筛选 优惠券配置列表
            var usableList = discountCouponList.Where(x => usableMyList.Exists(y => (y.RuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Mall) || (y.GroupRuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Group))).ToList();
            var limitTup = CouponPromotionService.GetInstance.VerifyLimit(mallID, uid, orderRecord, usableList, usableMyList);

            var ruleNoList = limitTup.Item1;
            if (ruleNoList.Count == 0)
            {
                return false;
            }
            usableList = limitTup.Item2;
            usableMyList = limitTup.Item3;
            ExtendIn extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend) ?? new ExtendIn();
            var priceTup = CouponPromotionService.GetInstance.VerifyPrice(mallID, extendInData, usableList, usableMyList);
            usableMyList = priceTup.Item2;
            var rulePriceDict = priceTup.Item1;

            var foldTuple = CouponPromotionService.GetInstance.FilterCouponList(usableList, mallID, extend);
            var foldCouponList = foldTuple.Item2;
            //存在满减与优惠券叠加时，不智选
            return foldTuple.Item1;
        }


        private List<RightsModel> GetRights(string orderRecord, List<GetMyCouponListModel> usableMyList, Dictionary<string, double> rulePriceDict)
        {
            List<RightsModel> rights = new List<RightsModel>();
            foreach (var item in rulePriceDict)
            {
                var coupon = usableMyList.FirstOrDefault(x => x.VCode == item.Key);
                RightsModel m = new RightsModel();
                m.OrderRecord = orderRecord;
                m.RightsID = item.Key.ToString();
                m.RightsType = 0;
                m.RightsName = coupon.Name;
                m.Amount = Convert.ToInt32(item.Value * 100);
                rights.Add(m);
            }
            return rights.OrderByDescending(x => x.Amount).ToList();
        }

        /// <summary>
        /// 优惠券活动叠加
        /// </summary>
        /// <param name="discountCouponList"></param>
        /// <param name="mallID"></param>
        /// <param name="extend"></param>
        //private List<DiscountCoupon> FilterCouponList(List<DiscountCoupon> discountCouponList, long mallID, long uid, string extend)
        //{
        //    var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID) ?? new Entity.MallConfig();
        //    //若开启 满减与优惠券叠加则无法走优惠券叠加的模式
        //    if (!mallConfig.CouponAndMoneyOff)
        //    {
        //        return discountCouponList;
        //    }
        //    var moneyOffList = GetMoneyOff(mallID, MoneyOffType.FullMoney);
        //    moneyOffList.AddRange(GetMoneyOff(mallID, MoneyOffType.FullQuantity));
        //    foreach (var moneyOff in moneyOffList)
        //    {
        //        List<ExtendOut_MoneyOff> extendOut_MoneyOffItems = new List<ExtendOut_MoneyOff>();
        //        VerifyMoneyOffRule(mallID, extend, moneyOff, extendOut_MoneyOffItems);
        //        //存在满减有优惠情况，需要过滤不支持与优惠券叠加的活动
        //        if (extendOut_MoneyOffItems.Count > 0)
        //        {
        //            bool isShowMoneyOff = HandleShowMoneyOff(mallID, uid, extend);
        //            if (!isShowMoneyOff)
        //            {
        //                discountCouponList = discountCouponList.Where(x => x.CouponAndMoneyOff).ToList();
        //            }
        //            break;
        //        }
        //    }
        //    return discountCouponList;
        //}

        /// <summary>
        /// 券核销
        /// </summary>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduCouponList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend, bool isFold)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();

            try
            {
                if (string.IsNullOrEmpty(rightsID))
                {
                    result.Code = (int)Code.CodeEnum.Error;
                    result.Message = $"订单优惠项{orderRecord}为空";
                    return result;
                }
                //前端选择的券
                var useInfoList = new List<UseCoupon_Input>();
                var vcCodeList = rightsID.Split(',').ToList();
                vcCodeList.ForEach(x => useInfoList.Add(new UseCoupon_Input() { VCode = x }));

                //电商优惠券活动列表
                var discountCouponList = GetDiscountCouponList(mallID, isFold);
                //用户券列表 只取前200张 （待优化）
                var myCouponListRes = GetMyCouponListResult(mallID, uid, vcCodeList);

                //筛选 我的券列表的数据
                var usableMyList = myCouponListRes.Data.Where(x => useInfoList.Exists(y => y.VCode == x.VCode)).ToList();
                //筛选 优惠券配置列表
                var usableList = new List<DiscountCoupon>();
                foreach (var item in discountCouponList)
                {
                    GetMyCouponListModel _coupon = null;
                    if (item.CouponCategory == CouponCategoryEnum.Mall)
                    {
                        _coupon = usableMyList.FirstOrDefault(x => x.RuleNo == item.CouponCode);

                    }
                    else if (item.CouponCategory == CouponCategoryEnum.Group)
                    {
                        _coupon = usableMyList.FirstOrDefault(x => x.GroupRuleNo == item.CouponCode);
                    }

                    if (_coupon != null) usableList.Add(item);
                }
                //usableList = discountCouponList.Where(x => usableMyList.Exists(y => y.RuleNo == x.CouponCode)).ToList();
                if (usableMyList.Count != useInfoList.Count)
                {
                    result.Code = (int)Code.CodeEnum.Error;
                    result.Message = "券不存在";
                    return result;
                }

                Dictionary<string, int> ruleLimitDic = VerifyLimit(mallID, uid, orderRecord, ref usableList, ref usableMyList);
                if (ruleLimitDic.Count == 0)
                {
                    result.Code = (int)Code.CodeEnum.Error;
                    result.Message = "券不能使用";
                    return result;
                }
                Dictionary<string, double> rulePriceDic = VerifyPrice(mallID, uid, extend, usableList, ref usableMyList);

                #region 组织核销接口参数，包含相同商户的合并，否则拆开调用
                var usableMyListByShop = usableMyList.Where(x => x.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification).ToList();
                List<long>[] useShopIdsGroup = new List<long>[usableMyListByShop.Count];
                int groupi = 0;
                foreach (var item in usableMyListByShop)
                {
                    useShopIdsGroup[groupi] = item.JoinShopList.Select(x => x.ID).ToList();
                    groupi++;
                }

                List<long> _groupSids = new List<long>();
                List<long> _new = new List<long>();
                List<long> _curr = new List<long>();
                List<long> _join = new List<long>();

                for (int i = 0; i < useShopIdsGroup.Length; i++)
                {
                    _curr = useShopIdsGroup[i];
                    _join = _curr;
                    if (_curr.Exists(x => _groupSids.Exists(y => y == x)))
                        continue;
                    for (int j = i + 1; j < useShopIdsGroup.Length; j++)
                    {
                        var _next = useShopIdsGroup[j];
                        if (_next.Exists(x => _groupSids.Exists(y => y == x)))
                        {
                            _new = _curr;
                            continue;
                        }
                        //交集
                        _new = _curr.Intersect(_next).ToList();
                        if (_new.Count == 0)
                            _curr = _join;
                        else
                            _join = _new;
                    }
                    if (_new.Count > 0)
                        _groupSids.Add(_new[0]);
                    else
                        _groupSids.Add(_curr[0]);
                }
                #endregion

                #region 核销
                List<UseCoupon_Input> useCoupons_Input = new List<UseCoupon_Input>();
                Dictionary<long, List<UseCoupon_Input>> usableVCodeDic = new Dictionary<long, List<UseCoupon_Input>>();//key:mall|0,shop|sid
                List<string> tempVCodes = new List<string>();

                //比较券码是否全部都符合规则
                //商场核销
                var usableMyListByMall = usableMyList.Where(x => x.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification).ToList();
                usableMyListByMall.ForEach((item) =>
                {
                    useCoupons_Input.Add(new UseCoupon_Input() { VCode = item.VCode });
                    tempVCodes.Add(item.VCode);
                });
                usableVCodeDic.Add(0, useCoupons_Input);
                //商户核销
                for (int i = 0; i < _groupSids.Count; i++)
                {
                    useCoupons_Input = new List<UseCoupon_Input>();
                    usableMyListByShop.ForEach((item) =>
                    {
                        if (item.JoinShopList.Select(x => x.ID).Contains(_groupSids[i]))
                        {
                            useCoupons_Input.Add(new UseCoupon_Input() { VCode = item.VCode });
                            tempVCodes.Add(item.VCode);
                        }
                    });
                    usableVCodeDic.Add(_groupSids[i], useCoupons_Input);
                }
                if (useInfoList.Exists(x => !tempVCodes.Exists(y => y == x.VCode)))
                {
                    result.Code = (int)Code.CodeEnum.Error;
                    result.Message = "券不可用";
                    return result;
                }
                //计算券抵扣逻辑
                ExtendOut extendOut = GetCouponExtendOutResult(mallID, uid, extend, usableList, usableMyList, rulePriceDic);
                extendOut.ExtendOut_Coupons = FilterSurplusCoupon(extendOut.ExtendOut_Coupons, extend);

                List<string> vcodes = extendOut.ExtendOut_Coupons.Select(x => x.VCode).ToList();

                List<CouponInfo> couponInfoList = new List<CouponInfo>();
                List<long> shopIds = usableMyListByShop.Where(x => x.JoinShopList != null && x.JoinShopList.Count > 0).SelectMany(x => x.JoinShopList).Select(x => x.ID).Distinct().ToList();
                List<ShopShowConfig> shopShowConfigs = showConfigRep.GetShopList(mallID);
                foreach (var item in usableVCodeDic)
                {
                    if (item.Value?.Count == 0)
                        continue;
                    List<UseCoupon_Input> useCoupon_Inputs = item.Value.Where(x => vcodes.Contains(x.VCode)).ToList();
                    if (useCoupon_Inputs.Count == 0)
                    {
                        continue;
                    }
                    var couponPostResponse = UseMyCouponList(mallID, uid, useCoupon_Inputs, item.Key, businessID, shopShowConfigs);
                    if ((int)couponPostResponse.Code != 1)
                    {
                        result.Code = (int)Code.CodeEnum.Error;
                        result.Message = couponPostResponse.Message;
                        break;
                    }

                    item.Value.ForEach((v) =>
                    {
                        var myCouponInfo = usableMyList.FirstOrDefault(x => x.VCode == v.VCode);

                        var _coupon = usableList.FirstOrDefault(x => (x.CouponCode == myCouponInfo.RuleNo && x.CouponCategory == CouponCategoryEnum.Mall) || (x.CouponCode == myCouponInfo.GroupRuleNo && x.CouponCategory == CouponCategoryEnum.Group));
                        if (_coupon != null)
                        {
                            couponInfoList.Add(new CouponInfo
                            {
                                CouponCode = _coupon.CouponCategory == CouponCategoryEnum.Group ? myCouponInfo.GroupRuleNo : myCouponInfo.RuleNo,
                                PICMID = myCouponInfo.PICMID,
                                VCode = myCouponInfo.VCode,
                                ShopID = item.Key,
                                Type = (int)myCouponInfo.Type,
                                UseCouponCode = myCouponInfo.RuleNo
                            });
                        }

                    });
                }

                var useRecord = new Entity.Coupon.DiscountCouponUseRecord();
                useRecord.MallID = mallID;
                useRecord.OrderTradeNo = businessID;
                useRecord.UID = uid;
                useRecord.OrderRecord = orderRecord;
                useRecord.CouponList = couponInfoList;
                InsertCouponUseRecord(useRecord);
                #endregion

                if (result.Code == 1)
                {
                    if (extendOut != null)
                        result.Data.ExtendFields = JsonConvert.SerializeObject(extendOut);
                }
                else
                {
                    var couponRollbackTask = CouponRollbackTaskRep.Get(x => x.MallID == mallID && x.UID == uid && x.OrderTradNo == businessID);
                    if (couponRollbackTask == null)
                    {
                        couponRollbackTask = new Entity.Task.CouponRollbackTask();
                        couponRollbackTask.MallID = mallID;
                        couponRollbackTask.OrderTradNo = businessID;
                        couponRollbackTask.UID = uid;
                        CouponRollbackTaskRep.Insert(couponRollbackTask);
                    }
                }
                result.Data.IsSuc = result.Code == 1;//必填 核销结果
                result.Data.RightsID = businessID;//必填 核销编号（回滚需要）
                result.Data.Msg = result.Message;//非必填 错误信息
            }
            catch (Exception ex)
            {
                result.Code = (int)Code.CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 券回滚
        /// </summary>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackCouponList(long mallID, string rightsID, long uid, string orderRecord)
        {
            RollbackStandardRightsResponse result = new();
            result.Data = new RollbackRightsModel();

            try
            {
                var couponUseRecord = GetCouponUseRecord(mallID, uid, rightsID, orderRecord);
                if (couponUseRecord == null)
                {
                    result.Code = (int)Code.CodeEnum.Error;
                    result.Message = "券使用记录不存在";
                    return result;
                }

                var couponInfoList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                couponUseRecord.CouponList.ForEach(x => couponInfoList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
                {
                    MallID = mallID,
                    VCode = x.VCode,
                    CancelDesc = "业务流程失败撤销"
                }));
                var couponPostResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifiSync(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
                {
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                    ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                    ChangePeopleID = uid,
                    ChangePeople = "电商",
                    CouponInfoList = couponInfoList,
                });
                if (couponPostResponse.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    result.Code = (int)Code.CodeEnum.Error;
                    result.Message = couponPostResponse.Message;
                    return result;
                }
                DeleteCouponUseRecord(couponUseRecord.ID);

                result.Data.IsSuc = result.Code == 1;//必填 核销结果
                result.Data.RightsID = rightsID;//必填 核销编号
                result.Data.Msg = result.Message;//非必填 错误信息
            }
            catch (Exception ex)
            {
                result.Code = (int)Code.CodeEnum.Error;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 验证上限
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, int> VerifyLimit(long mallID, long uid, string orderRecord, ref List<DiscountCoupon> usableList, ref List<GetMyCouponListModel> usableMyList)
        {
            //<券编号,使用上限,券种类>
            List<Tuple<string, int, CouponCategoryEnum>> tuple = new List<Tuple<string, int, CouponCategoryEnum>>();

            List<GetMyCouponListModel> newMyCouponListModel = new List<GetMyCouponListModel>();
            foreach (var item in usableList)
            {
                //查询券使用记录数
                var couponUseCount = CountCouponUsed(mallID, uid, orderRecord, item.CouponCode);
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
            usableList = usableList.Where(x => couponCodes.Contains(x.CouponCode)).ToList();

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
            usableMyList = newMyCouponListModel;
            return tuple.ToDictionary(x => x.Item1, t => t.Item2);
        }

        /// <summary>
        /// 验证金额
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, double> VerifyPrice(long mallID, long uid, string extend, List<DiscountCoupon> usableList, ref List<GetMyCouponListModel> usableMyList)
        {
            //<券编号,<商品金额（商户核销）>>
            Dictionary<string, double> rulePriceDic = new Dictionary<string, double>();

            List<GetMyCouponListModel> newMyCouponListModel = new List<GetMyCouponListModel>();
            ExtendIn extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);

            #region 过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);

            //计算满减之后的金额(满减与优惠叠加，先算满减)
            FilterMoneyOff(mallID, extend, extendInData.ExtendIn_Items);

            //优惠券支持公共商品库商品 2021-07-19
            var itemsData = extendInData.ExtendIn_Items.Where(o => !seckillPropertyValueIds.Contains(o.PropertyValueIds)).ToList();
            #endregion
            foreach (var item in usableList)
            {
                GetMyCouponListModel curMyCoupon = usableMyList.FirstOrDefault(x =>
                (x.RuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Mall)
                || (x.GroupRuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Group));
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
                        rulePriceDic.Add(item.CouponCode, 1);
                        continue;
                    }
                    if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice >= curMyCoupon.Deductible.Value)
                    {
                        rulePriceDic.Add(item.CouponCode, 1);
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
                        rulePriceDic.Add(item.CouponCode, price);
                        continue;
                    }
                    if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice >= curMyCoupon.Deductible.Value)
                    {
                        rulePriceDic.Add(item.CouponCode, price);
                        continue;
                    }
                }
                rulePriceDic.Add(item.CouponCode, -1);//未达到条件
            }
            //筛选 2.各类型券条件限制（满减，核销商户）
            foreach (var item in rulePriceDic)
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
            usableMyList = newMyCouponListModel;
            return rulePriceDic;
        }


        /// <summary>
        /// 获取券核销 扩展结果
        /// </summary>
        /// <returns></returns>
        public ExtendOut GetCouponExtendOutResult(long mallID, long uid, string extend, List<DiscountCoupon> usableList, List<GetMyCouponListModel> usableMyList, Dictionary<string, double> rulePriceDic)
        {
            ExtendOut extendOut = new ExtendOut();
            extendOut.ExtendOut_Coupons = new List<ExtendOut_Coupons>();

            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            #region 过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);
            //去除公共商品库限制
            var itemsData = extendInData.ExtendIn_Items.Where(o => !seckillPropertyValueIds.Contains(o.PropertyValueIds)).ToList();
            #endregion
            foreach (var item in usableMyList)
            {
                var _couopn = usableList.FirstOrDefault(x => (x.CouponCode == item.RuleNo && x.CouponCategory == CouponCategoryEnum.Mall)
                || (x.CouponCode == item.GroupRuleNo && x.CouponCategory == CouponCategoryEnum.Group));
                if (_couopn == null)
                {
                    continue;
                }
                var extendOut_Coupons = new ExtendOut_Coupons
                {
                    CouponID = item.CouponID,
                    RuleNo = item.RuleNo,
                    VCode = item.VCode,
                    CouponType = (int)item.Type,
                    VerificationType = (CouponVerificationType)(int)item.Verification,
                    GroupRuleNo = item.GroupRuleNo,
                    CouponCategory = (int)_couopn.CouponCategory
                };
                if (item.Type == Mc.CouponCenter.Enum.CardVoucherType.Vouchers)
                {
                    extendOut_Coupons.Amount = (decimal)Math.Round(item.ReduceMoney.Value, 2);
                }
                else if (item.Type == Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon)
                {
                    var price = rulePriceDic.ContainsKey(item.RuleNo) ? rulePriceDic[item.RuleNo] : rulePriceDic[item.GroupRuleNo];
                    //extendOut_Coupons.Amount = (decimal)Math.Round(price * (1 - item.DiscountAmount.Value / 10), 2);
                    extendOut_Coupons.Amount = Convert.ToDecimal(price);
                    extendOut_Coupons.Discount = 1 - (decimal)item.DiscountAmount.Value / 10;
                }
                if (item.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                {
                    extendOut_Coupons.ShopIDList = itemsData.Select(y => y.ShopID).Distinct().ToList();
                    extendOut_Coupons.PropertyValueIdList = itemsData.Select(y => y.PropertyValueIds).ToList();
                }
                else if (item.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                {
                    var items = itemsData.Where(k => item.JoinShopList.Select(y => y.ID).Contains(k.ShopID));
                    extendOut_Coupons.ShopIDList = items.Select(y => y.ShopID).Distinct().ToList();
                    extendOut_Coupons.PropertyValueIdList = items.Select(y => y.PropertyValueIds).ToList();
                }
                if (_couopn.SupportProduct)
                {
                    extendOut_Coupons.ShopIDList = itemsData.Where(x => extendOut_Coupons.PropertyValueIdList.Contains(x.PropertyValueIds)).Select(t => t.ShopID).Distinct().ToList();
                    extendOut_Coupons.PropertyValueIdList = _couopn.SkuList.Where(x => extendOut_Coupons.PropertyValueIdList.Contains(x.PropertyValueIds)).Select(x => x.PropertyValueIds).ToList();
                }
                extendOut.ExtendOut_Coupons.Add(extendOut_Coupons);
            }
            return extendOut;
        }

        /// <summary>
        /// 获取券核销 扩展结果
        /// </summary>
        /// <returns></returns>
        public ExtendOut GetCouponExtendOutResult(long mallID, long uid, List<string> vcodes, string extend)
        {
            var discountCouponList = GetDiscountCouponList(mallID);
            var myCouponListRes = GetMyCouponListResult(mallID, uid, vcodes ?? new List<string>());
            if (myCouponListRes?.Data == null)
                return null;
            //筛选 我的券列表的数据
            var usableMyList = myCouponListRes.Data.Where(x => vcodes.Contains(x.VCode)).ToList();
            //筛选 优惠券配置列表
            var usableList = discountCouponList
                .Where(x => usableMyList
                .Exists(y => (y.RuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Mall)
                || (x.CouponCode == y.GroupRuleNo && x.CouponCategory == CouponCategoryEnum.Group)))
                .ToList();

            Dictionary<string, double> rulePriceDic = VerifyPrice(mallID, uid, extend, usableList, ref usableMyList);
            ExtendOut extendOut = GetCouponExtendOutResult(mallID, uid, extend, usableList, usableMyList, rulePriceDic);
            return extendOut;
        }

        /// <summary>
        /// 券中心-我的券列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public APIResponse<List<GetMyCouponListModel>> GetMyCouponListResult(long mallID, long uid, List<string> vcodeList)
        {
            return CouponPromotionService.GetInstance.GetMyCouponListResult(mallID, uid, vcodeList);
        }

        /// <summary>
        /// 券中心 券核销
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="useCoupons_Input"></param>
        /// <param name="shopID"></param>
        /// <param name="businessID"></param>
        /// <returns></returns>
        private static APIResponse<UseCouponModel> UseMyCouponList(long mallID, long uid, List<UseCoupon_Input> useCoupons_Input, long shopID, string businessID = "", List<ShopShowConfig> shopShowConfigs = null)
        {
            string mallName = shopShowConfigs?.FirstOrDefault(x => x.MallID == mallID)?.MallName ?? "";
            var useCouponParam = new UseCouponParam()
            {
                MallID = mallID,
                MallName = string.IsNullOrEmpty(mallName) ? mallID.ToString() : mallName,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web,
                IsAllSuccess = true,
                OperatorID = uid,
                OperatorName = "电商",//核销商场名称
                UseInfoList = useCoupons_Input,
                TradeSerialNo = businessID,
                OrderNo = businessID,
            };
            if (shopID > 0)
            {
                string shopName = shopShowConfigs?.FirstOrDefault(x => x.ShopID == shopID)?.ShopName ?? "";
                useCouponParam.UseShopID = shopID;
                useCouponParam.UseShopName = string.IsNullOrEmpty(shopName) ? shopID.ToString() : shopName;
            }
            APIResponse<UseCouponModel> couponPostResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.UseSync(useCouponParam);
            return couponPostResponse;
        }

        /// <summary>
        /// 优惠券列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isFold">true|支持叠加，false|不支持</param>
        /// <returns></returns>
        public List<DiscountCoupon> GetDiscountCouponList(long mid, bool isFold)
        {
            var list = DiscountCouponRep.GetList(x => x.MallID == mid && x.DiscountCouponStatus == Enum.DiscountCouponStatus.Online && x.IsFold == isFold);
            return list;
        }
        /// <summary>
        /// 优惠券列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isFold">true|支持叠加，false|不支持</param>
        /// <returns></returns>
        public List<DiscountCoupon> GetDiscountCouponList(long mid, List<string> couponCodeList, bool isFold)
        {
            var list = DiscountCouponRep.GetList(x => x.MallID == mid && (couponCodeList.Contains(x.CouponCode) && x.DiscountCouponStatus == Enum.DiscountCouponStatus.Online && x.IsFold == isFold));
            return list;
        }

        /// <summary>
        /// 优惠券列表
        /// </summary>
        /// <returns></returns>
        public List<DiscountCoupon> GetDiscountCouponList(long mid)
        {
            var list = DiscountCouponRep.GetList(x => x.MallID == mid && x.DiscountCouponStatus == Enum.DiscountCouponStatus.Online);
            return list;
        }

        /// <summary>
        /// 查询券使用记录
        /// </summary>
        /// <returns></returns>
        public DiscountCouponUseRecord GetCouponUseRecord(long mallID, long uid, string orderTradeNo, string orderRecord)
        {
            var entity = DiscountCouponUseInfoRep.Get(x => x.MallID == mallID && x.UID == uid && x.OrderTradeNo == orderTradeNo && x.OrderRecord == orderRecord);
            return entity;
        }


        /// <summary>
        /// 我的优惠券使用记录
        /// </summary>
        /// <returns></returns>
        public int CountCouponUsed(long mid, long uid, string orderRecord, string couponCode)
        {
            var list = DiscountCouponUseInfoRep.GetList(x => x.MallID == mid && x.UID == uid && x.OrderRecord == orderRecord);
            var count = list.Where(x => x.CouponList != null).SelectMany(x => x.CouponList).Count(y => y.CouponCode == couponCode);
            return count;
        }


        public void InsertCouponUseRecord(DiscountCouponUseRecord model)
        {
            DiscountCouponUseInfoRep.Insert(model, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 删除使用记录
        /// </summary>
        /// <returns></returns>
        public void DeleteCouponUseRecord(DiscountCouponUseRecord model)
        {
            DiscountCouponUseInfoRep.DeleteOne(x => x.MallID == model.MallID && x.OrderTradeNo == model.OrderTradeNo, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 删除使用记录
        /// </summary>
        /// <returns></returns>
        public void DeleteCouponUseRecord(long id)
        {
            DiscountCouponUseInfoRep.DeleteOne(x => x.ID == id, writeConcern: WriteConcern.Acknowledged);
        }


        /// <summary>
        /// 获取商场下所有可以领取的券关联的商户ID集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> GetCouponByShopId(long mallID)
        {
            var list = new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>();
            #region 领取券的条件是：活动已经上线 并且确认投放
            var DiscountCouponList = DiscountCouponRep.GetList(o => o.MallID == mallID && o.DiscountCouponStatus == Enum.DiscountCouponStatus.Online);
            var ids = DiscountCouponList.Select(o => o.ID).ToList();
            var DiscountCouponReceive = DiscountCouponReceiveRep.GetList(o => o.MallID == mallID && o.ReceiveStatus == Enum.DiscountCouponReceiveStatus.Available && ids.Contains(o.DiscountCouponID));
            #endregion
            var cvrSearchList = DiscountCouponReceive.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In
            {
                PutInID = o.BussID,
                CVRID = o.CouponID
            }).ToList();
            if (cvrSearchList != null && cvrSearchList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList(new GetCouponRuleListParam { GetCouponRuleInList = cvrSearchList });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var item in couponResponse.Data.GetCouponRuleOutList)
                    {
                        CouponVerificationType type = 0;
                        switch (item.Verification)
                        {
                            case Mc.CouponCenter.Enum.VerificationType.None:
                            case Mc.CouponCenter.Enum.VerificationType.NotVerification:
                                type = 0;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.MallVerification:
                                type = CouponVerificationType.MallVerification;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.ShopVerification:
                                type = CouponVerificationType.ShopVerification;
                                break;
                            default:
                                type = 0;
                                break;
                        }
                        if (type == 0)
                        {
                            continue;
                        }
                        var coupon = DiscountCouponList.FirstOrDefault(x => x.CouponID == item.ID);
                        list.Add(new Tuple<CouponVerificationType, List<long>, List<long>, List<string>>(type
                            , item.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            , coupon.SupportProduct ? coupon.SkuList.Select(x => x.ProductID).Distinct().ToList() : new List<long>()
                            , coupon.SupportProduct ? coupon.SkuList.Select(x => x.PropertyValueIds).ToList() : new List<string>()
                            ));
                    }
                }

            }

            return list;
        }

        /// <summary>
        /// 用户领券
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool UserReceiveCoupon(long userId, long mallId, long id, int platform = 1, string openID = "")
        {
            var dicountCoupon = DiscountCouponRep.Get(o => o.MallID == mallId && o.ID == id);
            var diccountCouponRecevive = DiscountCouponReceiveRep.Get(o => o.MallID == mallId && o.DiscountCouponID == id);
            if (dicountCoupon == null || diccountCouponRecevive == null)
            {
                throw new Exception("参数有误");
            }
            if (dicountCoupon.DiscountCouponStatus != DiscountCouponStatus.Online)
            {
                throw new Exception("活动已下线");
            }
            #region 并发锁
            bool locked = rep_Redis.LockeTake(userId, "UserReceiveCoupon");
            if (!locked)
            {
                throw new Exception("正在领取，请勿重复操作");
            }
            #endregion
            var responseModel = GetCouponByApi(mallId, new List<long> { diccountCouponRecevive.BussID });
            if (responseModel.Code != 1 || responseModel.Data == null || responseModel.Data.Count == 0)
            {
                rep_Redis.LockRelease(userId, "UserReceiveCoupon");
                throw new Exception("获取券信息失败");
            }
            if (responseModel.Data[0].PutStoreOverCount == 0)
            {
                rep_Redis.LockRelease(userId, "UserReceiveCoupon");
                throw new Exception("抱歉,券已被领光");
            }
            long count = 0;
            var recordReveiceList = DiscountCouponReceiveRecordRep.GetList(o => o.MallID == mallId && o.UID == userId && o.PICMID == diccountCouponRecevive.BussID);
            if (recordReveiceList != null)
            {
                var nowDate = DateTime.Now;
                var dailyPerGetLimitCount = recordReveiceList.Where(o => o.CreateTime.Year == nowDate.Year && o.CreateTime.Month == nowDate.Month && o.CreateTime.Day == nowDate.Day).Count();
                var receiveDailyPerGetLimitCount = diccountCouponRecevive.ReceiveLimitList.FirstOrDefault(o => o.ReceiveLimitType == DiscountCouponReceiveLimitType.DailyPerGetLimit).Quantity ?? 0;
                if (dailyPerGetLimitCount >= receiveDailyPerGetLimitCount)
                {
                    rep_Redis.LockRelease(userId, "UserReceiveCoupon");
                    throw new Exception("已领取，不可重复再领");
                }
                var receivePerGetLimitCount = diccountCouponRecevive.ReceiveLimitList.FirstOrDefault(o => o.ReceiveLimitType == DiscountCouponReceiveLimitType.PerGetLimit).Quantity;
                if (recordReveiceList.Count >= receivePerGetLimitCount)
                {
                    rep_Redis.LockRelease(userId, "UserReceiveCoupon");
                    throw new Exception("已领取，不可重复再领");
                }
                count = receiveDailyPerGetLimitCount - dailyPerGetLimitCount;
            }

            var userList = new List<SendCoupon_UserInfo>();
            //for (int i = 0; i < count; i++)
            //{
            //    userList.Add(new SendCoupon_UserInfo
            //    {
            //        PICMID = diccountCouponRecevive.BussID,
            //        TraceID = Guid.NewGuid().ToString(),
            //        UserID = userId,
            //        UserRefID = openID
            //    });
            //}
            userList.Add(new SendCoupon_UserInfo
            {
                PICMID = diccountCouponRecevive.BussID,
                TraceID = Guid.NewGuid().ToString(),
                UserID = userId,
                UserRefID = openID
            });
            var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCouponSync(new SendCouponParam
            {
                IsAllSuccess = false,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ShoppingMall,
                ChangePlatform = platform == 1 ? Mc.CouponCenter.Enum.CouponChangePlatformV2.MiniWeixin : Mc.CouponCenter.Enum.CouponChangePlatformV2.None,
                MallID = mallId,
                ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                UserList = userList
            });

            if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                var recordList = new List<DiscountCouponReceiveRecord>();
                string msg = "";
                foreach (var item in couponResponse.Data)
                {
                    if (item.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var m = new DiscountCouponReceiveRecord
                        {
                            CreateTime = DateTime.Now,
                            MallID = mallId,
                            PICMID = diccountCouponRecevive.BussID,
                            UID = userId,
                            VCode = item.VCode
                        };
                        recordList.Add(m);
                    }
                    else if (!string.IsNullOrWhiteSpace(item.CodeMsg))
                    {
                        msg += item.CodeMsg + ";";
                    }
                }
                if (recordList.Count > 0)
                {
                    //保存领券记录
                    DiscountCouponReceiveRecordRep.InsertBatch(recordList);
                }
                else
                {
                    rep_Redis.LockRelease(userId, "UserReceiveCoupon");
                    throw new Exception("领取失败:" + msg);
                }
                //解除并发锁
                rep_Redis.LockRelease(userId, "UserReceiveCoupon");
                return true;
            }
            else
            {
                //解除并发锁
                rep_Redis.LockRelease(userId, "UserReceiveCoupon");
                throw new Exception(couponResponse.Message);
            }
        }

        /// <summary>
        /// 获取用户领券列表
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mallID"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<GetReceiveCouponResponse> GetReceiveCouponList(long userId, long mallID, List<long> shopIds, List<long> productIds)
        {
            var result = new List<GetReceiveCouponResponse>();
            //去除公共商品库限制
            //shopIds = shopIds.Where(o => o != RepositoryConfig.VirtulShopID).ToList();

            #region 领取券的条件是：活动已经上线 并且确认投放
            var discountCouponList = DiscountCouponRep.GetList(o => o.MallID == mallID && o.DiscountCouponStatus == Enum.DiscountCouponStatus.Online);
            if (discountCouponList == null || discountCouponList.Count == 0)
            {
                return result;
            }
            var ids = discountCouponList.Select(o => o.ID).ToList();
            var discountCouponReceive = DiscountCouponReceiveRep.GetList(o => o.MallID == mallID && o.ReceiveStatus == Enum.DiscountCouponReceiveStatus.Available && ids.Contains(o.DiscountCouponID));
            if (discountCouponReceive == null || discountCouponReceive.Count == 0)
            {
                return result;
            }
            #endregion

            #region 获取领取记录
            var putInIds = discountCouponReceive.Select(x => x.BussID).ToList();
            var responseModel = GetCouponByApi(mallID, putInIds);
            #endregion

            if (responseModel.Code != 1)
            {
                throw new Exception(responseModel.Message);
            }

            result = GetCouponTemple(mallID, userId, responseModel.Data, discountCouponList, discountCouponReceive, shopIds, productIds);

            return result.OrderBy(x => x.NonStock).ThenBy(f => f.IsReceived).ToList();
        }

        /// <summary>
        /// 判断券是否已领用
        /// </summary>
        /// <param name="recordList"></param>
        /// <param name="perGetLimit">人均领取上限</param>
        /// <param name="dailyPerGetLimit">每日领取上限</param>
        /// <param name="PICMID"></param>
        /// <returns></returns>
        private bool CheckCouponReveived(List<DiscountCouponReceiveRecord> recordList, long perGetLimit, long dailyPerGetLimit, long PICMID)
        {
            if (recordList == null || recordList.Count == 0)
            {
                return false;
            }
            if (dailyPerGetLimit == 0 && perGetLimit == 0)
            {
                return false;
            }

            var count_perGetLimit = recordList.Where(o => o.PICMID == PICMID).Count();

            if (count_perGetLimit >= perGetLimit)
            {
                return true;
            }
            var today = DateTime.Now;
            var count = recordList.Where(o => o.CreateTime.Year == today.Year && o.CreateTime.Month == today.Month && o.CreateTime.Day == today.Day && o.PICMID == PICMID).Count();
            if (count >= dailyPerGetLimit)
            {
                return true;
            }
            return false;

        }


        /// <summary>
        /// 券计算逻辑，过滤多余不需要核销的券
        /// </summary>
        private List<ExtendOut_Coupons> FilterSurplusCoupon(List<ExtendOut_Coupons> extendOut_Coupons, string extend)
        {
            if (extendOut_Coupons == null || extendOut_Coupons.Count == 0)
            {
                return new List<ExtendOut_Coupons>();
            }
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            if (extendInData.ExtendIn_Items == null || extendInData.ExtendIn_Items.Count == 0)
            {
                return new List<ExtendOut_Coupons>();
            }
            List<ExtendIn_Items> products = extendInData.ExtendIn_Items;
            //优先使用商户券 再优先使用折扣券
            List<ExtendOut_Coupons> itemList = new List<ExtendOut_Coupons>();
            itemList.AddRange(extendOut_Coupons.Where(x => x.VerificationType == CouponVerificationType.ShopVerification && x.CouponType == (long)CouponType.DiscountCoupon));
            itemList.AddRange(extendOut_Coupons.Where(x => x.VerificationType == CouponVerificationType.ShopVerification && x.CouponType == (long)CouponType.Vouchers));
            itemList.AddRange(extendOut_Coupons.Where(x => x.VerificationType == CouponVerificationType.MallVerification && x.CouponType == (long)CouponType.DiscountCoupon));
            itemList.AddRange(extendOut_Coupons.Where(x => x.VerificationType == CouponVerificationType.MallVerification && x.CouponType == (long)CouponType.Vouchers));
            //商户优惠金额
            var dicShopForDicount = new Dictionary<long, decimal>();
            //已使用的券投放Id
            var usedDiscountCoupon = new List<long>();
            var dicCoupon = new Dictionary<string, decimal>();
            var dicSku = (from a in extendInData.ExtendIn_Items
                          group a by a.PropertyValueIds into gp
                          select new
                          {
                              skuId = gp.Key,
                              price = gp.Sum(x => x.Price * x.BuyCount)
                          }).ToDictionary(x => x.skuId);
            var discountSku = new Dictionary<string, decimal>();
            foreach (var discount in itemList)
            {
                var discount_Amount = discount.Amount;
                if (!dicCoupon.ContainsKey(discount.VCode))
                {
                    dicCoupon.Add(discount.VCode, 0);
                }

                foreach (var skuId in discount.PropertyValueIdList)
                {
                    if (!dicSku.ContainsKey(skuId)) { continue; }
                    if (!discountSku.ContainsKey(skuId)) { discountSku.Add(skuId, 0); }
                    //该张优惠券已经抵扣完 直接执行下张优惠券(只针对代金券)
                    if (discount_Amount == 0 && discount.CouponType == (int)CouponType.Vouchers)
                    {
                        break;
                    }
                    decimal remaindPrice = dicSku[skuId].price - discountSku[skuId];
                    if (remaindPrice == 0)
                    {
                        continue;
                    }
                    //本次优惠的金额
                    decimal discountPrice = 0;
                    //代金券
                    if (discount.CouponType == (int)CouponType.Vouchers)
                    {
                        //本次优惠的金额
                        discountPrice = remaindPrice - discount_Amount < 0 ? remaindPrice : discount_Amount;
                        discount_Amount -= discountPrice;
                    }
                    //折扣券
                    else if (discount.CouponType == (int)CouponType.DiscountCoupon)
                    {
                        decimal couponPrice = (decimal)Math.Round(dicSku[skuId].price * discount.Discount, 2);
                        discountPrice = remaindPrice - couponPrice < 0 ? remaindPrice : couponPrice;
                        discount_Amount -= discountPrice;
                    }

                    if (discountPrice > 0)
                    {
                        dicCoupon[discount.VCode] += discountPrice;
                    }
                    discountSku[skuId] += discountPrice;
                    //添加使用的券投放id
                    usedDiscountCoupon.Add(discount.CouponID);
                }
            }
            itemList = itemList.Where(x => usedDiscountCoupon.Contains(x.CouponID)).ToList();

            return itemList.ToList();
        }

        #endregion

        #region 满减/满折

        MoneyOffRepository MoneyOffRep
        {
            get { return RepositoryContainer.Resolve<MoneyOffRepository>(); }
        }

        private MoneyOffBudgetRepository moneyOffBudgetRep => RepositoryContainer.Resolve<MoneyOffBudgetRepository>();
        /// <summary>
        /// 满减优惠查询 满减
        /// </summary>
        /// <returns></returns>
        public GetStandardRightsResponse GetMoneyOffDiscount(long mallID, long uid, string orderRecord, double needPayAmount, string discountName, string extend, bool calcIsIntellegent = true)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.ShowType = 0;
            result.Data.RuleName = discountName;
            //若开启 满减与优惠券叠加则无法走优惠券叠加的模式
            bool isShowMoneyOff = HandleShowMoneyOff(mallID, uid, extend);
            if (isShowMoneyOff)
            {
                return result;
            }
            try
            {

                MoneyOffType moneyOffType = MoneyOffType.FullMoney;
                Dictionary<MoneyOffType, decimal> rulePriceDic = GetMoneyOffPrice(mallID, extend, moneyOffType);

                if (rulePriceDic.ContainsKey(moneyOffType) && rulePriceDic[moneyOffType] > 0)
                {

                    RightsModel m = new RightsModel();
                    m.OrderRecord = orderRecord;
                    m.RightsID = Guid.NewGuid().ToString("N");
                    m.RightsType = 0;
                    m.RightsName = "满额立减";
                    m.Amount = (int)Math.Round(rulePriceDic[MoneyOffType.FullMoney] * 100);
                    result.Data.RightsList.Add(m);
                    result.Data.IsIntellegent = true; //
                    result.Data.IntellegentType = 2;
                    result.Data.IsShow = true;//展示
                }
            }
            catch (Exception e)
            {
                result.Code = (int)Code.CodeEnum.Error;
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
            }
            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = "满减优惠";

            //智选需要与满减和优惠券的优惠做对比(傻傻傻)
            CalcIsInrtellegent(mallID, uid, needPayAmount, extend, calcIsIntellegent, result, DataDict.MoneyOff_FullMoney);
            return result;
        }

        private Dictionary<MoneyOffType, decimal> GetMoneyOffPrice(long mallID, string extend, MoneyOffType moneyOffType)
        {
            var rulePriceDic = new Dictionary<MoneyOffType, decimal>();
            var moneyOffs = GetMoneyOff(mallID, moneyOffType);
            if (moneyOffs.Count == 0)
            {
                return rulePriceDic;
            }
            rulePriceDic.Add(moneyOffType, 0);
            foreach (var moneyOff in moneyOffs)
            {
                var _rulePriceDict = VerifyMoneyOffRule(mallID, extend, moneyOff);
                if (!_rulePriceDict.ContainsKey(moneyOffType)) { continue; }
                rulePriceDic[moneyOffType] += _rulePriceDict[moneyOffType];
            }
            return rulePriceDic;
        }

        /// <summary>
        /// 判断是否展示自动计算满减优惠（优惠计算时）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public bool HandleShowMoneyOff(long mallID, long uid, string extend, List<string> vcodes)
        {
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID) ?? new Entity.MallConfig();
            if (!mallConfig.CouponAndMoneyOff)
            {
                return false;
            }

            var myCouponListRes = GetMyCouponListResult(mallID, uid, vcodes);
            if (myCouponListRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return false;
            }
            //开启满减与优惠叠加时，用户无可用券，则自动满减优惠
            if (myCouponListRes.Data != null && myCouponListRes.Data.Count == 0)
            {
                return true;
            }

            var couponCodes = myCouponListRes.Data.Select(x => x.RuleNo).ToList();
            couponCodes.AddRange(myCouponListRes.Data.Where(x => x.GroupRuleNo != null).Select(x => x.GroupRuleNo).ToList());
            couponCodes = couponCodes.Distinct().ToList();
            var discountCouponList = GetDiscountCouponList(mallID, couponCodes, false);
            discountCouponList.AddRange(GetDiscountCouponList(mallID, couponCodes, true));
            //开启满减优惠券叠加时，无券活动时,自动计算
            if (discountCouponList.Count == 0) { return true; }

            //筛选 我的券列表的数据
            List<GetMyCouponListModel> usableMyList = myCouponListRes.Data.Where(x => discountCouponList.Exists(y => (x.RuleNo == y.CouponCode && y.CouponCategory == CouponCategoryEnum.Mall) || (x.GroupRuleNo == y.CouponCode && y.CouponCategory == CouponCategoryEnum.Group))).ToList();

            //开启满减与优惠叠加时，无可用券，则自动满减优惠
            if (usableMyList.Count == 0)
            {
                return true;
            }
            //筛选 优惠券配置列表
            List<DiscountCoupon> usableList = discountCouponList.Where(x => myCouponListRes.Data.Exists(y => (y.RuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Mall) || (y.GroupRuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Group))).ToList();
            List<string> couponCodeList = new List<string>();
            foreach (var item in usableList)
            {
                //查询券使用记录数
                var couponUseCount = CountCouponUsed(mallID, uid, (item.IsFold ? DataDict.CouponFold : DataDict.CouponNoFold).ToString(), item.CouponCode);
                var perUsedLimit = item.JoinLimitList.FirstOrDefault(x => x.JoinLimitType == Enum.DiscountCouponJoinLimitType.PerUsedLimit);
                var orderUsedLimit = item.JoinLimitList.FirstOrDefault(x => x.JoinLimitType == Enum.DiscountCouponJoinLimitType.OrderUsedLimit);
                //可以使用上限值
                int limit = (int)(perUsedLimit.Quantity - couponUseCount <= orderUsedLimit.Quantity ? perUsedLimit.Quantity - couponUseCount : orderUsedLimit.Quantity);
                //是否超出人均使用上限
                if (couponUseCount >= perUsedLimit.Quantity)
                {
                    continue;
                }
                couponCodeList.Add(item.CouponCode);
            }
            usableList = usableList.Where(x => couponCodeList.Contains(x.CouponCode)).ToList();

            //开启满减与优惠叠加时，无可用券，则自动满减优惠
            if (usableList.Count == 0)
            {
                return true;
            }
            ExtendIn extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);


            //过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);

            //优惠券支持公共商品库商品 2021-07-19
            var itemsData = extendInData.ExtendIn_Items.Where(o => !seckillPropertyValueIds.Contains(o.PropertyValueIds)).ToList();
            //开启满减与优惠叠加时，全部支持与满减叠加券活动，则自动满减优惠
            if (usableList.All(x => !x.CouponAndMoneyOff))
            {
                return false;
            }
            if (vcodes.Count > 0 && usableList.Exists(x => !x.CouponAndMoneyOff))
            {
                return false;
            }
            else if (vcodes.Count > 0 && usableList.All(x => x.CouponAndMoneyOff))
            {
                return true;
            }

            foreach (var item in usableList)
            {
                if (!item.CouponAndMoneyOff)
                {
                    continue;
                }
                //如果有选择券，但是存在不可与满减叠加的则不自动计算
                if (vcodes.Count > 0 && !item.CouponAndMoneyOff)
                {
                    return false;
                }
                GetMyCouponListModel curMyCoupon = usableMyList.FirstOrDefault(x =>
                (x.RuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Mall)
                || (x.GroupRuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Group));
                if (curMyCoupon == null) { continue; }
                var _itemData = itemsData;
                if (item.SupportProduct)
                {
                    var skuIds = item.SkuList.Select(x => x.PropertyValueIds).ToList();
                    _itemData = itemsData.Where(x => skuIds.Contains(x.PropertyValueIds)).ToList();
                }
                var totalPrice = (double)_itemData.Sum(x => x.Amount);
                if (totalPrice == 0)
                {
                    continue;
                }
                //代金券 筛选达到满减
                if (curMyCoupon.Type == Mc.CouponCenter.Enum.CardVoucherType.Vouchers)
                {
                    if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                    {
                        //不满条件
                        if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                        {
                            continue;
                        }
                        return true;
                    }
                    else if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        var useShopIds = curMyCoupon.JoinShopList.Select(y => y.ID).ToList();
                        if (_itemData.Count(x => useShopIds.Contains(x.ShopID)) > 0)
                        {
                            totalPrice = (double)_itemData.Where(x => useShopIds.Contains(x.ShopID)).Sum(x => x.Amount);
                            //不满条件
                            if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                            {
                                continue;
                            }
                            return true;
                        }

                    }

                }
                //折扣券 筛选（商户核销，满足条件）
                else if (curMyCoupon.Type == Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon)
                {
                    if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                    {
                        //不满条件
                        if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                        {

                            continue;
                        }
                        return true;
                    }
                    else if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        var useShopIds = curMyCoupon.JoinShopList.Select(y => y.ID).ToList();
                        if (_itemData.Count(x => useShopIds.Contains(x.ShopID)) > 0)
                        {
                            totalPrice = (double)_itemData.Where(x => useShopIds.Contains(x.ShopID)).Sum(x => x.Amount);
                            //不满条件
                            if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                            {
                                continue;
                            }
                            return true;
                        }
                    }
                }

            }
            return false;
        }



        /// <summary>
        /// 判断是否展示自动计算满减优惠(主要是组件是否展示)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public bool HandleShowMoneyOff(long mallID, long uid, string extend, Entity.MallConfig mallConfig = null)
        {
            if (mallConfig == null)
            {
                mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID) ?? new Entity.MallConfig();
            }
            //没有开启不展示自动计算的满减优惠
            if (!mallConfig.CouponAndMoneyOff)
            {
                return false;
            }
            var discountCouponList = GetDiscountCouponList(mallID, false);
            discountCouponList.AddRange(GetDiscountCouponList(mallID, true));

            //开启满减优惠券叠加时，无券活动，展示自动计算的满减优惠
            if (discountCouponList.Count == 0) { return true; }


            var myCouponListRes = GetMyCouponListResult(mallID, uid, new List<string>());

            //开启满减优惠券叠加时，无券或接口没有查到，展示自动计算的满减优惠
            if (myCouponListRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return false;
            }
            //当前用户无券的情况下，自动计算满减优惠
            if (myCouponListRes.Data != null && myCouponListRes.Data.Count == 0)
            {
                return true;
            }
            //筛选 我的券列表的数据
            List<GetMyCouponListModel> usableMyList = myCouponListRes.Data.Where(x => discountCouponList.Exists(y => (x.RuleNo == y.CouponCode && y.CouponCategory == CouponCategoryEnum.Mall) || (x.GroupRuleNo == y.CouponCode && y.CouponCategory == CouponCategoryEnum.Group))).ToList();

            //开启满减优惠券叠加时，无可用券，展示自动计算的满减优惠
            if (usableMyList.Count == 0)
            {
                return true;
            }
            //筛选 优惠券配置列表
            var usableList = discountCouponList.Where(x => myCouponListRes.Data.Exists(y => (y.RuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Mall) || (y.GroupRuleNo == x.CouponCode && x.CouponCategory == CouponCategoryEnum.Group))).ToList();
            List<string> couponCodeList = new List<string>();

            foreach (var item in usableList)
            {
                //查询券使用记录数
                var couponUseCount = CountCouponUsed(mallID, uid, (item.IsFold ? DataDict.CouponFold : DataDict.CouponNoFold).ToString(), item.CouponCode);
                var perUsedLimit = item.JoinLimitList.FirstOrDefault(x => x.JoinLimitType == Enum.DiscountCouponJoinLimitType.PerUsedLimit);
                var orderUsedLimit = item.JoinLimitList.FirstOrDefault(x => x.JoinLimitType == Enum.DiscountCouponJoinLimitType.OrderUsedLimit);
                //可以使用上限值
                int limit = (int)(perUsedLimit.Quantity - couponUseCount <= orderUsedLimit.Quantity ? perUsedLimit.Quantity - couponUseCount : orderUsedLimit.Quantity);
                //是否超出人均使用上限
                if (couponUseCount >= perUsedLimit.Quantity)
                {
                    continue;
                }
                couponCodeList.Add(item.CouponCode);
            }
            usableList = usableList.Where(x => couponCodeList.Contains(x.CouponCode)).ToList();
            //开启满减优惠券叠加时，无可用券，展示自动计算的满减优惠
            if (usableList.Count == 0)
            {
                return true;
            }
            ExtendIn extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);

            //过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);

            //优惠券支持公共商品库商品 2021-07-19
            var itemsData = extendInData.ExtendIn_Items.Where(o => !seckillPropertyValueIds.Contains(o.PropertyValueIds)).ToList();


            foreach (var item in usableList)
            {
                if (!item.CouponAndMoneyOff)
                {
                    continue;
                }
                GetMyCouponListModel curMyCoupon = usableMyList.FirstOrDefault(x =>
                (x.RuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Mall)
                || (x.GroupRuleNo == item.CouponCode && item.CouponCategory == CouponCategoryEnum.Group));
                if (curMyCoupon == null) { continue; }
                var _itemData = itemsData;
                if (item.SupportProduct)
                {
                    var skuIds = item.SkuList.Select(x => x.PropertyValueIds).ToList();
                    _itemData = itemsData.Where(x => skuIds.Contains(x.PropertyValueIds)).ToList();
                }
                var totalPrice = (double)_itemData.Sum(x => x.Amount);
                if (totalPrice == 0)
                {
                    continue;
                }
                //代金券 筛选达到满减
                if (curMyCoupon.Type == Mc.CouponCenter.Enum.CardVoucherType.Vouchers)
                {
                    if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                    {
                        //不满条件
                        if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                        {
                            continue;
                        }
                        return true;
                    }
                    else if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        var useShopIds = curMyCoupon.JoinShopList.Select(y => y.ID).ToList();
                        if (_itemData.Count(x => useShopIds.Contains(x.ShopID)) > 0)
                        {
                            totalPrice = (double)_itemData.Where(x => useShopIds.Contains(x.ShopID)).Sum(x => x.Amount);
                            //不满条件
                            if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                            {
                                continue;
                            }
                            return true;
                        }

                    }

                }
                //折扣券 筛选（商户核销，满足条件）
                else if (curMyCoupon.Type == Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon)
                {
                    if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                    {
                        //不满条件
                        if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                        {
                            continue;
                        }
                        return true;
                    }
                    else if (curMyCoupon.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        var useShopIds = curMyCoupon.JoinShopList.Select(y => y.ID).ToList();
                        if (_itemData.Count(x => useShopIds.Contains(x.ShopID)) > 0)
                        {
                            totalPrice = (double)_itemData.Where(x => useShopIds.Contains(x.ShopID)).Sum(x => x.Amount);
                            //不满条件
                            if (curMyCoupon.Deductible.HasValue && totalPrice > 0 && totalPrice < curMyCoupon.Deductible.Value)
                            {
                                continue;
                            }
                            return true;
                        }
                    }
                }

            }



            return false;
        }

        /// <summary>
        /// 满减优惠查询 满件
        /// </summary>
        /// <returns></returns>
        public GetStandardRightsResponse GetQuantityOffDiscountList(long mallID, long uid, string orderRecord, double needPayAmount, string discountName, string extend, bool calcIsIntellegent = true)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.ShowType = 0;
            result.Data.RuleName = discountName;
            //若开启 满减与优惠券叠加则无法走优惠券叠加的模式
            bool isShowMoneyOff = HandleShowMoneyOff(mallID, uid, extend);
            if (isShowMoneyOff)
            {
                return result;
            }
            try
            {
                var moneyOffType = MoneyOffType.FullQuantity;
                Dictionary<MoneyOffType, decimal> rulePriceDic = GetMoneyOffPrice(mallID, extend, moneyOffType);
                if (rulePriceDic.ContainsKey(moneyOffType) && rulePriceDic[moneyOffType] > 0)
                {
                    RightsModel m = new RightsModel();
                    m.OrderRecord = orderRecord;
                    m.RightsID = Guid.NewGuid().ToString("N");
                    m.RightsType = 0;
                    m.RightsName = "满件立减";
                    m.Amount = (int)Math.Round(rulePriceDic[MoneyOffType.FullQuantity] * 100);
                    result.Data.RightsList.Add(m);
                    result.Data.IsIntellegent = true; //哪有优惠大则默认选中哪个
                    result.Data.IntellegentType = 2;
                    result.Data.IsShow = true;//展示
                }
            }
            catch (Exception e)
            {
                result.Code = (int)Code.CodeEnum.Error;
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
            }
            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = "满件优惠";

            //智选需要与满件和优惠券的优惠做对比(傻傻傻)
            CalcIsInrtellegent(mallID, uid, needPayAmount, extend, calcIsIntellegent, result, DataDict.MoneyOff_FullQuantity);
            return result;
        }

        /// <summary>
        /// 满减核销
        /// </summary>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduMoneyOffDiscountList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();
            //无需核销直接返回成功，该方法必须保留
            result.Code = 1;
            //若开启 满减与优惠券叠加则无法走优惠券叠加的模式
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            if (extendInData.CouponAndMoneyOff)
            {
                return result;
            }
            //构造数据
            ExtendOut extendOut = new ExtendOut();
            List<ExtendOut_MoneyOff> extendOut_MoneyOffItems = new List<ExtendOut_MoneyOff>();
            var moneyOffs = GetMoneyOff(mallID, MoneyOffType.FullMoney);
            foreach (var moneyOff in moneyOffs)
            {
                VerifyMoneyOffRule(mallID, extend, moneyOff, extendOut_MoneyOffItems);
            }
            extendOut.ExtendOut_MoneyOffItems = extendOut_MoneyOffItems;
            result.Data.ExtendFields = JsonConvert.SerializeObject(extendOut);
            result.Data.IsSuc = true;
            return result;
        }

        /// <summary>
        /// 满减核销 满件
        /// </summary>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduQuantityOffDiscountList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();
            //无需核销直接返回成功，该方法必须保留
            result.Code = 1;
            //若开启 满减与优惠券叠加则无法走优惠券叠加的模式
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            if (extendInData.CouponAndMoneyOff)
            {
                return result;
            }
            //构造数据
            ExtendOut extendOut = new ExtendOut();
            List<ExtendOut_MoneyOff> extendOut_MoneyOffItems = new List<ExtendOut_MoneyOff>();
            var moneyOffs = GetMoneyOff(mallID, MoneyOffType.FullQuantity);
            foreach (var moneyOff in moneyOffs)
            {
                VerifyMoneyOffRule(mallID, extend, moneyOff, extendOut_MoneyOffItems);
            }
            extendOut.ExtendOut_MoneyOffItems = extendOut_MoneyOffItems;
            result.Data.ExtendFields = JsonConvert.SerializeObject(extendOut);
            result.Data.IsSuc = true;
            return result;
        }

        /// <summary>
        /// 满减回滚
        /// </summary>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackMoneyOffDiscountList(long mallID, string businessID, long uid, string orderRecord)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            //无需回滚直接返回成功，该方法必须保留
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 满减回滚 满件
        /// </summary>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackQuantityOffDiscountList(long mallID, string businessID, long uid, string orderRecord)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            //无需回滚直接返回成功，该方法必须保留
            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 查询满减配置
        /// </summary>
        /// <returns></returns>
        public List<MoneyOff> GetMoneyOffList(long mid)
        {
            var now = DateTime.Now;
            var list = MoneyOffRep.GetList(x => x.MallID == mid && x.BeginTime <= now && x.EndTime > now && x.IsOnline);
            return list;
        }

        /// <summary>
        /// 查询满减配置
        /// </summary>
        /// <returns></returns>
        public List<MoneyOff> GetMoneyOff(long mid, MoneyOffType type)
        {
            var now = DateTime.Now;
            return MoneyOffRep.GetList(x => x.MallID == mid && x.BeginTime <= now && x.EndTime > now && x.IsOnline && x.MoneyOffType == type);
        }

        public Dictionary<MoneyOffType, decimal> VerifyMoneyOffRule(long mallID, string extend, MoneyOff moneyOff, List<ExtendOut_MoneyOff> extendOut_MoneyOffItems = null)
        {
            //<券编号,<商品金额（商户核销）>>
            Dictionary<MoneyOffType, decimal> rulePriceDic = new Dictionary<MoneyOffType, decimal>();
            decimal discount = 0;

            if (moneyOff == null)
            {
                return rulePriceDic;
            }

            //构造数据
            if (extendOut_MoneyOffItems == null)
            {
                extendOut_MoneyOffItems = new List<ExtendOut_MoneyOff>();
            }

            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            #region 过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);
            var itemsDataAll = extendInData.ExtendIn_Items.Where(o => !seckillPropertyValueIds.Contains(o.PropertyValueIds)).ToList();
            var itemsData = itemsDataAll.Where(o => o.ShopID != RepositoryConfig.VirtulShopID).ToList();
            #endregion
            var moneyBudgetList = moneyOffBudgetRep.GetList(mallID, moneyOff.ID);


            #region 满减
            if (moneyOff.MoneyOffType == MoneyOffType.FullMoney)
            {
                foreach (var item in moneyOff.MoneyOffDiscountList)
                {

                    Dictionary<long, List<string>> shopSkuDict = new Dictionary<long, List<string>>();
                    ExtendOut_MoneyOff extendOut_MoneyOff = new ExtendOut_MoneyOff();
                    extendOut_MoneyOff.MoneyOffID = moneyOff.ID;
                    extendOut_MoneyOff.MoneyOffType = (int)moneyOff.MoneyOffType;
                    List<long> shopIds = new List<long>();
                    List<string> propertyValueIds = new List<string>();
                    DiscountRule discountRule = null;

                    decimal itemDiscount = 0;
                    decimal totalPrice = 0;
                    bool isApplyProduct = false;
                    //全部商户
                    if (item.JoinType == MoneyOffJoinType.AllShop)
                    {

                        totalPrice = itemsData.Sum(x => x.Price * x.BuyCount);
                        propertyValueIds.AddRange(itemsData.Select(x => x.PropertyValueIds));
                        shopSkuDict = itemsData.GroupBy(x => x.ShopID).ToDictionary(x => x.Key, x => x.Select(t => t.PropertyValueIds).ToList());
                        shopIds.AddRange(itemsData.Select(x => x.ShopID));

                    }
                    else if (item.JoinType == MoneyOffJoinType.PartShop)
                    {
                        var useShopIds = item.Items.Select(x => x.ShopId).ToList();
                        var items = itemsData.Where(x => useShopIds.Contains(x.ShopID)).ToList();
                        if (items.Count == 0)
                            continue;
                        totalPrice = items.Sum(x => x.Price * x.BuyCount);
                        propertyValueIds.AddRange(items.Select(x => x.PropertyValueIds));
                        shopSkuDict = items.GroupBy(x => x.ShopID).ToDictionary(x => x.Key, x => x.Select(t => t.PropertyValueIds).ToList());
                        shopIds.AddRange(items.Select(x => x.ShopID));
                    }
                    else if (item.JoinType == MoneyOffJoinType.ApplyProduct)
                    {
                        isApplyProduct = true;
                        var useShopIds = item.Items.Select(x => x.ShopId).ToList();
                        propertyValueIds = item.Items.Select(x => x.PropertyValueIds).ToList();
                        var items = itemsDataAll.Where(x => propertyValueIds.Contains(x.PropertyValueIds)).ToList();
                        if (items.Count == 0)
                            continue;
                        shopSkuDict = items.GroupBy(x => x.ShopID).ToDictionary(x => x.Key, x => x.Select(t => t.PropertyValueIds).ToList());
                        totalPrice = items.Sum(x => x.Price * x.BuyCount);
                        shopIds.AddRange(items.Select(x => x.ShopID));
                    }
                    shopIds = shopIds.Distinct().ToList();
                    var tup = CheckBudget(moneyOff, moneyBudgetList, item.UniqueCode, isApplyProduct ? itemsDataAll : itemsData, shopIds);
                    itemsData = tup.Item1;
                    var budgetList = tup.Item2;
                    //获取满减优惠
                    if (!item.IsCrossShop && item.JoinMode != MoneyOffJoinMode.Product)
                    {
                        foreach (var shopId in shopIds)
                        {
                            totalPrice = itemsData.Where(x => x.ShopID == shopId).Sum(x => x.Price * x.BuyCount);
                            propertyValueIds = itemsData.Where(x => x.ShopID == shopId).Select(t => t.PropertyValueIds).ToList();
                            discount += GetExtendOutMoneyOffForFull(moneyOff, item, totalPrice, new List<long> { shopId }, propertyValueIds, budgetList, itemsData, extendOut_MoneyOffItems);
                        }
                    }
                    else
                    {
                        discount += GetExtendOutMoneyOffForFull(moneyOff, item, totalPrice, shopIds, propertyValueIds, budgetList, itemsData, extendOut_MoneyOffItems);
                    }
                }
            }
            #endregion

            #region 满件
            else if (moneyOff.MoneyOffType == MoneyOffType.FullQuantity)
            {
                int count = 0;
                foreach (var item in moneyOff.MoneyOffDiscountList)
                {

                    Dictionary<long, List<string>> shopSkuDict = new Dictionary<long, List<string>>();
                    ExtendOut_MoneyOff extendOut_MoneyOff = new ExtendOut_MoneyOff();
                    extendOut_MoneyOff.MoneyOffID = moneyOff.ID;
                    extendOut_MoneyOff.MoneyOffType = (int)moneyOff.MoneyOffType;
                    List<long> shopIds = new List<long>();
                    List<string> propertyValueIds = new List<string>();
                    DiscountRule discountRule = null;

                    decimal itemDiscount = 0;
                    decimal totalPrice = 0;
                    bool isApplyProduct = false;
                    //全部商户
                    if (item.JoinType == MoneyOffJoinType.AllShop)
                    {
                        totalPrice = itemsData.Sum(x => x.Price * x.BuyCount);
                        count = itemsData.Sum(x => x.BuyCount);
                        propertyValueIds.AddRange(itemsData.Select(x => x.PropertyValueIds));
                        shopSkuDict = itemsData.GroupBy(x => x.ShopID).ToDictionary(x => x.Key, x => x.Select(t => t.PropertyValueIds).ToList());
                        shopIds.AddRange(itemsData.Select(x => x.ShopID));
                    }
                    else if (item.JoinType == MoneyOffJoinType.PartShop)
                    {
                        var useShopIds = item.Items.Select(x => x.ShopId).ToList();
                        var items = itemsData.Where(x => useShopIds.Contains(x.ShopID)).ToList();
                        if (items.Count == 0)
                            continue;
                        totalPrice = items.Sum(x => x.Price * x.BuyCount);
                        count = items.Sum(x => x.BuyCount);
                        shopIds.AddRange(items.Select(x => x.ShopID));
                        propertyValueIds.AddRange(items.Select(x => x.PropertyValueIds));
                        shopSkuDict = items.GroupBy(x => x.ShopID).ToDictionary(x => x.Key, x => x.Select(t => t.PropertyValueIds).ToList());
                    }
                    else if (item.JoinType == MoneyOffJoinType.ApplyProduct)
                    {
                        isApplyProduct = true;
                        var useShopIds = item.Items.Select(x => x.ShopId).ToList();
                        propertyValueIds = item.Items.Select(x => x.PropertyValueIds).ToList();
                        var items = itemsDataAll.Where(x => propertyValueIds.Contains(x.PropertyValueIds)).ToList();
                        if (items.Count == 0)
                            continue;
                        totalPrice = items.Sum(x => x.Price * x.BuyCount);
                        count = items.Sum(x => x.BuyCount);
                        shopIds.AddRange(items.Select(x => x.ShopID));
                        propertyValueIds.AddRange(items.Select(x => x.PropertyValueIds));
                        shopSkuDict = items.GroupBy(x => x.ShopID).ToDictionary(x => x.Key, x => x.Select(t => t.PropertyValueIds).ToList());
                    }
                    shopIds = shopIds.Distinct().ToList();
                    var tup = CheckBudget(moneyOff, moneyBudgetList, item.UniqueCode, isApplyProduct ? itemsDataAll : itemsData, shopIds);
                    itemsData = tup.Item1;
                    var budgetList = tup.Item2;

                    if (!item.IsCrossShop && item.JoinMode != MoneyOffJoinMode.Product)
                    {
                        foreach (var shopId in shopIds)
                        {
                            count = itemsData.Where(x => x.ShopID == shopId).Sum(x => x.BuyCount);
                            totalPrice = itemsData.Where(x => x.ShopID == shopId).Sum(x => x.Price * x.BuyCount);
                            propertyValueIds = itemsData.Where(x => x.ShopID == shopId).Select(t => t.PropertyValueIds).ToList();
                            discount += GetExtendOutMoneyOffForQty(moneyOff, item, totalPrice, new List<long> { shopId }, propertyValueIds, count, budgetList, itemsData, itemsDataAll, extendOut_MoneyOffItems);
                        }
                    }
                    else
                    {
                        discount += GetExtendOutMoneyOffForQty(moneyOff, item, totalPrice, shopIds, propertyValueIds, count, budgetList, itemsData, itemsDataAll, extendOut_MoneyOffItems);
                    }
                }
            }
            #endregion
            rulePriceDic.Add(moneyOff.MoneyOffType, discount);
            //总预算涉及到多个优惠规则时扣减时分摊
            ShareBudget(extendOut_MoneyOffItems, moneyOff);
            return rulePriceDic;
        }

        /// <summary>
        /// 满减活动 满减优惠计算
        /// </summary>
        /// <param name="moneyOff"></param>
        /// <param name="item"></param>
        /// <param name="totalPrice"></param>
        /// <param name="shopIds"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="count"></param>
        /// <param name="budgetList"></param>
        /// <param name="itemsData"></param>
        /// <param name="itemsDataAll"></param>
        /// <param name="extendOut_MoneyOffItems"></param>
        /// <returns></returns>
        private decimal GetExtendOutMoneyOffForQty(MoneyOff moneyOff, MoneyOffDiscount item, decimal totalPrice, List<long> shopIds, List<string> propertyValueIds, int count, List<ExtendOut_MoneyOffBudget> budgetList, List<ExtendIn_Items> itemsData, List<ExtendIn_Items> itemsDataAll, List<ExtendOut_MoneyOff> extendOut_MoneyOffItems)
        {

            decimal discount = 0;
            decimal itemDiscount = 0;
            DiscountRule discountRule = null;
            ExtendOut_MoneyOff extendOut_MoneyOff = new ExtendOut_MoneyOff();
            DiscountRule[] discountRuleList = new DiscountRule[item.DiscountRuleList.Count];
            item.DiscountRuleList.CopyTo(discountRuleList);
            List<DiscountRule> discountRules = discountRuleList.ToList();
            //阶梯满减
            if (item.DiscountRuleType == DiscountRuleType.DiscountAmount)
            {
                discountRules.Reverse();//大到小
                foreach (var itemRule in discountRules)
                {
                    if (count >= (int)itemRule.SatisfyAmount)
                    {
                        itemDiscount = itemRule.DiscountType == DiscountType.DiscountAmount ? itemRule.Discount : Math.Floor((1 - itemRule.Discount) * totalPrice * 100) / 100;
                        discountRule = itemRule;
                        break;//满足条件后跳出
                    }

                }
            }
            //循环满减
            else if (item.DiscountRuleType == DiscountRuleType.DiscountRate)
            {
                var itemRule = item.DiscountRuleList[0];
                if (count >= itemRule.SatisfyAmount)
                {
                    var times = (int)(count / itemRule.SatisfyAmount);
                    itemDiscount = itemRule.Discount * times;///满件的循环满减只有金额
                    //订单优惠大于单笔订单最高可优惠金额 时 取最高可优惠金额
                    if (itemRule.DiscountType == DiscountType.DiscountAmount && itemRule.LimitAmount.HasValue && itemDiscount > itemRule.LimitAmount)
                    {
                        itemDiscount = itemRule.LimitAmount.Value;
                    }
                    discountRule = itemRule;
                }
            }
            if (itemDiscount > 0)
            {

                //开启预算
                if (moneyOff.OpenBudget)
                {
                    List<ExtendOut_MoneyOff> extendOut_MoneyOffs = GetExtendOutByBudget(moneyOff, shopIds, propertyValueIds, itemDiscount, budgetList, discountRule, item, itemsData);
                    discount += extendOut_MoneyOffs?.Sum(x => x.Amount) ?? 0;
                    extendOut_MoneyOffItems.AddRange(extendOut_MoneyOffs);
                    return discount;
                }
                //防止优惠金额大于商品实付金额
                var productAmount = itemsDataAll.Where(x => propertyValueIds.Contains(x.PropertyValueIds)).Sum(x => x.BuyCount * x.Price);
                if (productAmount < itemDiscount)
                {
                    itemDiscount = productAmount;
                }
                discount += itemDiscount;
                extendOut_MoneyOff.ShopIDList = shopIds;
                extendOut_MoneyOff.PropertyValueIdList = propertyValueIds;
                extendOut_MoneyOff.Amount = itemDiscount;
                ExtendOut_MoneyOff_DiscountRule extend_discountRule = new ExtendOut_MoneyOff_DiscountRule();
                extend_discountRule.DiscountRuleType = (int)item.DiscountRuleType;
                extend_discountRule.DiscountType = (int)discountRule.DiscountType;
                extend_discountRule.SatisfyAmount = discountRule.SatisfyAmount;
                extend_discountRule.Discount = discountRule.Discount;
                extend_discountRule.UniqueCode = item.UniqueCode;
                extendOut_MoneyOff.DiscountRule = JsonConvert.SerializeObject(extend_discountRule);
                extendOut_MoneyOff.BudgetList = new List<ExtendOut_MoneyOffBudget>();
                extendOut_MoneyOff.MoneyOffID = moneyOff.ID;
                extendOut_MoneyOff.MoneyOffType = (int)moneyOff.MoneyOffType;
                extendOut_MoneyOffItems.Add(extendOut_MoneyOff);
            }
            return discount;
        }

        /// <summary>
        /// 满减活动 满额优惠计算
        /// </summary>
        /// <param name="moneyOff"></param>
        /// <param name="item"></param>
        /// <param name="totalPrice"></param>
        /// <param name="shopIds"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="budgetList"></param>
        /// <param name="itemsData"></param>
        /// <param name="extendOut_MoneyOffItems"></param>
        /// <returns></returns>
        private decimal GetExtendOutMoneyOffForFull(MoneyOff moneyOff, MoneyOffDiscount item, decimal totalPrice, List<long> shopIds, List<string> propertyValueIds, List<ExtendOut_MoneyOffBudget> budgetList, List<ExtendIn_Items> itemsData, List<ExtendOut_MoneyOff> extendOut_MoneyOffItems)
        {
            decimal discount = 0;
            decimal itemDiscount = 0;
            DiscountRule discountRule = null;
            ExtendOut_MoneyOff extendOut_MoneyOff = new ExtendOut_MoneyOff();
            DiscountRule[] discountRuleList = new DiscountRule[item.DiscountRuleList.Count];
            item.DiscountRuleList.CopyTo(discountRuleList);
            List<DiscountRule> discountRules = discountRuleList.ToList();
            //阶梯满减
            if (item.DiscountRuleType == DiscountRuleType.DiscountAmount)
            {
                discountRules.Reverse();//大到小
                foreach (var itemRule in discountRules)
                {
                    if (totalPrice >= itemRule.SatisfyAmount)
                    {
                        itemDiscount = itemRule.DiscountType == DiscountType.DiscountAmount ? itemRule.Discount : Math.Floor((1 - itemRule.Discount) * 100 * totalPrice) / 100;
                        discountRule = itemRule;
                        break;//满足条件后跳出
                    }
                }
            }
            //循环满减
            else if (item.DiscountRuleType == DiscountRuleType.DiscountRate)
            {
                var itemRule = item.DiscountRuleList[0];
                if (totalPrice >= itemRule.SatisfyAmount)
                {
                    int times = (int)(totalPrice / itemRule.SatisfyAmount);
                    itemDiscount = itemRule.DiscountType == DiscountType.DiscountAmount ? itemRule.Discount * times : Math.Floor(((1 - itemRule.Discount) * 100 * times)) / 100;
                    //订单优惠大于单笔订单最高可优惠金额 时 取最高可优惠金额
                    if (itemRule.DiscountType == DiscountType.DiscountAmount && itemRule.LimitAmount.HasValue && itemDiscount > itemRule.LimitAmount)
                    {
                        itemDiscount = itemRule.LimitAmount.Value;
                    }
                    discountRule = itemRule;
                }
            }
            if (itemDiscount > 0)
            {
                //开启预算
                if (moneyOff.OpenBudget)
                {
                    List<ExtendOut_MoneyOff> extendOut_MoneyOffs = GetExtendOutByBudget(moneyOff, shopIds, propertyValueIds, itemDiscount, budgetList, discountRule, item, itemsData);
                    extendOut_MoneyOffItems.AddRange(extendOut_MoneyOffs);
                    discount += extendOut_MoneyOffs?.Sum(x => x.Amount) ?? 0;
                    return discount;
                }
                discount += itemDiscount;
                extendOut_MoneyOff.ShopIDList = shopIds;
                extendOut_MoneyOff.PropertyValueIdList = propertyValueIds;
                extendOut_MoneyOff.Amount = itemDiscount;
                ExtendOut_MoneyOff_DiscountRule extend_discountRule = new ExtendOut_MoneyOff_DiscountRule();
                extend_discountRule.DiscountRuleType = (int)item.DiscountRuleType;
                extend_discountRule.DiscountType = (int)discountRule.DiscountType;
                extend_discountRule.SatisfyAmount = discountRule.SatisfyAmount;
                extend_discountRule.Discount = discountRule.Discount;
                extend_discountRule.UniqueCode = item.UniqueCode;
                extendOut_MoneyOff.DiscountRule = JsonConvert.SerializeObject(extend_discountRule);
                extendOut_MoneyOff.BudgetList = new List<ExtendOut_MoneyOffBudget>();
                extendOut_MoneyOff.MoneyOffID = moneyOff.ID;
                extendOut_MoneyOff.MoneyOffType = (int)moneyOff.MoneyOffType;
                extendOut_MoneyOffItems.Add(extendOut_MoneyOff);
            }
            return discount;
        }

        /// <summary>
        /// 总预算涉及到多个优惠规则时扣减时分摊
        /// </summary>
        /// <param name="extendOut_MoneyOffItems"></param>
        /// <param name="moneyOff"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void ShareBudget(List<ExtendOut_MoneyOff> extendOut_MoneyOffItems, MoneyOff moneyOff)
        {
            if (extendOut_MoneyOffItems == null || extendOut_MoneyOffItems.Count == 0 || !moneyOff.OpenBudget)
            {
                return;
            }
            var _extendOut_MoneyOffItems = extendOut_MoneyOffItems.Where(x => x.BudgetList == null || x.BudgetList.Count == 0 && x.MoneyOffID == moneyOff.ID).OrderBy(x => x.Amount).ToList();
            if (_extendOut_MoneyOffItems.Count == 0)
            {
                return;
            }
            var budgetAmount = _extendOut_MoneyOffItems.Sum(x => x.Amount);
            var _budgetAmount = Convert.ToInt64(budgetAmount * 100);
            if (_budgetAmount <= moneyOff.RemainBudget)
            {
                return;
            }
            var index = 1;
            var remainBudget = moneyOff.RemainBudget;
            foreach (var item in _extendOut_MoneyOffItems)
            {
                if (index == _extendOut_MoneyOffItems.Count)
                {
                    item.Amount = Convert.ToDecimal(remainBudget * 1.0 / 100);
                    continue;
                }
                decimal amount = Math.Floor(item.Amount * (Convert.ToDecimal(moneyOff.RemainBudget)) / budgetAmount) / 100;
                remainBudget -= Convert.ToInt64(amount * 100);
                item.Amount = amount;
                index++;
            }
        }

        /// <summary>
        /// 使用但商戶预算与活动总预算的分开
        /// </summary>
        /// <param name="shopIds"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="itemDiscount"></param>
        /// <param name="budgetList"></param>
        /// <param name="discountRule"></param>
        /// <param name="item"></param>
        /// <param name="itemsData"></param>
        /// <returns></returns>
        private List<ExtendOut_MoneyOff> GetExtendOutByBudget(MoneyOff moneyOff, List<long> shopIds, List<string> propertyValueIds, decimal itemDiscount, List<ExtendOut_MoneyOffBudget> budgetList, DiscountRule discountRule, MoneyOffDiscount item, List<ExtendIn_Items> itemsData)
        {
            List<ExtendOut_MoneyOff> extendOut_MoneyOffs = new List<ExtendOut_MoneyOff>();

            var totalAmount = itemsData.Where(x => shopIds.Contains(x.ShopID)).Sum(x => x.BuyCount * x.Price);
            if (totalAmount <= 0)
            {
                return extendOut_MoneyOffs;
            }
            var _shopMoneyOffBudgets_shopIds = budgetList.Select(x => x.ShopID).ToList();
            var shopAmount = itemsData.Where(x => _shopMoneyOffBudgets_shopIds.Contains(x.ShopID)).Sum(x => x.BuyCount * x.Price);
            //向下取整保留两位
            var shopPrmotion = Math.Floor(shopAmount * itemDiscount * 100 / totalAmount) / 100;
            var skuIds = itemsData.Where(x => _shopMoneyOffBudgets_shopIds.Contains(x.ShopID)).Select(x => x.PropertyValueIds).ToList();
            ExtendOut_MoneyOff extendOut_MoneyOff = GetExtendOut_MoneyOff(itemsData.Where(x => _shopMoneyOffBudgets_shopIds.Contains(x.ShopID)).Select(x => x.ShopID).ToList(), skuIds, shopPrmotion, item, discountRule, budgetList);
            extendOut_MoneyOff.MoneyOffID = moneyOff.ID;
            extendOut_MoneyOff.MoneyOffType = (int)moneyOff.MoneyOffType;
            if (extendOut_MoneyOff.Amount > 0)
            {
                extendOut_MoneyOffs.Add(extendOut_MoneyOff);
            }
            if (itemDiscount - shopPrmotion <= 0)
            {
                return extendOut_MoneyOffs;
            }
            ExtendOut_MoneyOff extendOut_MoneyOff1 = GetExtendOut_MoneyOff(shopIds.Where(x => !_shopMoneyOffBudgets_shopIds.Contains(x)).ToList()
                   , propertyValueIds.Where(x => !skuIds.Contains(x)).ToList()
                   , itemDiscount - shopPrmotion, item, discountRule, new List<ExtendOut_MoneyOffBudget>());
            extendOut_MoneyOff1.MoneyOffID = moneyOff.ID;
            extendOut_MoneyOff1.MoneyOffType = (int)moneyOff.MoneyOffType;
            if (extendOut_MoneyOff1.Amount > 0)
            {
                extendOut_MoneyOffs.Add(extendOut_MoneyOff1);
            }
            return extendOut_MoneyOffs;
        }

        private ExtendOut_MoneyOff GetExtendOut_MoneyOff(List<long> shopIds, List<string> propertyValueIds, decimal promotion, MoneyOffDiscount item, DiscountRule discountRule, List<ExtendOut_MoneyOffBudget> budgetList)
        {
            ExtendOut_MoneyOff extendOut_MoneyOff = new ExtendOut_MoneyOff();
            extendOut_MoneyOff.ShopIDList = shopIds;
            extendOut_MoneyOff.PropertyValueIdList = propertyValueIds;
            extendOut_MoneyOff.Amount = promotion;
            extendOut_MoneyOff.TheoryAmount = promotion;
            ExtendOut_MoneyOff_DiscountRule extend_discountRule = new ExtendOut_MoneyOff_DiscountRule();
            extend_discountRule.DiscountRuleType = (int)item.DiscountRuleType;
            extend_discountRule.DiscountType = (int)discountRule.DiscountType;
            extend_discountRule.SatisfyAmount = discountRule.SatisfyAmount;
            extend_discountRule.Discount = discountRule.Discount;
            extend_discountRule.UniqueCode = item.UniqueCode;
            extendOut_MoneyOff.DiscountRule = JsonConvert.SerializeObject(extend_discountRule);
            extendOut_MoneyOff.BudgetList = budgetList.Where(x => shopIds.Contains(x.ShopID)).ToList();
            return extendOut_MoneyOff;
        }

        /// <summary>
        /// 校验活动预算
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="moneyOff"></param>
        /// <param name="itemsData"></param>
        /// <returns></returns>
        private Tuple<List<ExtendIn_Items>, List<ExtendOut_MoneyOffBudget>, MoneyOffBudget> CheckBudget(MoneyOff moneyOff, List<MoneyOffBudget> moneyBudgetList, string uniqueCode, List<ExtendIn_Items> itemsData, List<long> shopIdList)
        {
            //预算过滤-单商户设置过预算为0不展示，没有设置看总可用预算为0不展示
            var _shopIds = shopIdList;
            var shopIds = new List<long>();
            List<ExtendOut_MoneyOffBudget> budgetList = new List<ExtendOut_MoneyOffBudget>();
            MoneyOffBudget moneyBudget = null;
            if (moneyOff.OpenBudget)
            {
                foreach (var shopId in _shopIds)
                {
                    moneyBudget = moneyBudgetList.FirstOrDefault(x => x.ShopID == shopId && x.DiscountItemID == uniqueCode);
                    if (moneyBudget == null && moneyOff.RemainBudget <= 0)
                    {
                        shopIds.Add(shopId);
                        continue;
                    }
                    //单商户库存不足的也需要加到budgetList集合，
                    //后面会根据这个集合判断走的是单商户预算还是总预算
                    if (moneyBudget != null && moneyBudget.RemainBudget <= 0)
                    {
                        shopIds.Add(shopId);
                    }
                    if (moneyBudget != null)
                    {
                        budgetList.Add(ModelConverter.ConvertObject<MoneyOffBudget, ExtendOut_MoneyOffBudget>(moneyBudget));
                    }
                }
            }
            if (shopIds.Count > 0)
            {
                itemsData = itemsData.Where(x => !shopIds.Contains(x.ShopID)).ToList();
            }
            return new Tuple<List<ExtendIn_Items>, List<ExtendOut_MoneyOffBudget>, MoneyOffBudget>(itemsData, budgetList, moneyBudget);
        }

        /// <summary>
        /// 获取满减 扩展结果
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="extend"></param>
        /// <param name="moneyOffType"></param>
        /// <returns></returns>
        public ExtendOut GetMoneyOffExtendOutResult(long mallID, string extend, int moneyOffType)
        {
            //构造数据
            ExtendOut extendOut = new ExtendOut();
            //List<ExtendOut_MoneyOff> extendOut_MoneyOffItems = new List<ExtendOut_MoneyOff>();
            //var moneyOff = GetMoneyOff(mallID, (MoneyOffType)moneyOffType);
            //VerifyMoneyOffRule(mallID, extend, moneyOff, extendOut_MoneyOffItems);
            extendOut.ExtendOut_MoneyOffItems = GetExtendOutMoneyOff(mallID, extend, (MoneyOffType)moneyOffType);
            return extendOut;
        }

        #endregion

        #region 积分动态抵扣
        public GetStandardRightsResponse GetPointDeductionList(long mallID, decimal userPoints, string orderRecord, double needPayAmount, string discountName, string extend)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.ShowType = 0;
            result.Data.RuleName = discountName;

            try
            {
                Entity.MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
                if (mallConfig == null || !mallConfig.IsSupportPointDeduction)
                {
                    return result;
                }
                Dictionary<int, decimal> rulePriceDic = VerifyPointRule(mallID, userPoints, extend, mallConfig);
                if (rulePriceDic == null)
                {
                    result.Data.IsShow = false;//展示
                    result.Data.ShowType = 1;//优惠展示类型 必填 勾选、列表单选、列表多选  0=勾选，1=列表单选，2=列表多选
                    return result;
                }
                result.Data.RightsList.Add(new RightsModel
                {
                    OrderRecord = orderRecord,
                    RightsID = "0",//存放积分
                    RightsType = 0,
                    RightsName = "全金额支付",
                    Amount = 0
                });
                foreach (var item in rulePriceDic)
                {
                    RightsModel m = new RightsModel();
                    int money = 0;
                    if (mallConfig.ProductBonus != 0)
                    {
                        money = (int)(item.Value / mallConfig.ProductBonus);
                    }
                    m.OrderRecord = orderRecord;
                    m.RightsID = item.Value.ToString();//存放积分
                    m.RightsType = 0;
                    m.RightsName = "使用" + (int)item.Value + "积分";
                    m.Amount = 0;
                    result.Data.RightsList.Add(m);
                }
                result.Data.IsShow = true;//展示
                result.Data.ShowType = 1;//优惠展示类型 必填 勾选、列表单选、列表多选  0=勾选，1=列表单选，2=列表多选
            }
            catch (Exception e)
            {
                result.Code = (int)Code.CodeEnum.Error;
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "系统异常暂无法为您提供抵扣";
                result.Data.RightsList.Add(new RightsModel());
            }
            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = "积分抵扣";
            return result;
        }

        /// <summary>
        /// 积分动态抵扣核销
        /// </summary>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduPointDeductionList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();
            //无需核销直接返回成功，该方法必须保留
            result.Code = 1;
            Entity.MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
            if (mallConfig == null || !mallConfig.IsSupportPointDeduction)
            {
                return result;
            }
            decimal userPoints = (decimal)MemberBusiness.GetInstance.GetUserBonus_Real(uid, mallID);
            //构造数据
            ExtendOut extendOut = new ExtendOut();
            List<ExtendOut_Points> extendOut_Points = new List<ExtendOut_Points>();
            VerifyPointRule(mallID, userPoints, extend, mallConfig, extendOut_Points, rightsID);
            extendOut.ExtendOut_PointsItems = extendOut_Points;
            result.Data.ExtendFields = JsonConvert.SerializeObject(extendOut);
            result.Data.IsSuc = true;
            return result;
        }

        /// <summary>
        /// 积分动态抵扣回滚
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord"></param>
        /// <returns></returns>
        public RollbackStandardRightsResponse RollbackPointDeductionList(long mallID, string businessID, long uid, string orderRecord)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            //无需回滚直接返回成功，该方法必须保留
            result.Code = 1;
            return result;
        }


        /// <summary>
        /// 获取积分抵扣 扩展结果
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="extend"></param>
        /// <param name="selectedPoints">选择得积分</param>
        /// <param name="moneyOffType"></param>
        /// <returns></returns>
        public ExtendOut GetPointDeductionExtendOutResult(long mallID, long UID, string extend, string rightsID, decimal userPoints)
        {
            //构造数据
            ExtendOut extendOut = new ExtendOut();
            Entity.MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
            List<ExtendOut_Points> extendOut_Points = new List<ExtendOut_Points>();
            VerifyPointRule(mallID, userPoints, extend, mallConfig, extendOut_Points, rightsID);
            extendOut.ExtendOut_PointsItems = extendOut_Points;
            return extendOut;
        }

        public Dictionary<int, decimal> VerifyPointRule(long mallID, decimal userPoints, string extend, Entity.MallConfig mallConfig, List<ExtendOut_Points> extendOut_Points = null, string rightsID = "0")
        {
            //<券编号,<商品金额（商户核销）>>
            Dictionary<int, decimal> rulePriceDic = new Dictionary<int, decimal>();

            if (mallConfig.ProductBonus == 0)
            {
                throw new Exception("积分兑换比例不能为0,请联系相关人员进行调整");
            }
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            #region 过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);
            ///支持公共库商品
            var itemsData = extendInData.ExtendIn_Items.Where(o => !seckillPropertyValueIds.Contains(o.PropertyValueIds)).ToList();
            #endregion
            //过滤集团商品
            var filterPropertyValueIds = ProductBusiness.GetInstance.FiterGroupSku(mallID, itemsData.Select(x => x.PropertyValueIds).ToList());
            itemsData = extendInData.ExtendIn_Items.Where(o => !filterPropertyValueIds.Contains(o.PropertyValueIds)).ToList();

            decimal productPoints = itemsData.Sum(o => o.Points * o.BuyCount);
            ///商品没有积分返回0 
            if (productPoints == 0)
            {
                return null;
            }

            //if (userPoints == 0)
            //{//用户没有积分返回0 
            //    return rulePriceDic;
            //}
            //取最小值
            decimal minPoints = Math.Min(productPoints, userPoints);
            if (minPoints >= mallConfig.ProductBonus)
            {
                if (userPoints == minPoints)
                {
                    decimal minPoints_remain = minPoints % mallConfig.ProductBonus;
                    minPoints = minPoints - minPoints_remain;
                    decimal productPoints_remain = productPoints % mallConfig.ProductBonus;
                    if (minPoints_remain > productPoints_remain)
                    {
                        minPoints += productPoints_remain;
                    }
                    else if (productPoints_remain > 0)
                    {
                        minPoints = minPoints - mallConfig.ProductBonus + productPoints_remain;
                    }
                }
                int steps = (int)(minPoints / mallConfig.ProductBonus);
                decimal remain = minPoints % mallConfig.ProductBonus;
                int index = 1;
                if (remain > 0)
                {
                    rulePriceDic.Add(++index, remain);
                }
                if (steps > 5)
                {
                    int step = steps / 5;
                    for (int i = 0; i < 5; i++)
                    {
                        if (1 + i == 5)
                        {
                            rulePriceDic.Add(++index, steps * mallConfig.ProductBonus + remain);
                        }
                        else
                            rulePriceDic.Add(++index, (i + 1) * step * mallConfig.ProductBonus + remain);
                    }
                }
                else
                {
                    for (int i = 0; i < steps; i++)
                    {
                        rulePriceDic.Add(++index, (i + 1) * mallConfig.ProductBonus + remain);
                    }
                }
            }



            if (extendOut_Points != null)
            {
                var pointsUPayed = decimal.Parse(rightsID);//需支付积分
                var pointsUsed = productPoints - pointsUPayed;//需转成金额积分
                foreach (var item in itemsData)
                {
                    if (pointsUsed == 0)
                    { //全积分支付（指的是需支付积分）
                        continue;
                    }
                    //如果用户没有积分,按照商品得销售价格
                    if (pointsUPayed == 0)
                    {
                        extendOut_Points.Add(new ExtendOut_Points
                        {
                            Points = item.Points * item.BuyCount,
                            Amount = -(item.SumPrice - item.Price) * item.BuyCount,//需要减去需支付金额部分
                            PropertyValueIds = item.PropertyValueIds
                        });
                        continue;
                    }
                    var trans_points = (int)((item.BuyCount * item.Points) / mallConfig.ProductBonus) * mallConfig.ProductBonus;
                    //选择得积分足够当前商品得积分，保持原来得不变
                    if (pointsUsed >= trans_points)
                    {
                        extendOut_Points.Add(new ExtendOut_Points
                        {
                            Points = trans_points,
                            Amount = -decimal.Parse((trans_points / mallConfig.ProductBonus) + ""),
                            PropertyValueIds = item.PropertyValueIds
                        });
                        pointsUsed -= trans_points;
                    }
                    //积分只够部分 剩余得部分需要转成金额
                    else
                    {
                        extendOut_Points.Add(new ExtendOut_Points
                        {
                            Points = pointsUsed,
                            Amount = -pointsUsed / mallConfig.ProductBonus,
                            PropertyValueIds = item.PropertyValueIds
                        });
                        pointsUsed = 0;
                    }
                }
            }
            return rulePriceDic.OrderByDescending(o => o.Key).ToDictionary(o => o.Key, o => o.Value);
        }


        #endregion


        #region 优惠券二期

        /// <summary>
        /// 获取券模板信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<Tuple<CouponVerificationType, CouponTemplateBModel>> GetCouponByMallId(long mallID)
        {
            var list = new List<Tuple<CouponVerificationType, CouponTemplateBModel>>();
            #region 领取券的条件是：活动已经上线 并且确认投放
            var DiscountCouponList = DiscountCouponRep.GetList(o => o.MallID == mallID && o.DiscountCouponStatus == Enum.DiscountCouponStatus.Online);
            var ids = DiscountCouponList.Select(o => o.ID).ToList();
            var DiscountCouponReceive = DiscountCouponReceiveRep.GetList(o => o.MallID == mallID && o.ReceiveStatus == Enum.DiscountCouponReceiveStatus.Available && ids.Contains(o.DiscountCouponID));
            #endregion
            var cvrSearchList = DiscountCouponReceive.Select(o => new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In
            {
                PutInID = o.BussID,
                CVRID = o.CouponID
            }).ToList();
            if (cvrSearchList != null && cvrSearchList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList(new GetCouponRuleListParam { GetCouponRuleInList = cvrSearchList });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var item in couponResponse.Data.GetCouponRuleOutList)
                    {
                        CouponVerificationType type = 0;
                        switch (item.Verification)
                        {
                            case Mc.CouponCenter.Enum.VerificationType.None:
                            case Mc.CouponCenter.Enum.VerificationType.NotVerification:
                                type = 0;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.MallVerification:
                                type = CouponVerificationType.MallVerification;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.ShopVerification:
                                type = CouponVerificationType.ShopVerification;
                                break;
                            default:
                                type = 0;
                                break;
                        }
                        if (type == 0)
                        {
                            continue;
                        }
                        var couponTemp = new CouponTemplateBModel();
                        couponTemp.CouponId = item.ID;
                        couponTemp.ShopIds = item.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>();
                        if (item.Type == Mc.CouponCenter.Enum.CardVoucherType.Vouchers)
                        {
                            if (item.Deductible.HasValue && item.Deductible.Value != 0)
                            {
                                couponTemp.DeductibleDesc = $"满{item.Deductible.Value}元减{item.ReduceMoney}元";
                            }
                            else
                            {
                                couponTemp.DeductibleDesc = $"{item.ReduceMoney}元无门槛";
                            }
                            couponTemp.couponType = CouponType.Vouchers;
                        }
                        else if (item.Type == Mc.CouponCenter.Enum.CardVoucherType.DiscountCoupon)
                        {

                            couponTemp.DeductibleDesc = $"{item.DiscountAmount}折无门槛";
                            couponTemp.couponType = CouponType.DiscountCoupon;
                        }
                        else
                        {
                            continue;
                        }
                        var discountCoupon = DiscountCouponList.FirstOrDefault(x => x.CouponID == item.ID);
                        couponTemp.ProductIds = discountCoupon.SupportProduct ? discountCoupon.SkuList.Select(x => x.ProductID).Distinct().ToList() : new List<long>();
                        list.Add(new Tuple<CouponVerificationType, CouponTemplateBModel>(type, couponTemp));
                    }
                }

            }

            return list;
        }

        /// <summary>
        /// 获取券模板过期描述 
        /// </summary>
        /// <returns></returns>
        public Tuple<bool, string> GetCouponExpireDesc(GetRuleByPutIDsModel model)
        {

            switch (model.IndateType)
            {
                case Mc.CouponCenter.Enum.IndateType.None:
                case Mc.CouponCenter.Enum.IndateType.Empty:
                case Mc.CouponCenter.Enum.IndateType.RelativeDays:
                case Mc.CouponCenter.Enum.IndateType.RelativeCycle:
                    break;
                case Mc.CouponCenter.Enum.IndateType.Fixed:
                    //已过期的券不展示
                    if (model.FixedDateEnd <= (DateTime.Now))
                    {
                        return new Tuple<bool, string>(false, "");
                    }
                    break;

                default:
                    break;
            }
            return new Tuple<bool, string>(true, model.ValidityPeriod);
        }

        /// <summary>
        /// 实体装配
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="couponList"></param>
        /// <param name="discountCouponList"></param>
        /// <param name="discountCouponReceive"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<GetReceiveCouponResponse> GetCouponTemple(long mallId, long userId, List<GetRuleByPutIDsModel> couponList, List<DiscountCoupon> discountCouponList, List<DiscountCouponReceive> discountCouponReceive, List<long> shopIds, List<long> productIds)
        {
            productIds = productIds ?? new List<long>();
            List<GetReceiveCouponResponse> result = new List<GetReceiveCouponResponse>();
            if (couponList != null && couponList.Count > 0)
            {
                var putInIDs = couponList.Select(x => x.PICMID).Distinct().ToList();
                List<DiscountCouponReceiveRecord> recordList = new List<DiscountCouponReceiveRecord>();
                var receivedList = DiscountCouponReceiveRecordRep.GetList(o => o.MallID == mallId && putInIDs.Contains(o.PICMID));
                recordList = receivedList.Where(x => x.UID == userId).ToList();
                var list = new List<DiscountCouponReceive>();

                var useCouponListPICMIDs = DiscountCouponUseInfoRep.GetList(o => o.MallID == mallId && o.UID == userId).SelectMany(o => o.CouponList).Where(x => putInIDs.Contains(x.PICMID) && x.PICMID != 0).Select(o => o.PICMID).ToList();
                //获取用户是否有可用券
                var userCouponList = GetUserCouponList(mallId, userId, putInIDs);
                foreach (var item in couponList)
                {
                    //如果是第三方券 不可以领取 因为不可以线上核销
                    if (item.IsThirdVCode)
                    {
                        continue;
                    }
                    var info = discountCouponReceive.FirstOrDefault(x => item.PICMID == x.BussID);
                    if (info == null)
                    {
                        continue;
                    }
                    if (list.IndexOf(info) > -1) { continue; }
                    if (item.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification)
                    {
                        var shopIdList = item.JoinShopList?.Select(o => o.ID).ToList() ?? new List<long>();
                        var intersectCount = shopIds.Intersect(shopIdList).Count();
                        if (intersectCount == 0)
                        {
                            continue;
                        }
                    }
                    var discountCouponInfo = discountCouponList.FirstOrDefault(o => o.ID == info.DiscountCouponID);
                    //接口兼容小程序老板本，需先判断 productIds 是否有值
                    if (productIds.Count > 0 && discountCouponInfo.SupportProduct && !discountCouponInfo.SkuList.Exists(x => productIds.Contains(x.ProductID)))
                    {
                        continue;
                    }

                    list.Add(info);


                    //1、已全部使用完不展示,逻辑去掉20230216
                    //if (recordList.Where(x => x.PICMID == info.BussID).Count() != 0 && useCouponListPICMIDs.Where(o => o == info.BussID).Count() == recordList.Where(x => x.PICMID == info.BussID).Count())
                    //{
                    //    continue;
                    //}

                    var couponExpireDesc = GetCouponExpireDesc(item);

                    //2、item1判断券是否已过期 已过期不展示
                    if (!couponExpireDesc.Item1)
                    {
                        continue;
                    }

                    //3、达到领取限制情况 达到上限 如无可用券则不展示，否则显示已领取 未达上限则未领取

                    //人均领取上限
                    var perGetLimit = info.ReceiveLimitList?.FirstOrDefault(o => o.ReceiveLimitType == DiscountCouponReceiveLimitType.PerGetLimit)?.Quantity ?? 0;
                    //每日领取上线
                    var dailyPerGetLimit = info.ReceiveLimitList?.FirstOrDefault(o => o.ReceiveLimitType == DiscountCouponReceiveLimitType.DailyPerGetLimit)?.Quantity ?? 0;
                    bool isReceived = CheckCouponReveived(recordList, perGetLimit, dailyPerGetLimit, info.BussID);

                    //已经领完 则需要判断是否还有已可用的券 如无则不展示
                    //if (isReceived && userCouponList.Data.FirstOrDefault(x => x.PICMID == item.PICMID) == null)
                    //{
                    //    continue;
                    //}


                    //4、没有投放库存 展示券已领完
                    bool isHaveStore = item.PutStoreOverCount > 0;

                    result.Add(new GetReceiveCouponResponse
                    {
                        CouponExp = couponExpireDesc.Item2,
                        CouponName = discountCouponInfo.CouponName,
                        CouponType = discountCouponInfo.CouponType,
                        Deductible = Convert.ToDecimal(item.Deductible ?? 0),
                        Id = discountCouponInfo.ID,
                        IsReceived = isReceived,
                        NonStock = !isHaveStore,
                        Price = discountCouponInfo.CouponType == CouponType.Vouchers ? Convert.ToDecimal(item.ReduceMoney ?? 0) : Convert.ToDecimal(item.DiscountAmount ?? 0)
                    });

                }

            }
            return result;
        }


        /// <summary>
        /// 根据投放id集合获取券模板信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="putInIds"></param>
        /// <returns></returns>
        public Mc.Mall.Service.ContractModel.ResponseModel<List<GetRuleByPutIDsModel>> GetCouponByApi(long mallId, List<long> putInIds)
        {
            var result = new Mc.Mall.Service.ContractModel.ResponseModel<List<GetRuleByPutIDsModel>>();
            var request = new GetRuleByPutIDsParam
            {
                MallID = mallId,
                PICMIDList = putInIds
            };
            var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleByPutIDs(request);
            if (couponResponse.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = 0;
                result.Message = "获取券信息失败";
            }
            result.Data = couponResponse.Data;
            return result;
        }

        /// <summary>
        /// 获取用户是否有可用券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="putInIds"></param>
        /// <returns></returns>
        public Mc.Mall.Service.ContractModel.ResponseModel<List<GetMyCouponListModel>> GetUserCouponList(long mallId, long userId, List<long> putInIds)
        {
            var result = new Mc.Mall.Service.ContractModel.ResponseModel<List<GetMyCouponListModel>>();
            GetMyCouponListParam request = new GetMyCouponListParam
            {
                MallID = mallId,
                PICMIDList = putInIds,
                UserID = userId,
                SearchType = 1,
                PageSize = 100,
            };
            var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponList(request);
            if (couponResponse.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = 0;
                result.Message = "获取券信息失败";
            }
            result.Data = couponResponse.Data ?? new List<GetMyCouponListModel>();
            return result;
        }

        #endregion

        #region 勋章优惠

        private MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();
        private MemberRuleRepository memberRuleRep => RepositoryContainer.Resolve<MemberRuleRepository>();

        /// <summary>
        /// 获取勋章列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord"></param>
        /// <param name="needPayAmount"></param>
        /// <param name="discountName"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetMedalList(long mallID, long uid, string orderRecord, string discountName, string extend)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = discountName;
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            if (extendInData == null)
            {
                result.Code = -1;
                result.Message = "传入ExtendFields参数有误";
                return result;
            }

            //纯积分支付时 不展示
            if (extendInData.ExtendIn_Items.Sum(x => x.BuyCount * x.Price) == 0) { result.Data.IsShow = false; return result; }

            //获取用户的勋章列表
            List<GetUserMedalDTO> userMedals = await GetUserMedals(mallID, uid);

            //用户没有勋章或者纯积分支付时 不展示
            if (userMedals.Count == 0) { result.Data.IsShow = false; return result; }

            var skuIds = extendInData.ExtendIn_Items.Select(x => x.PropertyValueIds).ToList();
            var shopIds = extendInData.ExtendIn_Items.Select(x => x.ShopID).ToList();

            //过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);
            skuIds = skuIds.Except(seckillPropertyValueIds).ToList();

            //过滤集团商品
            var filterPropertyValueIds = ProductBusiness.GetInstance.FiterGroupSku(mallID, extendInData.ExtendIn_Items.Select(x => x.PropertyValueIds).ToList());
            skuIds = skuIds.Except(filterPropertyValueIds).ToList();


            var medalActivities = GetMedalActivites(mallID, skuIds, shopIds, new List<MedalRuleType> { MedalRuleType.Promotion, MedalRuleType.VipPromotion });
            if (medalActivities.Count == 0) { return result; }
            var rules = GetActivityRules(mallID, medalActivities.Select(x => x.ID).ToList());

            result.Data.RightsList = GetRightsModelList(userMedals, extendInData, orderRecord, medalActivities, rules, skuIds, shopIds).OrderByDescending(x => x.Amount).ToList();
            if (result.Data.RightsList.Count > 0)
            {
                result.Data.IsShow = true;
                //开启智选
                result.Data.IsIntellegent = true;
                result.Data.IntellegentType = 2;
            }
            result.Data.ListTips = "勋章优惠";
            result.Data.ShowType = 1;
            return result;
        }


        /// <summary>
        /// 勋章优惠核销
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="businessID"></param>
        /// <param name="uid"></param>
        /// <param name="orderRecord"></param>
        /// <param name="rightsID"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public DeductStandardRightsResponse DeduMedalList(long mallID, string businessID, long uid, string orderRecord, string rightsID, string extend)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();
            //无需核销直接返回成功，该方法必须保留
            result.Code = 1;

            //构造数据
            ExtendOut extendOut = new ExtendOut();

            result.Data.IsSuc = true;
            extendOut.ExtendOut_MedalItems = GetMedalExtenOut(mallID, rightsID, extend);
            result.Data.ExtendFields = JsonConvert.SerializeObject(extendOut);
            return result;
        }

        /// <summary>
        /// 获取勋章ExtenOut
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="rightsID"></param>
        /// <param name="extendInData"></param>
        /// <returns></returns>
        public List<ExtendOut_Medal> GetMedalExtenOut(long mallID, string rightsID, string extend)
        {
            var list = new List<ExtendOut_Medal>();
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            if (extendInData == null) { return list; }
            var skuIds = extendInData.ExtendIn_Items.Select(x => x.PropertyValueIds).ToList();

            // 过滤秒杀商品
            List<Tuple<long, string>> fiterList = extendInData.ExtendIn_Items.Select(o => new Tuple<long, string>(o.RefID, o.PropertyValueIds)).ToList();
            var seckillPropertyValueIds = SeckillBusiness.GetInstance.FiterSeckillSkuValues(mallID, fiterList);
            skuIds = skuIds.Where(x => !seckillPropertyValueIds.Contains(x)).ToList();

            var shopIds = extendInData.ExtendIn_Items.Select(x => x.ShopID).ToList();
            var rightsIDDto = new MedalIn_RightID();
            if (!string.IsNullOrWhiteSpace(rightsID))
            {
                var split_str = rightsID.Split('_');
                rightsIDDto.ActivityId = Convert.ToInt64(split_str[0]);
                rightsIDDto.MedalIds = split_str[1].Split(',').ToList().Select(x => Convert.ToInt64(x)).ToList();
            }

            var medalActivities = GetMedalActivites(mallID, skuIds, shopIds, new List<MedalRuleType> { MedalRuleType.Promotion, MedalRuleType.VipPromotion }, rightsIDDto.ActivityId);
            if (medalActivities.Count == 0) { return list; }
            var rules = GetActivityRules(mallID, medalActivities.Select(x => x.ID).ToList());
            MemberRule selectRule = null;
            foreach (var rule in rules)
            {
                if (rule.ConditionList.Select(x => x.Id).Except(rightsIDDto.MedalIds).Any()) { continue; }
                selectRule = rule;
            }
            if (selectRule == null) { return list; }

            var act = medalActivities.FirstOrDefault();
            if (act.JoinType == MedalJoinType.Product)
            {
                skuIds = skuIds.Intersect(medalActivities.FirstOrDefault().JoinItems.Select(x => x.SkuId)).ToList();
                var totalPrice = extendInData.ExtendIn_Items.Where(x => skuIds.Contains(x.PropertyValueIds)).Sum(x => x.Price * x.BuyCount);
                decimal promotion = getPrmotionPrice(selectRule, totalPrice);
                list.Add(new ExtendOut_Medal
                {
                    Amount = promotion,
                    MedalDtos = selectRule.ConditionList.Select(x => new ExtendOut_MedalItem
                    {
                        MedalID = x.Id,
                        MedalName = x.Name,
                        RuleType = act.RuleType
                    }).ToList(),
                    SkuIdList = skuIds,
                    ActivityId = selectRule.ActivityId,
                    RuleStr = JsonConvert.SerializeObject(selectRule),
                });
            }
            else if (act.JoinType == MedalJoinType.Shop)
            {
                shopIds = shopIds.Intersect(medalActivities.FirstOrDefault().JoinItems.Select(x => x.ShopId)).ToList();
                var totalPrice = extendInData.ExtendIn_Items.Where(x => shopIds.Contains(x.ShopID)).Sum(x => x.Price * x.BuyCount);
                decimal promotion = getPrmotionPrice(selectRule, totalPrice);
                list.Add(new ExtendOut_Medal
                {
                    Amount = promotion,
                    MedalDtos = selectRule.ConditionList.Select(x => new ExtendOut_MedalItem
                    {
                        RuleType = act.RuleType,
                        MedalID = x.Id,
                        MedalName = x.Name
                    }).ToList(),
                    ActivityId = selectRule.ActivityId,
                    ShopIdList = shopIds,
                    SkuIdList = extendInData.ExtendIn_Items.Where(x => shopIds.Contains(x.ShopID)).Select(x => x.PropertyValueIds).ToList(),
                    RuleStr = JsonConvert.SerializeObject(selectRule),
                });
            }

            return list;
        }

        /// <summary>
        /// 获取勋章活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuIds"></param>
        /// <param name="shopIds"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public List<MemberActivity> GetMedalActivites(long mallID, List<string> skuIds, List<long> shopIds, List<MedalRuleType> ruleTypeList, long activityId = 0, MemberActivityType type = MemberActivityType.Medal)
        {
            var medalActivities = memberActivityRep.GetList(x => x.IsOnline && x.MallID == mallID && ruleTypeList.Contains(x.RuleType) && x.BeginTime < DateTime.Now && x.EndTime > DateTime.Now && x.ActivityType == type && x.Status == Mc.Mall.Enum.Status.Normal && (x.ID == activityId || activityId == 0));
            medalActivities = medalActivities.Where(x => (x.JoinItems.Any(t => skuIds.Contains(t.SkuId)) && x.JoinType == MedalJoinType.Product) ||
           (x.JoinItems.Any(t => shopIds.Contains(t.ShopId)) && x.JoinType == MedalJoinType.Shop)).ToList();
            return medalActivities;
        }

        /// <summary>
        /// 根据商品Id
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productIds"></param>
        /// <param name="shopIds"></param>
        /// <param name="ruleTypeList"></param>
        /// <param name="activityId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<MemberActivity> GetMedalActivites(long mallID, List<long> productIds, List<long> shopIds, List<MedalRuleType> ruleTypeList, MemberActivityType type = MemberActivityType.Medal)
        {
            var medalActivities = memberActivityRep.GetList(x => x.IsOnline && x.MallID == mallID && x.BeginTime < DateTime.Now && x.EndTime > DateTime.Now && x.EndTime > DateTime.Now && ruleTypeList.Contains(x.RuleType) && x.ActivityType == type && x.Status == Mc.Mall.Enum.Status.Normal);
            medalActivities = medalActivities.Where(x => (x.JoinItems.Any(t => productIds.Contains(t.ProductId)) && x.JoinType == MedalJoinType.Product) ||
           (x.JoinItems.Any(t => shopIds.Contains(t.ShopId)) && x.JoinType == MedalJoinType.Shop)).ToList();
            return medalActivities;
        }

        /// <summary>
        /// 获取用户有效的勋章
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task<List<GetUserMedalDTO>> GetUserMedals(long mallID, long uid)
        {
            var res = await GetUserMedalService.GetInstance.Execute(new GetUserMedalRequest()
            {
                mallID = mallID,
                userID = uid
            }, mallID, uid + "");

            if (res.Code != 1)
            {
                return new List<GetUserMedalDTO>();
            }
            if (res.Data == null || res.Data.Count == 0)
            {
                return new List<GetUserMedalDTO>(); ;
            }
            //获取用户有效的勋章
            return res.Data.Where(x => !x.Del && (x.ExpireDateTime == null || x.ExpireDateTime > DateTime.Now)).ToList();
        }

        /// <summary>
        /// 获取RightsModel
        /// </summary>
        /// <param name="data"></param>
        /// <param name="extendInData"></param>
        /// <param name="medalActivities"></param>
        /// <param name="rules"></param>
        /// <returns></returns>
        private List<RightsModel> GetRightsModelList(List<GetUserMedalDTO> userMedals, ExtendIn extendInData, string orderRecord, List<MemberActivity> medalActivities, List<MemberRule> rules, List<string> skuIds, List<long> shopIds)
        {
            var list = new List<RightsModel>();
            var userMedalIds = userMedals.Select(x => x.MedalID).ToList();
            var userSkuIds = extendInData.ExtendIn_Items.Select(x => x.PropertyValueIds).ToList();
            var userShopIds = extendInData.ExtendIn_Items.Select(x => x.ShopID).ToList();
            foreach (var item in medalActivities)
            {
                if (item.JoinType == MedalJoinType.Product)
                {
                    var isExist = item.JoinItems.Exists(x => skuIds.Contains(x.SkuId));
                    if (!isExist) { continue; }
                    var joinSkuIds = item.JoinItems.Select(x => x.SkuId).ToList().Intersect(skuIds).ToList();
                    if (joinSkuIds.Count == 0) { continue; }
                    GetRightsModel(orderRecord, rules, item, joinSkuIds, extendInData, userMedalIds, list);
                }
                else if (item.JoinType == MedalJoinType.Shop)
                {
                    var isExist = item.JoinItems.Exists(x => shopIds.Contains(x.ShopId));
                    if (!isExist) { continue; }
                    var joinShopIds = item.JoinItems.Select(x => x.ShopId).ToList().Intersect(shopIds).ToList();
                    if (joinShopIds.Count == 0) { continue; }
                    var joinSkuIds = extendInData.ExtendIn_Items.Where(x => joinShopIds.Contains(x.ShopID)).Select(x => x.PropertyValueIds).ToList(); ;
                    GetRightsModel(orderRecord, rules, item, joinSkuIds, extendInData, userMedalIds, list);
                }
            }

            return list;
        }

        /// <summary>
        /// 根据活动规则获取 优惠金额
        /// </summary>
        /// <param name="orderRecord"></param>
        /// <param name="rules"></param>
        /// <param name="item"></param>
        /// <param name="joinSkuIds"></param>
        /// <param name="extendInData"></param>
        /// <param name="userMedalIds"></param>
        /// <param name="list"></param>
        private void GetRightsModel(string orderRecord, List<MemberRule> rules, MemberActivity item, List<string> joinSkuIds, ExtendIn extendInData, List<long> userMedalIds, List<RightsModel> list)
        {
            var _rules = rules.Where(x => x.ActivityId == item.ID).ToList();

            foreach (var rule in _rules)
            {
                var conditionIds = rule.ConditionList.Select(x => x.Id).ToList();
                //判断是否满足勋章条件
                bool isFit = conditionIds.Except(userMedalIds).Any();
                if (isFit) { continue; }
                //判断是否满足金额条件 0 表示无门槛
                var totalPrice = extendInData.ExtendIn_Items.Where(x => joinSkuIds.Contains(x.PropertyValueIds)).Sum(x => x.Price * x.BuyCount);
                if (totalPrice == 0) { continue; }
                if (rule.ConditionPrice > 0 && totalPrice < Convert.ToDecimal(rule.ConditionPrice)) { continue; }
                decimal promotion = getPrmotionPrice(rule, totalPrice);
                var rightsID = $"{item.ID}_{string.Join(",", conditionIds)}";

                list.Add(new RightsModel
                {
                    OrderRecord = orderRecord,
                    RightsID = rightsID,
                    RightsType = 0,
                    RightsName = GetRuleDescription(rule),
                    Amount = (int)Math.Round(promotion * 100),
                });
            }
        }

        /// <summary>
        /// 获取勋章优惠描述
        /// </summary>
        /// <param name="rule"></param>
        /// <returns></returns>
        public string GetRuleDescription(MemberRule rule)
        {
            return $"{string.Join("+", rule.ConditionList.Select(x => x.Name).ToList())}" +
                //有门槛 && 金额优惠 && 上限大于优惠金额
                $"{(rule.ConditionPrice > 0 && rule.PromotionType == MedalPromotionType.Money && rule.Promotion < rule.PromotionLimit ? "每" : "")}" +
                $"{(rule.ConditionPrice > 0 ? "满" + rule.ConditionPrice + "元" : "")}" +
                // (无门槛 || 上限等于优惠金额) && 金额优惠
                $"{((rule.ConditionPrice == 0 || rule.Promotion == rule.PromotionLimit) && rule.PromotionType == MedalPromotionType.Money ? "立" : "")}" +
                $"{(rule.PromotionType == MedalPromotionType.Money ? "减" : "打")}" +
                $"{rule.Promotion}{(rule.PromotionType == MedalPromotionType.Money ? "元" : "折")}" +
                $"{(rule.ConditionPrice == 0 ? "(无门槛)" : "")}" +
                // 有上限 && (上限大于优惠金额 || 折扣优惠)
                $"{(rule.PromotionLimit > 0 && (rule.PromotionLimit > rule.Promotion || rule.PromotionType == MedalPromotionType.Discount) ? ",最高优惠" + rule.PromotionLimit + "元" : "")}";
        }
        /// <summary>
        /// 获取会员权益优惠描述
        /// </summary>
        /// <param name="rule"></param>
        /// <returns></returns>
        public string GetRuleDescriptionForMember(MemberRule rule, MemberActivity act)
        {
            StringBuilder str = new StringBuilder();
            foreach (var item in rule.RuleList)
            {
                foreach (var it in rule.ConditionList)
                {
                    str.Append(it.Name);
                    if (act.RuleType == MedalRuleType.CycleMoneyOff && item.ConditionPrice > 0)
                    {
                        str.Append("每");
                    }
                    if (item.ConditionPrice > 0)
                    {
                        str.Append("满" + item.ConditionPrice + "元");
                    }
                    if (item.PromotionType == MedalPromotionType.Money)
                    {
                        str.Append("立减");
                    }
                    else
                    {
                        str.Append("打");
                    }
                    str.Append(item.Promotion.ToString());
                    if (item.PromotionType == MedalPromotionType.Money)
                    {
                        str.Append("元");
                    }
                    else
                    {
                        str.Append("折");
                    }
                    if (item.PromotionLimit > 0 && item.PromotionLimit > item.Promotion)
                    {
                        str.Append(",最高优惠" + item.PromotionLimit + "元");
                    }
                    str.Append("；");

                    //    str.Append($"{(act.RuleType == MedalRuleType.CycleMoneyOff && item.ConditionPrice > 0 ? "每" : "")}" +
                    //$"{(item.ConditionPrice>0?("满"+item.ConditionPrice+ "元"):"")}" +
                    //$"{(item.PromotionType == MedalPromotionType.Money ? "立" : "")}" +
                    //$"{(item.PromotionType == MedalPromotionType.Money ? "减" : "打")}" +
                    //$"{item.Promotion}{(item.PromotionType == MedalPromotionType.Money ? "元" : "折")}" +
                    //$"{(item.PromotionLimit > 0 && (item.PromotionLimit > item.Promotion || item.PromotionType == MedalPromotionType.Discount) ? ",最高优惠" + item.PromotionLimit + "元" : "")}");

                    //    str.Append("；");
                }
            }

            return str.ToString();
        }

        /// <summary>
        /// 计算优惠金额
        /// </summary>
        /// <param name="rule"></param>
        /// <param name="totalPrice"></param>
        /// <returns></returns>
        private decimal getPrmotionPrice(MemberRule rule, decimal totalPrice)
        {
            //注解
            //最高优惠金额一定大于优惠金额
            //折扣无循环满减
            //无门槛的情况无循环,若金额优惠，不管上限
            //若ConditionPrice==PromotionLimit 并且是金额优惠的 就没有循环满减
            //若ConditionPrice==0 & PromotionLimit>0,均无循环
            //若ConditionPrice>0 & PromotionLimit=0,仅金额循环满减

            //没有满足条件的 直接返回0
            if (totalPrice < Convert.ToDecimal(rule.ConditionPrice)) { return 0; }

            //无门槛
            if (rule.ConditionPrice == 0)
            {
                //无上限
                if (rule.PromotionLimit == 0)
                {
                    if (rule.PromotionType == MedalPromotionType.Discount)//折扣
                    {
                        return Math.Min(totalPrice, Math.Floor(Convert.ToDecimal(10 - rule.Promotion) * totalPrice * 10) / 100);
                    }
                    return Math.Min(totalPrice, Convert.ToDecimal(rule.Promotion));//金额
                }
                //有上限的情况
                decimal discount = 0;
                if (rule.PromotionType == MedalPromotionType.Discount)
                {
                    discount = Math.Min(totalPrice, Math.Floor(Convert.ToDecimal(10 - rule.Promotion) * totalPrice * 10) / 100);
                    return Math.Min(discount, Convert.ToDecimal(rule.PromotionLimit));
                }
                discount = Math.Min(totalPrice, Convert.ToDecimal(rule.Promotion));
                return Math.Min(discount, Convert.ToDecimal(rule.PromotionLimit));
            }

            //有门槛
            decimal promotion = 0;
            if (rule.PromotionType == MedalPromotionType.Money)
            {
                //金额优惠有循环
                int times = (int)Math.Floor(totalPrice / Convert.ToDecimal(rule.ConditionPrice));
                promotion = Convert.ToDecimal(rule.Promotion) * times;
            }
            else if (rule.PromotionType == MedalPromotionType.Discount)
            {
                //折扣无循环
                promotion = Math.Floor(Convert.ToDecimal(10 - rule.Promotion) * totalPrice * 10) / 100;
            }
            //有上限 
            if (rule.PromotionLimit > 0)
            {
                promotion = Math.Min(Convert.ToDecimal(promotion), Convert.ToDecimal(rule.PromotionLimit));
            }
            return Math.Min(promotion, totalPrice);
        }

        /// <summary>
        /// 获取活动得规则
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="activityIds"></param>
        /// <param name="joinType"> 获取类型集合</param>
        /// <returns></returns>
        public List<MemberRule> GetActivityRules(long mallID, List<long> activityIds)
        {
            return memberRuleRep.GetList(x => x.MallId == mallID && activityIds.Contains(x.ActivityId) && x.Status == Mc.Mall.Enum.Status.Normal);
        }



        #endregion

        #region 智能满减-自动计算最优惠优惠金额


        /// <summary>
        /// 优惠券与满减叠加 优先计算满减金额
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="extend"></param>
        /// <param name="extendIn_Items"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void FilterMoneyOff(long mallID, string extend, List<ExtendIn_Items> extendIn_Items)
        {
            List<ExtendOut_MoneyOff> extendOutMoneyOff = GetMoneyOffExtendOutAuto(mallID, extend);
            if (extendOutMoneyOff.Count == 0) { return; }
            foreach (var item in extendOutMoneyOff)
            {
                var skuList = extendIn_Items.Where(x => item.PropertyValueIdList.Contains(x.PropertyValueIds)).OrderBy(x => x.Amount).ToList();
                CalculateSkuPromotion(item.Amount, skuList);
            }
        }

        /// <summary>
        /// 计算每个商品的优惠金额
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="skuList"></param>
        public void CalculateSkuPromotion(decimal amount, List<ExtendIn_Items> skuList)
        {
            var _amount = amount;
            int count = skuList.Count;
            int index = 1;
            decimal total = skuList.Sum(x => x.Amount);

            foreach (var item in skuList)
            {
                if (index == count)
                {

                    item.Amount -= _amount;
                    if (item.Amount < 0) { item.Amount = 0; }
                    break;
                }
                decimal discount = Math.Floor(item.Amount * amount * 100 / total) / 100;
                item.Amount -= discount;
                _amount -= discount;
                if (item.Amount < 0) { item.Amount = 0; }
                index++;
            }
        }

        /// <summary>
        /// 自动获取最优惠的满减
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        public List<ExtendOut_MoneyOff> GetMoneyOffExtendOutAuto(long mallID, string extend)
        {
            var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
            if (!extendInData.CouponAndMoneyOff)
            {
                return new List<ExtendOut_MoneyOff>();
            }
            List<ExtendOut_MoneyOff> moneyOffItems_FullMoney = GetExtendOutMoneyOff(mallID, extend, MoneyOffType.FullMoney);
            List<ExtendOut_MoneyOff> moneyOffItems_FullQuantity = GetExtendOutMoneyOff(mallID, extend, MoneyOffType.FullQuantity);
            var promotion_FullMoney = moneyOffItems_FullMoney.Sum(x => x.Amount);
            var promotion_FullQuantity = moneyOffItems_FullQuantity.Sum(x => x.Amount);
            var moneyOffPromotionList = promotion_FullMoney < promotion_FullQuantity ? moneyOffItems_FullQuantity : moneyOffItems_FullMoney;
            return moneyOffPromotionList;
        }

        private void CalculateMoneyOffBudget(List<ExtendOut_MoneyOff> moneyOffPromotionList, string extend, List<MoneyOff> moneyOffs)
        {
            if (moneyOffPromotionList == null || moneyOffPromotionList.Count == 0) { return; }
            var moneyOffId = moneyOffPromotionList.FirstOrDefault().MoneyOffID;
            var moneyOffIds = moneyOffPromotionList.Select(x => x.MoneyOffID).Distinct();
            foreach (var moneyOff in moneyOffs)
            {
                if (!moneyOff.OpenBudget) { continue; }
                var extendInData = JsonConvert.DeserializeObject<ExtendIn>(extend);
                var _moneyOffPromotionList = moneyOffPromotionList.Where(x => x.MoneyOffID == moneyOff.ID).ToList();
                if (_moneyOffPromotionList.Count == 0) { continue; }
                foreach (var item in _moneyOffPromotionList)
                {
                    if (item.BudgetList.Count == 0)
                    {
                        var _productAmount = extendInData.ExtendIn_Items.Where(x => item.PropertyValueIdList.Contains(x.PropertyValueIds)).Sum(x => x.BuyCount * x.Price);
                        var _promotion = Convert.ToInt64(item.Amount * 100);
                        if (_promotion > _productAmount * 100)
                        {
                            _promotion = Convert.ToInt64(_productAmount * 100);
                        }
                        if (moneyOff.RemainBudget < _promotion)
                        {
                            _promotion = moneyOff.RemainBudget;
                        }
                        item.Amount = Convert.ToDecimal(_promotion * 1.0 / 100);
                        continue;
                    }
                    var _skuList = extendInData.ExtendIn_Items.Where(x => item.ShopIDList.Contains(x.ShopID)).ToList();
                    //总商户商品支付金额
                    var totalAmount = _skuList.Sum(x => x.BuyCount * x.Price);
                    //单商户预算，扣单商户预算,无预算的优先计算
                    var _shopMoneyOffBudgets = item.BudgetList.Where(x => item.ShopIDList.Contains(x.ShopID)).OrderBy(x => x.RemainBudget).ToList();
                    var count = _shopMoneyOffBudgets.Count;
                    var totalPromotion = item.Amount;
                    var index = 0;
                    decimal _totalPromotion = 0;
                    item.Amount = 0;
                    foreach (var shopBudget in _shopMoneyOffBudgets)
                    {
                        ++index;
                        var productAmount = _skuList.Where(x => x.ShopID == shopBudget.ShopID).Sum(x => x.BuyCount * x.Price);
                        if (productAmount == 0) { continue; }
                        var shopPromotion = Math.Floor(totalPromotion * productAmount * 100 / totalAmount) / 100;
                        if (shopPromotion > productAmount)
                        {
                            shopPromotion = productAmount;
                        }
                        if (index == count)
                        {
                            shopPromotion = totalPromotion - _totalPromotion;
                        }
                        _totalPromotion += shopPromotion;
                        var _shopPromotion = Convert.ToInt64(shopPromotion * 100);
                        if (shopBudget.RemainBudget <= 0)
                        {
                            item.Amount += 0;
                            continue;
                        }
                        if (shopBudget.RemainBudget < _shopPromotion)
                        {
                            _shopPromotion = shopBudget.RemainBudget;
                        }

                        item.Amount += Convert.ToDecimal(_shopPromotion * 1.0) / 100;

                    }
                }
            }

        }

        /// <summary>
        /// 获取满减优惠公共方法
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="extend"></param>
        /// <param name="moneyOfftype"></param>
        /// <returns></returns>
        public List<ExtendOut_MoneyOff> GetExtendOutMoneyOff(long mallID, string extend, MoneyOffType moneyOfftype)
        {
            List<ExtendOut_MoneyOff> extendOut_MoneyOffItems = new List<ExtendOut_MoneyOff>();
            var moneyOffs = GetMoneyOff(mallID, moneyOfftype);
            foreach (var moneyOff in moneyOffs)
            {
                VerifyMoneyOffRule(mallID, extend, moneyOff, extendOut_MoneyOffItems);
            }
            //如有预算需要计算是否超过预算
            CalculateMoneyOffBudget(extendOut_MoneyOffItems, extend, moneyOffs);
            return extendOut_MoneyOffItems;
        }

        #endregion

        /// <summary>
        /// 获取投放记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="discountCouponIds"></param>
        /// <returns></returns>
        public List<DiscountCouponReceive> GetDiscountCouponReceive(long mallID, List<long> discountCouponIds)
        {
            return DiscountCouponReceiveRep.GetList(o => o.MallID == mallID && o.ReceiveStatus == Enum.DiscountCouponReceiveStatus.Available && discountCouponIds.Contains(o.DiscountCouponID));
        }
    }
}
