using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CouponCenter.Enum;
using Mc.Discount.Service.ContractModel;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
//using Mc.Park.DiscountService.ContractModel;
using MongoDB.Driver;
//using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class ActivityPreferentialService
    {
        #region 仓储 
        /// <summary>
        /// 券权益
        /// </summary>
        private readonly CouponRightsSetRepo couponRightSetRep;
        /// <summary>
        /// 券使用权益
        /// </summary>
        private readonly CouponUseInfoRepo useCouponReop;
        /// <summary>
        /// 活动订单
        /// </summary>
        private readonly PromotionOrderRepo orderRepo;
        /// <summary>
        /// 活动配置
        /// </summary>
        private readonly PromotionRepo activityRepo;
        /// <summary>
        /// 每次最多处理数量
        /// </summary>
        private const int maxCountPerTime = 50;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityPreferentialService(CouponRightsSetRepo couponRightSetRep, CouponUseInfoRepo useCouponReop,
            PromotionOrderRepo orderRepo, PromotionRepo activityRepo)
        {
            this.couponRightSetRep = couponRightSetRep;
            this.useCouponReop = useCouponReop;
            this.orderRepo = orderRepo;
            this.activityRepo = activityRepo;
        }
        #endregion

        #region 查询券权益信息
        /// <summary>
        /// 查询券权益信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            #region 参数不存在
            if (request == null || request.MallID <1 || request.UID < 1 )
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion
            #region 赋默认值
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;
            #endregion

            #region 取活动ID
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = 0;
                result.Message = "业务参数[PromotionID]为空";
                return result;
            }
            var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
            long activityID = (long)extend["PromotionID"];
            #endregion

            #region 查询订单信息
            var order = await activityRepo.GetActivity(activityID);
            if (order == null || order.ID == 0)
            {
                result.Code = Code.CodeEnum.ActivityOrderNotExist.GetValue();
                result.Message = Code.CodeEnum.ActivityOrderNotExist.GetDesc();
                return result;
            }
            if(order.PayType!= PromotionPayType.AllMoney && order.PayType != PromotionPayType.Mixed)
            {
                result.Code = 0;
                result.Message = "订单不需要使用金额支付";
                return result;
            }
            #endregion

            #region 查询商场是否有配置优惠核心券权益
            var couponConfig = await couponRightSetRep.GetByMallID(request.MallID);
            if(couponConfig == null || couponConfig.ID < 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "活动未配置券优惠规则";
                return result;
            }
            #endregion

            #region 查询优惠核心配置状态
            var discountInfo = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.GetDSInfo(new Mc.Park.DiscountCore.ContractModel.GetDiscountSettingListRequest() { MallID = request.MallID, BusiType = 3, IsOpen = true });
            if (discountInfo.Code != 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = discountInfo.Message;
                return result;
            }
            if(discountInfo.Data?.Count < 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心未配置活动优惠规则";
                return result;
            }
            var couponConfigEn = discountInfo.Data.Find(x =>!string.IsNullOrEmpty(x.BackUrl) && x.BackUrl.Equals("PpreferentialConfig/CouponDeduction"));
            if(couponConfigEn == null)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心未配置活动券优惠规则";
                return result;
            }
            if (!couponConfigEn.IsOpen)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心活动券优惠规则未开启";
                return result;
            }
            if(couponConfigEn.Status != 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心活动券优惠非正常状态";
                return result;
            }
            #endregion

            try
            {
                var validRes = await Validate(couponConfig, request.MallID, request.UID);
                if (validRes.Code != 1)
                {
                    if (validRes.Code == Code.CodeEnum.NotUseCoupon.GetValue())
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
                var couponListRes = await GetUserCouponList(request.MallID, request.UID);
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
                if (couponConfig.CouponLimitType != 0)
                {
                    result.Data.PanelTips = couponConfig.CouponLimitType == 1
                        ? "每日可使用" + couponConfig.CouponUseNumber + "张券"
                        : "每次可使用" + couponConfig.CouponUseNumberEverytime + "张券";
                    result.Data.SelectedMaxCount = couponConfig.CouponLimitType == 1
                        ? (couponConfig.CouponUseNumber - (int)count < 0 ? 0 : couponConfig.CouponUseNumber - (int)count)
                        : couponConfig.CouponUseNumberEverytime;
                }
                result.Data.IsIntellegent = couponConfig.IsIntellegent;
                result.Data.IntellegentType = 3;
                var temp = new
                {
                    canExceed = true
                };
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
            }catch
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }

            return result;
        }

        #endregion

        #region 使用券权益
        /// <summary>
        /// 使用券权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public async Task<DeductStandardRightsResponse> UseDiscounts(ActivitySignRequest request,PromotionOrder order)
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            if(string.IsNullOrEmpty(request.BusinessID))
            {
                result.Code = 0;
                result.Message = "订单ID不能为空";
                return result;
            }
            var orderId = 0l;
            if(!Int64.TryParse(request.BusinessID,out orderId))
            {
                result.Code = 0;
                result.Message = "请传入正确的订单ID";
                return result;
            }
            var order = await orderRepo.GetAsync(Convert.ToInt64(request.BusinessID));
            
            if (order.PayType != PromotionPayType.AllMoney && order.PayType != PromotionPayType.Mixed)
            {
                result.Code = 0;
                result.Message = "订单不需要使用金额支付";
                return result;
            }
            var activityEn = await activityRepo.GetActivityById(order.PromotionID);
            if(activityEn == null || activityEn.ID < 1)
            {
                result.Code = 0;
                result.Message = "活动不存在";
                return result;
            }
            #region 查询商场是否有配置优惠核心券权益
            var couponConfig = await couponRightSetRep.GetByMallID(request.MallID);
            if (couponConfig == null || couponConfig.ID < 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "活动未配置券优惠规则";
                return result;
            }
            #endregion

            #region 查询优惠核心配置状态
            var discountInfo = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.GetDSInfo(new Mc.Park.DiscountCore.ContractModel.GetDiscountSettingListRequest() { MallID = request.MallID, BusiType = 3, IsOpen = true });
            if (discountInfo.Code != 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = discountInfo.Message;
                return result;
            }
            if (discountInfo.Data?.Count < 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心未配置活动优惠规则";
                return result;
            }
            var couponConfigEn = discountInfo.Data.Find(x => x.BackUrl.Equals("PpreferentialConfig/CouponDeduction"));
            if (couponConfigEn == null)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心未配置活动券优惠规则";
                return result;
            }
            if (!couponConfigEn.IsOpen)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心活动券优惠规则未开启";
                return result;
            }
            if (couponConfigEn.Status != 1)
            {
                result.Code = CodeEnum.ActivityCouponSet.GetValue();
                result.Message = "优惠核心活动券优惠非正常状态";
                return result;
            }
            var count = 0l;
            if(couponConfig.CouponLimitType == 2)
            {
                #region 每次
                if(!string.IsNullOrEmpty(request.RightID))
                {
                    if(couponConfig.CouponUseNumberEverytime < request.RightID.Split(',').Length)
                    {
                        result.Code = CodeEnum.ActivityCouponSet.GetValue();
                        result.Message = "券每次使用张数不能大于配置的限制值";
                        return result;
                    }
                }
                #endregion
            }else if (couponConfig.CouponLimitType == 1)
            {
                #region 每天
                var validRes = await Validate(couponConfig, request.MallID, request.UID);
                if (validRes.Code != 1)
                {
                    result.Code = (int)validRes.Code;
                    result.Message = validRes.Message;
                    return result;
                }
                count = validRes.Data;
                #endregion
            }
            #endregion

            string rightIds = request.RightID;
            double amount = request.Amount;
            if (!string.IsNullOrEmpty(rightIds))
            {
                var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                List<string> rightsIdList = rightIds.Split(',').ToList();
                rightsIdList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));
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
                var couponListRes = await GetUserCouponList(request.MallID, request.UID);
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
                    foreach (var item in myCouponList)
                    {
                        if (item.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                        {
                            if (item.Deductible.HasValue && item.Deductible.Value * 100 > Convert.ToInt32(double.Parse(order.Amount.ToString())*100))
                            {
                                result.Code = 0;
                                result.Message = "抵扣条件未达到";
                                return result;
                            }
                            totalReduceMoney += (int)Math.Round(item.ReduceMoney.Value * 100);

                        }
                    }
                    if (amount > totalReduceMoney)
                    {
                        result.Code = 0;
                        result.Message = "减免金额超出";
                        return result;
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = "券系统异常";
                    return result;
                }
                var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                {
                    MallID = request.MallID,
                    MallName = string.IsNullOrEmpty(activityEn.MallName)?"活动使用优惠核销": activityEn.MallName,
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                    IsAllSuccess = true,
                    OperatorID = request.UID,
                    OperatorName = "活动优惠核心",//核销商场名称
                    UseInfoList = useInfoList,
                    OrderNo = order.OrderNo,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                });
                result.Code = (int)couponPostResponse.Code;
                result.Message = couponPostResponse.Message;
                if (result.Code == 1)
                {
                    rightsIdList.ForEach(x =>
                        useCouponReop.InsertAsync(new CouponUseInfo(order.MallID, order.PromotionID, order.UserID, couponCode: x)));

                    //await orderRepo.ModifyActivityConfig(id: order.ID, orderRecord: request.OrderRecord, rightsID: request.RightID, amount: decimal.Parse((request.Amount/100).ToString("0.##")));

                }
            }
            else
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = $"订单优惠项{request.OrderRecord}为空";
                return result;
            }
            return result;
        }
       
        #endregion

        #region 回滚权益
        /// <summary>
        /// 回滚权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public async Task<RollbackStandardRightsResponse> RollbackDiscounts(PromotionOrder order)
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse() { Code = 0 };
            if (string.IsNullOrEmpty(request.BusinessID))
            {
                result.Code = 0;
                result.Message = "订单ID不能为空";
                return result;
            }
            var orderId = 0l;
            if (!Int64.TryParse(request.BusinessID, out orderId))
            {
                result.Code = 0;
                result.Message = "请传入正确的订单ID";
                return result;
            }
            var order = await orderRepo.GetAsync(Convert.ToInt64(request.BusinessID));
            try
            {
                if (!string.IsNullOrEmpty(order.OrderRecord) && !string.IsNullOrEmpty(order.OrderRightsID) && order.BenefitAmout > 0)
                {
                    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                    order.OrderRightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = order.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));
                    var couponPostResponse = await CouponRollBack(order.UserID, "活动优惠核心", CouponCenter.Enum.CouponChangeChannelV2.Activity, couponInfoList);
                    result.Code = couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;

                    if (result.Code == 1)
                    {
                        order.OrderRightsID.Split(',').ToList().ForEach(x =>
                                useCouponReop.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UserID && u.CouponCode == x));
                    }
                }
            }
            catch(Exception ex)
            {
                result.Code = Code.CodeEnum.TimeOut.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        #endregion

        #region 内部方法
        #region 判断权益是否超出使用权益次数
        private async Task<Park.DiscountCore.ContractModel.ResponseModel<long>> Validate(CouponRightsSet couponConfig, long mallID,long uid)
        {
            Park.DiscountCore.ContractModel.ResponseModel<long> result = new Park.DiscountCore.ContractModel.ResponseModel<long> { Code = 1 };
            if (couponConfig.CouponLimitType == 1 && couponConfig.CouponUseNumber > 0)
            {
                var count = await useCouponReop.GetCouponUseNumber(mallID, uid, DateTime.Now);
                result.Data = count;
                if (count >= couponConfig.CouponUseNumber)
                {
                    result.Code = Code.CodeEnum.NotUseCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseCoupon.GetDesc();
                    return result;
                }
            }
            else
            {
                result.Data = 0;
            }

            return result;
        }
        #endregion

        #region 获取券中心我可用的券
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
                Verification = CouponCenter.Enum.VerificationType.MallVerification,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                PlatformTypeList = new List<CouponCenter.Enum.PlatformType>() { CouponCenter.Enum.PlatformType.Mallcoo }
            });
            return couponListRes;

        }
        #endregion

        #region 回滚券
        private async Task<InvoiceCenter.ClientApp.Service.ContractModel.ResponseModel> CouponRollBack(long UID, string ChangePeople, CouponChangeChannelV2 couponChangeChannelV2
            , List<CouponInfo_CancelVerifiParam> couponInfoList, CouponChangePlatformV2 couponChangePlatformV2 = CouponChangePlatformV2.Web)
        {
            InvoiceCenter.ClientApp.Service.ContractModel.ResponseModel res = new InvoiceCenter.ClientApp.Service.ContractModel.ResponseModel();

            if (couponInfoList?.Count > 0)
            {
                if (couponInfoList.Count <= 50)
                {
                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
                    {
                        ChangeChannel = couponChangeChannelV2,
                        ChangePlatform = couponChangePlatformV2,
                        ChangePeopleID = UID,
                        ChangePeople = ChangePeople,
                        CouponInfoList = couponInfoList,
                    });
                    res.Code = (int)couponPostResponse.Code;
                    res.Message = couponPostResponse.Message;
                }
                else
                {
                    var totalCount = couponInfoList.Count;
                    var count = totalCount / maxCountPerTime + (totalCount % maxCountPerTime == 0 ? 0 : 1);
                    bool isTrue = true;
                    StringBuilder sbString = new StringBuilder();
                    List<CouponInfo_CancelVerifiParam> hasSuc = new List<CouponInfo_CancelVerifiParam>();
                    for (int i = 1; i <= count && isTrue; i++)
                    {
                        var maxCount = Math.Min(maxCountPerTime, (totalCount - (i - 1) * maxCountPerTime));
                        var nList = couponInfoList.GetRange((i - 1) * maxCountPerTime, maxCount);
                        var tempRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
                        {
                            ChangeChannel = couponChangeChannelV2,
                            ChangePlatform = couponChangePlatformV2,
                            ChangePeopleID = UID,
                            ChangePeople = ChangePeople,
                            CouponInfoList = nList,
                        });
                        if (tempRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            hasSuc.AddRange(nList);
                        }
                        else if (tempRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.StateNotUseException)
                        {

                        }
                        else
                        {
                            isTrue = false;
                            sbString.AppendFormat($"{tempRes.Message}");
                        }
                    }

                    res.Code = isTrue ? 1 : -1;
                    res.Message = sbString.ToString();
                }
            }
            return res;
        }
        #endregion
        #endregion
    }
}
