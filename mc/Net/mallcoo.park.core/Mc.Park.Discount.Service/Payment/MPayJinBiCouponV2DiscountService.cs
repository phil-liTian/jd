using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.Client;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.MallcooPay.Entity;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Service;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 买单 金币乐园券优惠(mallid：11470)
    /// 通过传入商场用户手机号换取11470对应UID，从而使用该UID下的代金券
    /// </summary>
    public class MPayJinBiCouponV2DiscountService : MPayServiceBase, IDiscountService
    {
        public MPayJinBiCouponV2DiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 指定mallid 11470
        /// </summary>
        private long DZMallID { get; set; } = 11470;

        private string DZMallName { get; set; } = "积分乐园";

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;

            try
            {
                if (string.IsNullOrWhiteSpace(request.Mobile))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                // 配置信息
                var couponConfig = await goldGardenCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                if (couponConfig == null || !(couponConfig != null && couponConfig.CouponRules?.Count > 0))
                {
                    result.Code = 0;
                    result.Message = "券规则配置不存在";
                    return result;
                }
                if (ConfigUtil.EnvironmentType == 0)
                {
                    DZMallID = 10008;
                }
                UserCModel userCModel = null;
                try
                {
                    var user = await APIClient.GetInstance.GetUserAsync
                                (new UserGetRequest()
                                {
                                    MallID = DZMallID,
                                    Mobile = request.Mobile
                                });
                    if (!(user.Code == 1 && user.Data != null && user.Data.Status == Mall.Enum.Status.Normal))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = $"用户信息不存在{request.Mobile}";
                        return result;
                    }
                    userCModel = user.Data;
                }
                catch (Exception)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = $"用户信息不存在{request.Mobile}";
                    return result;
                }
                if (userCModel == null)
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = $"用户信息不存在{request.Mobile}";
                    return result;
                }
                long UID_Need = userCModel.ID;

                var validRes = await GetCouponLimit(couponConfig, request.MallID, request.UID);
                if (validRes.Code != 1)
                {
                    if (validRes.Code == 1159)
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

                GoldGardenCouponLimitSetCopy couponLimitSet = validRes.Data;
                long shopID = 0;
                try
                {
                    if (!string.IsNullOrEmpty(request.ExtendFields))
                    {
                        var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                        shopID = (long)extend["ShopID"];
                    }
                }
                catch (Exception)
                {
                }

                List<string> RuleNos = new List<string>();
                #region 组装券编号
                couponConfig.CouponRules.ForEach(item =>
                {
                    if (string.IsNullOrWhiteSpace(item.ShopIDs))
                    {
                        RuleNos.Add(item.CouponNo);
                    }
                    else
                    {
                        List<string> shopIDs = item.ShopIDs.Split(',').ToList();
                        if (shopIDs.Contains(shopID.ToString()))
                        {
                            RuleNos.Add(item.CouponNo);
                        }
                    }
                });
                #endregion
                
                if (RuleNos.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "券规则配置不存在";
                    return result;
                }

                var couponListRes = await GetUserCouponList(DZMallID, UID_Need);
                if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                    return result;
                }

                if (couponListRes.Data != null)
                {
                    var listTempNow = couponListRes.Data.Where(x => RuleNos.Contains(x.RuleNo)).ToList();
                    if (listTempNow?.Count > 0)
                    {
                        foreach (var item in listTempNow.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                        {
                            //item.Type //1|代金券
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
                }
                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无券可用";
                if (couponLimitSet.CouponUseNumber != 0 && couponLimitSet.LimitType != 0)
                {
                    result.Data.PanelTips = (couponLimitSet.LimitType == 2 ? "每日" : "每次") + "可使用" + couponLimitSet.CouponUseNumber + "张券";
                    result.Data.SelectedMaxCount = couponLimitSet.LeftCount;
                }
                result.Data.IsShow = result.Data.RightsList.Count > 0; //展示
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
        private async Task<Coupon.API.ContractModel.APIResponse<List<GetMyCouponListModel>>> GetUserCouponList(long mallID, long uid)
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
               // JoinShopIDList = shopIdList,
               //CVRIDList = ruleIds,
                //Verification = CouponCenter.Enum.VerificationType.ShopVerification,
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
                    var couponConfig = await goldGardenCouponRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (couponConfig == null || !(couponConfig != null && couponConfig.CouponRules?.Count > 0))
                    {
                        result.Code = 0;
                        result.Message = "券规则配置不存在";
                        return result;
                    }
                    if (ConfigUtil.EnvironmentType == 0)
                    {
                        DZMallID = 10008;
                    }
                    UserCModel userCModel = null;
                    try
                    {
                        var user = await APIClient.GetInstance.GetUserAsync
                                    (new UserGetRequest()
                                    {
                                        MallID = DZMallID,
                                        Mobile = request.Mobile
                                    });
                        if (!(user.Code == 1 && user.Data != null && user.Data.Status == Mall.Enum.Status.Normal))
                        {
                            result.Code = CodeEnum.ParamsError.GetValue();
                            result.Message = $"用户信息不存在{request.Mobile}";
                            return result;
                        }
                        userCModel = user.Data;
                    }
                    catch (Exception)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = $"用户信息不存在{request.Mobile}";
                        return result;
                    }
                    if (userCModel == null)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = $"用户信息不存在{request.Mobile}";
                        return result;
                    }
                    long UID_Need = userCModel.ID;

                    var validRes = await GetCouponLimit(couponConfig, request.MallID, request.UID);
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
                    if (curCouponLimit.LimitType != 0 && useInfoList.Count > curCouponLimit.CouponUseNumber)
                    {
                        result.Code = 0;
                        result.Message = "每次使用张数超出";
                        return result;
                    }

                    //验证券优惠金额和补差金额
                    List<string> RuleNos = new List<string>();
                    #region 组装券编号
                    couponConfig.CouponRules.ForEach(item =>
                    {
                        if (string.IsNullOrWhiteSpace(item.ShopIDs))
                        {
                            RuleNos.Add(item.CouponNo);
                        }
                        else
                        {
                            List<string> shopIDs = item.ShopIDs.Split(',').ToList();
                            if (shopIDs.Contains(order.ShopID.ToString()))
                            {
                                RuleNos.Add(item.CouponNo);
                            }
                        }
                    });
                    #endregion
                    var couponListRes = await GetUserCouponList(DZMallID, UID_Need);
                    if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                    {
                        result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                        result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                        return result;
                    }
                    if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponListRes.Data != null)
                    {
                        var listTempNow = couponListRes.Data.Where(x => RuleNos.Contains(x.RuleNo)).ToList();
                        if (!(listTempNow?.Count > 0))
                        {
                            result.Code = 0;
                            result.Message = "1.券码未完全匹配";
                            return result;
                        }
                        var intersect = couponListRes.Data.Select(x => x.VCode).Intersect(rightsIdList).ToList();
                        if (intersect.Count != rightsIdList.Count)
                        {
                            result.Code = 0;
                            result.Message = "2.券码未完全匹配";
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
                        MallID = DZMallID,
                        MallName = order.MallName,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                        IsAllSuccess = true,
                        OperatorID = UID_Need,
                        OperatorName = "买单",//核销商场名称
                        UseInfoList = useInfoList,
                        //UseShopID = order.ShopID,
                        //UseShopName = order.ShopName,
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
                            dzCouponUseInfoRepo.InsertAsync(new DZCouponUseInfo(order.MallID, order.ShopID, request.UID, request.Mobile, couponCode: x)));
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
                if (ConfigUtil.EnvironmentType == 0)
                {
                    DZMallID = 10008;
                }
                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                    rightModel.RightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = DZMallID, VCode = x, CancelDesc = "业务流程失败撤销" }));

                    var couponPostResponse = await CouponService.CouponRollBack(request.UID, "买单", CouponCenter.Enum.CouponChangeChannelV2.MallcooPay, couponInfoList);
                    result.Code = couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;

                    if (result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                                dzCouponUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.CouponCode == x));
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

        private class GoldGardenCouponLimitSetCopy
        {
            /// <summary>
            /// 使用数量限制。0不限制 1每单可用券限制数量X张   2每天可用券限制多少张
            /// </summary>
            public int LimitType { get; set; }
            /// <summary>
            /// 券使用限制 使用张数
            /// </summary>
            public int CouponUseNumber { get; set; }

            /// <summary>
            /// 剩余数量
            /// </summary>
            public int LeftCount { get; set; }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="couponConfig"></param>
        /// <param name="mallID"></param>
        /// <param name="uid">因为订单是原商场UID，此处也用原商场UID</param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel<GoldGardenCouponLimitSetCopy>> GetCouponLimit(GoldGardenCouponRightsSet couponConfig, long mallID, long uid)
        {
            DiscountService.ContractModel.ResponseModel<GoldGardenCouponLimitSetCopy> result = new DiscountService.ContractModel.ResponseModel<GoldGardenCouponLimitSetCopy>()
            {
                Message = Code.CodeEnum.NoConfigInfo.GetDesc(),
                Code = Code.CodeEnum.NoConfigInfo.GetValue(),
                Data = new GoldGardenCouponLimitSetCopy()
            };

            var goldGardenCouponLimitSet = couponConfig.GoldGardenCouponLimitSet;
            if (goldGardenCouponLimitSet != null)
            {
                if (goldGardenCouponLimitSet.LimitType == 2)
                {
                    var curLimit = await dzCouponUseInfoRepo.GetCouponUseNumber(mallID, uid, DateTime.Now);
                    if (goldGardenCouponLimitSet.CouponUseNumber <= curLimit)
                    {
                        result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                        result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                        return result;
                    }
                    result.Data.LeftCount = goldGardenCouponLimitSet.CouponUseNumber - (int)curLimit;
                }
                else
                {
                    result.Data.LeftCount = goldGardenCouponLimitSet.CouponUseNumber;
                }
                result.Data.CouponUseNumber = goldGardenCouponLimitSet.CouponUseNumber;
                result.Data.LimitType = goldGardenCouponLimitSet.LimitType;
                result.Code = 1;
            }
            return result;
        }

    }
}
