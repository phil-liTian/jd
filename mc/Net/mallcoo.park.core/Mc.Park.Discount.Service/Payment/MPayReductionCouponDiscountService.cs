using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MallcooPay.Entity;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 买单 每满减券权益
    /// 目前只接入 代金券
    /// </summary>
    //[ParameterCheck(false)]
    public class MPayReductionCouponDiscountService : MPayServiceBase, IDiscountService
    {
        public MPayReductionCouponDiscountService(long mallID)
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
                var couponConfig = await redutionCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                if (couponConfig == null || couponConfig.RCRightList == null || couponConfig.RCRightList.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "券规则配置不存在";
                    return result;
                }

                var ruleIDList = couponConfig.RCRightList.Select(x => x.CouponRuleID).ToList();
                result.Data.IsShow = true;//展示
                var couponListRes = await GetUserCouponList(request.MallID, request.UID, new List<long> { shopID }, ruleIDList);
                if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                    return result;
                }
                StringBuilder ListTipsTemp = new StringBuilder();
                StringBuilder ListTipsTempPrefix = new StringBuilder();
                StringBuilder PanelTipsTemp = new StringBuilder();

                if (couponListRes.Data != null && couponListRes.Data.Count > 0)
                {
                    // 如用户在当前买单商户有多个此处配置的券模板的券，则只会展示面额大的券模板的所有券（面额一样时只展示最近即将过期的券模板的所有券），供用户使用；
                    // 即每次买单只能使用一种券模板的多张券进行每满减优惠
                    // 1. 抵扣条件，需要对抵扣条件进行过滤
                    // 2.按面额倒序后，然后取第一个元素的模板编号，使用该模版编号的所有券进行输出
                    var needpay = request.NeedPayAmount / 100;
                    var tempD = couponListRes.Data.Where(x => x.Deductible == null || (x.Deductible.HasValue && x.Deductible.Value <= needpay))
                        .OrderByDescending(x => x.ReduceMoney).ThenBy(x => x.OverdueTime).ToList().FirstOrDefault();
                    if (tempD != null)
                    {
                        var list = couponListRes.Data.Where(x => x.RuleNo == tempD.RuleNo).ToList();
                        if (list?.Count > 0)
                        {
                            double? Deductible = null;
                            foreach (var item in list.OrderByDescending(x => x.ReduceMoney).ThenBy(x => x.OverdueTime))
                            {
                                //item.Type //1|代金券,3|兑换券
                                RightsModel m = new RightsModel();
                                m.OrderRecord = request.OrderRecord;
                                m.RightsID = item.VCode;
                                if (item.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                                {
                                    Deductible = item.Deductible;
                                    if (item.Deductible.HasValue && item.Deductible.Value * 100 > request.NeedPayAmount)
                                    {
                                        continue;
                                    }
                                    if (item.Deductible.HasValue)
                                    {
                                        m.ThresholdAmount = (int)(item.Deductible.Value * 100);
                                    }
                                    m.Amount = (int)Math.Round(item.ReduceMoney.Value * 100);
                                }
                                if (couponConfig.EnableAllowance)
                                {
                                    m.AllowanceAmount = item.IsCompensation ? (int)Math.Round(item.Subsidy * 100) : 0;
                                }
                                else
                                {
                                    m.AllowanceAmount = 0;
                                }
                                m.RightsType = 0;
                                m.Minutes = 0;
                                m.RightsName = item.Name;
                                result.Data.RightsList.Add(m);
                            }
                            if (result.Data.RightsList.Count > 0)
                            {
                                var tempModel = couponConfig.RCRightList.First(x => x.CouponRuleCode == tempD.RuleNo);
                                PanelTipsTemp.Append($"{tempModel.CouponRuleDesc}");
                                if (tempModel.CouponLimitType == 2)
                                {
                                    ListTipsTempPrefix.Clear();
                                    ListTipsTempPrefix.Append(",每单可使用" + tempModel.CouponUseNumber + "张券");
                                    result.Data.SelectedMaxCount = tempModel.CouponUseNumber;
                                }
                                // 限制买单时参与优惠金额每满足此金额即可使用一张
                                if (Deductible.HasValue)
                                {
                                    var tempC = Math.Floor(request.NeedPayAmount / (Deductible.Value * 100));
                                    if (result.Data.SelectedMaxCount > 0)
                                    {
                                        result.Data.SelectedMaxCount = (int)Math.Min(result.Data.SelectedMaxCount, tempC);
                                    }
                                    else
                                    {
                                        result.Data.SelectedMaxCount = (int)tempC;
                                    }
                                    ListTipsTempPrefix.Clear();
                                    ListTipsTempPrefix.Append(",每单可使用" + result.Data.SelectedMaxCount + "张券");
                                }
                                result.Data.PanelTips = PanelTipsTemp.Append(ListTipsTempPrefix).ToString();
                            }
                        }
                    }
                    else
                    {
                        ListTipsTemp.Append($"金额不满足使用条件");
                    }
                }
                else
                {
                    result.Data.IsShow = false;
                }
                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : (ListTipsTemp.Length > 0 ? ListTipsTemp.ToString() : "无券可用");
                result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && couponConfig.IsIntellegent;
                result.Data.IntellegentType = 3;
                var temp = new
                {
                    canExceed = true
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
        /// 核销积分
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
                    var couponConfig = await redutionCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (couponConfig == null || couponConfig.RCRightList == null || couponConfig.RCRightList.Count == 0)
                    {
                        result.Code = 0;
                        result.Message = "券规则配置不存在";
                        return result;
                    }
                    List<string> rightsIdList = rightIds.Split(',').ToList();
                    var ruleIDList = couponConfig.RCRightList.Select(x => x.CouponRuleID).ToList();
                    //验证券优惠金额和补差金额
                    var couponListRes = await GetUserCouponList(request.MallID, request.UID, new List<long> { order.ShopID }, ruleIDList);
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
                        // 验证每单限制
                        var myCouponListFirst = myCouponList.First();
                        var tempModel = couponConfig.RCRightList.First(x => x.CouponRuleCode == myCouponListFirst.RuleNo);
                        if (tempModel.CouponLimitType == 2 && rightsIdList.Count > tempModel.CouponUseNumber)
                        {
                            result.Code = 0;
                            result.Message = "券数量已超过每单使用上限";
                            return result;
                        }
                        if (myCouponListFirst.Deductible.HasValue)
                        {
                            var tempC = Math.Floor(order.PartInDiscountAmount / (myCouponListFirst.Deductible.Value * 100));
                            if (rightsIdList.Count > tempC)
                            {
                                result.Code = 0;
                                result.Message = "券数量已超过每满使用上限";
                                return result;
                            }
                        }
                       
                        // 金额、补差校验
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
                            if (couponConfig.EnableAllowance)
                            {
                                if (item.IsCompensation)
                                {
                                    totalAllowanceAmount += (int)Math.Round(item.Subsidy * 100);
                                }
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
                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();                  
                    rightsIdList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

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
        /// 回滚积分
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
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        private async Task _Delay(PaymentOrder order)
        {
            if (order != null && order.MemberInfo?.Mobile == "15901996270" && order.PaymentAmount == 315)
            {
                await Task.Delay(5000);
            }
        }

        private async Task _Delay1(PaymentOrder order)
        {
            if (order != null && order.MemberInfo?.Mobile == "15901996270" && order.PaymentAmount == 325)
            {
                await Task.Delay(5000);
            }
        }

        private async Task _Delay2(PaymentOrder order)
        {
            if (order != null && order.MemberInfo?.Mobile == "15901996270" && order.PaymentAmount == 335)
            {
                await Task.Delay(5000);
            }
        }

        private async Task _Delay3(PaymentOrder order)
        {
            if (order != null && order.MemberInfo?.Mobile == "15901996270" && order.PaymentAmount == 345)
            {
                await Task.Delay(5000);
            }
        }
    }
}
