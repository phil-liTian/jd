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
    /// 买单 券权益
    /// 目前只接入 代金券
    /// </summary>
    //[ParameterCheck(false)]
    public class MPayCouponDiscountService : MPayServiceBase, IDiscountService
    {
        public MPayCouponDiscountService(long mallID)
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
                var couponConfig = await couponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                if (couponConfig == null)
                {
                    result.Code = 0;
                    result.Message = "券规则配置不存在";
                    return result;
                }
                var validRes = await Validate(couponConfig, request.MallID, shopID, request.UID);
                if (validRes.Code != 1)
                {
                    if (validRes.Code == Code.CodeEnum.NotUseParkCoupon.GetValue())
                    {
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.ListTips = "您已享受过优惠了";
                        result.Data.RightsList.Add(new RightsModel());
                    }
                    result.Code = (int)validRes.Code;
                    result.Message = validRes.Message;
                    return result;
                }

                var count = validRes.Data;
                result.Data.IsShow = true;//展示
                var couponListRes = await GetUserCouponList(request.MallID, request.UID, new List<long> { shopID });
                if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                    return result;
                }

                if (couponListRes.Data != null)
                {
                    var listWait = couponListRes.Data;
                    // 需要排除每满券
                    var couponConfigD = await redutionCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (couponConfigD != null && couponConfigD.RCRightList?.Count > 0)
                    {
                        var ruleNoList = couponConfigD.RCRightList.Select(x => x.CouponRuleCode).ToList();
                        listWait = listWait.Where(x => !ruleNoList.Contains(x.RuleNo)).ToList();
                    }

                    foreach (var item in listWait.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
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
                            if (item.Deductible.HasValue)
                            {
                                m.ThresholdAmount = (int)item.Deductible.Value * 100;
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
                }
                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无券可用";
                if (couponConfig.CouponLimitType != 0)
                {
                    result.Data.PanelTips = couponConfig.CouponLimitType == 1
                        ? "每日可使用" + couponConfig.CouponUseNumber + "张券"
                        : "每次可使用" + couponConfig.CouponUseNumberEverytime + "张券";
                    result.Data.SelectedMaxCount = couponConfig.CouponLimitType == 1
                        ? (couponConfig.CouponUseNumber - (int)count < 0 ? 0 : couponConfig.CouponUseNumber - (int)count)
                        : couponConfig.CouponUseNumberEverytime;
                }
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
        private async Task<Coupon.API.ContractModel.APIResponse<List<GetMyCouponListModel>>> GetUserCouponList(long mallID, long uid, List<long> shopIdList)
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
                    var couponConfig = await couponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (couponConfig == null)
                    {
                        result.Code = 0;
                        result.Message = "券规则配置不存在";
                        return result;
                    }
                    var validRes = await Validate(couponConfig, order.MallID, order.ShopID, order.UID);
                    if (validRes.Code != 1)
                    {
                        result.Code = (int)validRes.Code;
                        result.Message = validRes.Message;
                        return result;
                    }

                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    List<string> rightsIdList = rightIds.Split(',').ToList();
                    rightsIdList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    var count = validRes.Data;
                    if (couponConfig.CouponLimitType == 1 && useInfoList.Count + count > couponConfig.CouponUseNumber)
                    {
                        result.Code = 0;
                        result.Message = "每日使用张数超出";
                        return result;
                    }
                    if (couponConfig.CouponLimitType == 2 && useInfoList.Count > couponConfig.CouponUseNumberEverytime)
                    {
                        result.Code = 0;
                        result.Message = "每次使用张数超出";
                        return result;
                    }
                    //验证券优惠金额和补差金额
                    var couponListRes = await GetUserCouponList(request.MallID, request.UID, new List<long> { order.ShopID });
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

                        var listWait = couponListRes.Data.Where(x => rightsIdList.Contains(x.VCode)).ToList();
                        // 需要排除每满券
                        var couponConfigD = await redutionCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                        if (couponConfigD != null && couponConfigD.RCRightList?.Count > 0)
                        {
                            var ruleNoList = couponConfigD.RCRightList.Select(x => x.CouponRuleCode).ToList();
                            var tempIntersect = listWait.Select(x => x.RuleNo).Distinct().Intersect(ruleNoList).ToList();
                            if (tempIntersect?.Count > 0)
                            {
                                result.Code = 0;
                                result.Message = "券模板未完全匹配";
                                return result;
                            }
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

        private async Task<DiscountService.ContractModel.ResponseModel<long>> Validate(CouponRightsSet couponConfig, long mallID, long shopID, long uid)
        {
            DiscountService.ContractModel.ResponseModel<long> result = new DiscountService.ContractModel.ResponseModel<long> { Code = 1 };
            if (couponConfig.CouponLimitType == 1 && couponConfig.CouponUseNumber > 0)
            {
                var count = await couponUseInfoRepo.GetCouponUseNumber(mallID, shopID, uid, DateTime.Now);
                result.Data = count;
                if (count >= couponConfig.CouponUseNumber)
                {
                    result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                    return result;
                }
            }
            else
            {
                result.Data = 0;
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
