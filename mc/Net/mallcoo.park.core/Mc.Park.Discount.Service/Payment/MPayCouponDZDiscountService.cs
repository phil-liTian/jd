using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.MallcooPay.Entity;
using Mc.Park.DiscountService.ContractModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 买单 券权益定制 青岛金茂湾购物中心(mallid：11249)
    /// </summary>
    //[ParameterCheck(false)]
    public class MPayCouponDZDiscountService : MPayServiceBase, IDiscountService
    {
        public MPayCouponDZDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;

            try
            {
                if (request.UID <= 0)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                if (string.IsNullOrEmpty(request.ExtendFields))
                {
                    result.Code = 0;
                    result.Message = "业务参数[ShopID]为空";
                    return result;
                }
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                long shopID = (long)extend["ShopID"];
                var couponConfig = await qdDZCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                if (couponConfig == null)
                {
                    result.Code = 0;
                    result.Message = "券规则配置不存在";
                    return result;
                }

                var validRes = GetCouponLimit(couponConfig, request.NeedPayAmount);
                if (validRes.Code != 1)
                {
                    result.Code = (int)validRes.Code;
                    result.Message = validRes.Message;
                    return result;
                }

                CouponLimitSet couponLimitSet = validRes.Data;
                result.Data.IsShow = true;//展示
                var couponListRes = await GetUserCouponList(request.MallID, request.UID, new List<long> { shopID }, couponConfig.RuleIds);
                if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                    return result;
                }

                if (couponListRes.Data != null)
                {
                    foreach (var item in couponListRes.Data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                    {
                        //item.Type //1|代金券,3|兑换券
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.VCode;
                        if (item.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                        {
                            if (item.Deductible.HasValue && item.Deductible.Value * 100 > request.NeedPayAmount)
                            {
                                continue;
                            }

                            m.Amount = (int)Math.Round(item.ReduceMoney.Value * 100);
                        }
                        m.AllowanceAmount = item.IsCompensation ? (int)Math.Round(item.Subsidy * 100) : 0;
                        m.RightsType = 0;
                        m.Minutes = 0;
                        m.RightsName = item.Name;
                        result.Data.RightsList.Add(m);
                    }
                }
                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无券可用";
                if (couponLimitSet.CouponUseNumber != 0)
                {
                    result.Data.PanelTips = "每次可使用" + couponLimitSet.CouponUseNumber + "张券";
                    result.Data.SelectedMaxCount = couponLimitSet.CouponUseNumber;
                }
                result.Data.IsIntellegent = false;
                result.Data.IntellegentType = 3;
                var temp = new
                {
                    canExceed = false
                };
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
            }
            catch (Exception ex)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }

            return result;
        }

        /// <summary>
        /// 券中心获取我的可用券列表
        /// </summary>
        /// <returns></returns>
        private async Task<Coupon.API.ContractModel.APIResponse<List<GetMyCouponListModel>>> GetUserCouponList(long mallID, long uid, List<long> shopIdList, List<long> ruleIds)
        {
            var couponListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
            {
                MallID = mallID,
                UserID = uid,
                CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.Vouchers },
                UseState = CouponCenter.Enum.UseCouponState.Normal,
                SearchType = 2,
                MinID = 0,
                PageSize = 200,
                JoinShopIDList = shopIdList,
                CVRIDList = ruleIds,
                Verification = CouponCenter.Enum.VerificationType.ShopVerification,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MallcooPay,
                PlatformTypeList = new List<CouponCenter.Enum.PlatformType>() { CouponCenter.Enum.PlatformType.Mallcoo }
            });
            return couponListRes;

        }

        /// <summary>
        /// 核销券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            PaymentOrder order = null;
            try
            {
                order = await paymentOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                if (request.UID <= 0 || request.UID != order.UID)
                {
                    result.Code = 0;
                    result.Message = "用户订单不存在";
                    return result;
                }

                string rightIds = request.RightID;
                double amount = request.Amount;
                int allowanceAmount = request.AllowanceAmount;
                if (string.IsNullOrEmpty(rightIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    allowanceAmount = rightModel.AllowanceAmount;
                }
                if (!string.IsNullOrWhiteSpace(rightIds))
                {
                    var couponConfig = await qdDZCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (couponConfig == null)
                    {
                        result.Code = 0;
                        result.Message = "券规则配置不存在";
                        return result;
                    }
                    var validRes = GetCouponLimit(couponConfig, order.PartInDiscountAmount);
                    if (validRes.Code != 1)
                    {
                        result.Code = (int)validRes.Code;
                        result.Message = validRes.Message;
                        return result;
                    }

                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    List<string> rightsIdList = rightIds.Split(',').ToList();
                    rightsIdList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    var curCouponLimit = validRes.Data;
                    if (useInfoList.Count > curCouponLimit.CouponUseNumber)
                    {
                        result.Code = 0;
                        result.Message = "每次使用张数超出";
                        return result;
                    }
                    //验证券优惠金额和补差金额
                    var couponListRes = await GetUserCouponList(request.MallID, request.UID, new List<long> { order.ShopID }, couponConfig.RuleIds);
                    if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                    {
                        result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                        result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                        return result;
                    }
                    if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponListRes.Data != null)
                    {
                        var intersect = couponListRes.Data.Select(x => x.VCode).Intersect(rightsIdList).ToList();

                        if (intersect.Count != rightsIdList.Count)
                        {
                            result.Code = 0;
                            result.Message = "券码未完全匹配";
                            return result;
                        }
                        var myCouponList = couponListRes.Data.Where(x => rightsIdList.Contains(x.VCode));
                        var totalReduceMoney = 0;
                        var totalAllowanceAmount = 0;
                        foreach (var item in myCouponList)
                        {
                            if (item.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                            {
                                if (item.Deductible.HasValue && item.Deductible.Value * 100 > order.PartInDiscountAmount)
                                {
                                    result.Code = 0;
                                    result.Message = "抵扣条件未达到";
                                    return result;
                                }
                                totalReduceMoney += (int)Math.Round(item.ReduceMoney.Value * 100);

                            }
                            if (item.IsCompensation)
                            {
                                totalAllowanceAmount += (int)Math.Round(item.Subsidy * 100);
                            }
                        }

                        if (amount > totalReduceMoney)
                        {
                            result.Code = 0;
                            result.Message = "减免金额超出";
                            return result;
                        }
                        if (allowanceAmount > totalAllowanceAmount)
                        {
                            result.Code = 0;
                            result.Message = "补贴超出";
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = 0;
                        result.Message = "券系统异常";
                        return result;
                    }
                    //测试代码
                    // await _Delay(order);
                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                    {
                        MallID = request.MallID,
                        MallName = order.MallName,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                        IsAllSuccess = true,
                        OperatorID = request.UID,
                        OperatorName = "买单",//核销商场名称
                        UseInfoList = useInfoList,
                        UseShopID = order.ShopID,
                        UseShopName = order.ShopName,
                        OrderNo = order.OrderTradeNo,
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MallcooPay,
                    });
                    //测试代码
                    //await _Delay1(order);
                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;
                    if (result.Code == 1)
                    {
                        rightsIdList.ForEach(x =>
                            couponUseInfoRepo.InsertAsync(new CouponUseInfo(order.MallID, order.ShopID, order.UID, couponCode: x)));
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 回滚券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse() { Code = 0 };
            PaymentOrder order = null;
            try
            {
                order = await paymentOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                    rightModel.RightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = request.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));

                    //测试代码
                    //await _Delay2(order);
                    //var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
                    //{
                    //    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MallcooPay,
                    //    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                    //    ChangePeopleID = request.UID,
                    //    ChangePeople = "买单",
                    //    CouponInfoList = couponInfoList,
                    //});
                    //测试代码
                    //await _Delay3(order);

                    var couponPostResponse = await CouponService.CouponRollBack(request.UID, "买单", CouponCenter.Enum.CouponChangeChannelV2.MallcooPay, couponInfoList);
                    result.Code = couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;

                    if (result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                                couponUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.CouponCode == x));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        private DiscountService.ContractModel.ResponseModel<CouponLimitSet> GetCouponLimit(SelectedCouponRightsSet couponConfig, double needPayAmount)
        {
            DiscountService.ContractModel.ResponseModel<CouponLimitSet> result = new DiscountService.ContractModel.ResponseModel<CouponLimitSet>()
            {
                Message = Code.CodeEnum.NoConfigInfo.GetDesc(),
                Code = Code.CodeEnum.NoConfigInfo.GetValue(),
                Data = new CouponLimitSet()
            };

            if (couponConfig.CouponLimitSetList?.Count > 0)
            {
                int Amount = int.MaxValue;
                if (needPayAmount <= (double)Amount)
                {
                    int.TryParse(needPayAmount.ToString(), out Amount);
                }
                var curLimit = couponConfig.CouponLimitSetList.Where((x => x.Amount <= Amount)).OrderByDescending(x => x.Amount).FirstOrDefault();
                if (curLimit != null)
                {
                    result.Data = curLimit;
                    result.Code = 1;
                    result.Message = string.Empty;
                }
            }
            return result;
        }

    }
}
