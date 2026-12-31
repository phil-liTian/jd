using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// IGC停车优惠--积分使用
    /// </summary>
    [ParameterCheck(false)]
    public class IGCParkBonusDiscountService : BaseDiscountService, IDiscountService
    {
        /// <summary>
        /// 实现接口
        /// </summary>
        /// <param name="mallID"></param>
        public IGCParkBonusDiscountService(long mallID)
        {
            MallID = mallID;
        }
        public long MallID { get; set; }


        #region 查询优惠
        /// <summary>
        /// 查询优惠
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 1;
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #region 查询车场是否存在
            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            #endregion

            try
            {
                #region 查询优惠使用上限规则是否存在 不存在时暂定不限制
                var discountRule = await igcDiscountRuleRepo.GetDiscountRule(mallID: request.MallID, parkID: request.ParkID);
                if (discountRule == null)
                {
                    // 由于是每日，所以最多也就24个小时
                    discountRule = new IGCDiscountRule()
                    {
                        WorkDayHourLimit = 24,
                        HolidayHourLimit = 24,
                        IsIntellegent = false
                    };
                }
                #endregion

                #region 查询积分规则
                var discountBonusRule=await igcDiscountBonusRuleRepo.GetDiscountBonusRule(mallID: request.MallID, parkID: request.ParkID);
                if(discountBonusRule == null || discountBonusRule.ID < 1 || discountBonusRule.BonusRuleList ==null || discountBonusRule.BonusRuleList.Count < 1)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "未配置商场积分优惠规则";
                    return result;
                }
                #endregion

                if(request.Bonus < 1)
                {
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = "您没有积分兑换优惠";
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }

                #region 判断当前是不是工作日
                // 根据停车时长计算需抵扣时长
                int diductionHour = (int)Math.Ceiling((decimal)request.ParkingMinutes / 60); // 停车时长(按整小时算，向上取整)
                // 积分可抵扣时长(小时)
                int bonusDiductionHour = 0;

                ValidateDateRange validateDateRange = new ValidateDateRange();
                // 是否工作日
                bool isWorkDay = await validateDateRange.IsWordDay();
                // 获取每天最多可使用券与积分数量限制，工作日取工作日限制，非工作日取非工作日限制
                var maxCouponNum = isWorkDay ? discountRule.WorkDayHourLimit : discountRule.HolidayHourLimit;
                // 还需抵扣时长

                #endregion

                #region 查询通过 Identify(写死Identify="igc_custommade") 此优惠规则 当天用户使用了多少次
                var useCount = await dzDiscountUseInfoRepo.GetUserUseDiscountCount(mallID: request.MallID, parkID: request.ParkID, userID: request.UID,
                                                                                   createDate: DateTime.Now.Date.ToString("yyyy-MM-dd"));

                #region 已使用的优惠时间大于等于优惠配置的最大时间
                if (useCount >= maxCouponNum)
                {
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                    result.Message = Code.CodeEnum.DayUseLimit.GetDesc();
                    return result;
                }
                #endregion

                #region 查询用户可用的停车券
                // TODO:标准版停车券接入
                var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                    CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ParkingTicket },
                    UseState = CouponCenter.Enum.UseCouponState.Normal,
                    SearchType = 2,
                    MinID = 0,
                    PageSize = 200
                });
                if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc() + "|查停车券";
                    return result;
                }
                if (couponList.Data != null && couponList.Data.Count > 0)
                {
                    // 最多使用券数量
                    var canUserCouponCountLimit = diductionHour > (maxCouponNum - (int)useCount) ? (maxCouponNum - (int)useCount) : diductionHour;
                    // 查询用户可以抵扣的券
                    var canUserCouponList = couponList.Data.OrderBy(x => x.OverdueTime).Take(canUserCouponCountLimit).ToList();
                    // 如果已经使用的小时数+券使用的小时数 大于等于最大可使用数 则不能使用积分优惠了
                    #region 券可全部抵扣完成，不需要使用积分抵扣了 
                    if (useCount + canUserCouponList.Count >= maxCouponNum)
                    {
                        result.Data.IsShow = false;
                        result.Data.Status = false;
                        result.Data.ListTips = "已达当日最大优惠";
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                    #endregion 
                    //// 由于是一张券一小时，所以可以直接计算  若需要抵扣时长小于等于返回的券数量
                    /// 当日还可抵扣的最大时长 = 最大可抵扣时长 - (当日已经抵扣的 + 券抵扣的)
                    var dayDiductionHour = maxCouponNum - ((int)useCount + canUserCouponList.Count);
                    ///  积分抵扣时长 = 积分需要抵扣时长 > 当日还可抵扣时长 ? 当日还可抵扣时长 : 需要抵扣时长
                    bonusDiductionHour = (diductionHour - canUserCouponList.Count) > dayDiductionHour ? dayDiductionHour : (diductionHour - canUserCouponList.Count);
                }
                else
                {
                    #region 没有可用的停车券了 直接使用积分抵扣 计算需要积分抵扣的时长
                    // 当日还可抵扣时长 = 最大可抵扣时长 - 当日已使用时长
                    var dayDiductionHour = maxCouponNum - (int)useCount;
                    // 积分抵扣时长 = 停车时长 > 当日可抵扣时长 ？ 当日可抵扣时长 ： 停车时长
                    bonusDiductionHour = diductionHour > dayDiductionHour ? dayDiductionHour : diductionHour;
                    #endregion
                }
                if(bonusDiductionHour < 1)
                {
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = "不需要积分抵扣";
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
                #region 查询用户可使用积分 返回规则小于等于用户积分的规则列表并已减少时间倒序
                var bonusRuleList = discountBonusRule.BonusRuleList.FindAll(x => x.UseBonus <= request.Bonus && x.ReductionHour <= bonusDiductionHour);
                if(bonusRuleList != null && bonusRuleList.Count > 0)
                {
                    bonusRuleList = bonusRuleList.OrderByDescending(x => x.ReductionHour).ToList();
                    foreach (var item in bonusRuleList)
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.UseBonus.ToString();                        
                        m.Amount = 0;
                        m.Minutes = item.ReductionHour*60;// 当作小时使用
                        m.RightsType = 1;
                        m.RightsName = string.Format("{0}积分抵扣{1}小时", item.UseBonus, item.ReductionHour);
                        result.Data.RightsList.Add(m);
                    }
                    result.Data.RightsList[0].IsIntellegent = discountBonusRule.IsIntellegent;
                    result.Data.PanelTips = $"最高选用{bonusRuleList[0].ReductionHour}小时积分抵扣";
                    result.Data.ListTips = $"您可使用积分抵扣{bonusRuleList[0].ReductionHour}小时停车优惠";
                }
                else
                {
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = "您积分不够兑换优惠";
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
                #endregion

                result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && discountBonusRule.IsIntellegent;
                #endregion

                #endregion
                result.Data.IntellegentType = 2;
                //result.Data.SelectedMaxCount = 1;
                result.Data.IsShow = true;
                result.Data.Status = result.Data.RightsList.Count > 0;
            }
            catch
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

        #region 使用优惠
        /// <summary>
        /// 使用优惠
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && minutes > 0)
                {
                    try
                    {

                        #region 查询车场是否存在
                        var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                        if (park == null)
                        {
                            result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                            result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                            return result;
                        }
                        #endregion

                        #region 查询优惠使用上限规则是否存在 不存在时暂定不限制
                        var discountRule = await igcDiscountRuleRepo.GetDiscountRule(mallID: request.MallID, parkID: request.ParkID);
                        if (discountRule == null)
                        {
                            // 由于是每日，所以最多也就24个小时
                            discountRule = new IGCDiscountRule()
                            {
                                WorkDayHourLimit = 24,
                                HolidayHourLimit = 24,
                                IsIntellegent = false
                            };
                        }
                        #endregion

                        #region 查询积分规则
                        var discountBonusRule = await igcDiscountBonusRuleRepo.GetDiscountBonusRule(mallID: request.MallID, parkID: request.ParkID);
                        if (discountBonusRule == null || discountBonusRule.ID < 1 || discountBonusRule.BonusRuleList == null || discountBonusRule.BonusRuleList.Count < 1)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "未配置商场积分优惠规则";
                            return result;
                        }
                        #endregion

                        #region 判断当前是不是工作日
                        // 根据停车时长计算需抵扣时长
                        int diductionHour = (int)Math.Ceiling((decimal)order.ParkingMinutes / 60); // 停车时长(按整小时算，向上取整)
                                                                                                   // 积分可抵扣时长(小时)
                        int bonusDiductionHour = 0;

                        ValidateDateRange validateDateRange = new ValidateDateRange();
                        // 是否工作日
                        bool isWorkDay = await validateDateRange.IsWordDay();
                        // 获取每天最多可使用券与积分数量限制，工作日取工作日限制，非工作日取非工作日限制
                        var maxCouponNum = isWorkDay ? discountRule.WorkDayHourLimit : discountRule.HolidayHourLimit;
                        // 还需抵扣时长

                        #endregion

                        var useCount = await dzDiscountUseInfoRepo.GetUserUseDiscountCount(mallID: request.MallID, parkID: request.ParkID, userID: request.UID,
                                                                                      createDate: DateTime.Now.Date.ToString("yyyy-MM-dd"));

                        #region 已使用的优惠时间大于等于优惠配置的最大时间
                        if (useCount >= maxCouponNum)
                        {
                            result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                            result.Message = Code.CodeEnum.DayUseLimit.GetDesc();
                            return result;
                        }
                        #endregion

                        int.TryParse(rightID, out int rightIDValue);
                        int hour = minutes / 60;
                        var bonusRuleList = discountBonusRule.BonusRuleList.FirstOrDefault(x => x.UseBonus == rightIDValue && x.ReductionHour == hour);
                        if (bonusRuleList == null)
                        {
                            result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                            result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                        result.Message = ex.Message;
                        return result;
                    }
                    finally
                    {
                        try
                        {
                            if (result.Code != 1)
                            {
                                Mallcoo.Extensions.NLogFactory.Instance.Warn($"[IGCParkBonusDiscountService]{result.Message}|{request.MallID}|{order.UID}");
                            }
                        }
                        catch { }
                    }

                    if (order.PayType == Park.Enum.PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        // 核销积分
                        var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                        {
                            MallID = order.MallID,
                            UserID = order.UID,
                            Bonus = -double.Parse(rightID),
                            BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                            BonusTime = DateTime.Now,
                            Reason = "停车费扣减",
                            RefID = order.OrderTradeNo,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });
                        if (bonusPostResponse.Code != 1)
                        {
                            result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }
                        #region 增加记录
                        // 多少小时记录多少次
                        int discountCount = minutes / 60;
                        for (var i = 0; i < discountCount; i++)
                        {
                            await dzDiscountUseInfoRepo.InsertAsync(new DZDiscountUseInfo()
                            {
                                MallID = request.MallID,
                                ParkID = request.ParkID,
                                OrderID = request.OrderId,
                                UID = request.UID,
                                Mobile = request.Mobile,
                                PlateNo = order.PlateNo,
                                Type = 2,// 积分
                                Identify = "igc_custommade",
                                Minutes = minutes, // 记录时转为分钟
                                Amount = (int)amount,
                                RightsName = rightID,// 积分
                                OrderRecord = request.OrderRecord,
                                CreateTime = DateTime.Now,
                                CreateDate = DateTime.Now.Date.ToString("yyyy-MM-dd")
                            });
                        }
                        #endregion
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
        #endregion

        #region 回滚优惠
        /// <summary>
        /// 回滚优惠
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = await parkFeeOrderRepo.GetAsync(request.OrderId);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }
            try
            {
                //if (order.NewVersion.HasValue && order.NewVersion.Value == 2)
                //{
                //    if (request.DeductStates == 2 || request.DeductStates == 0)
                //    {
                //        result.Message = "积分核销状态不支持回滚";
                //        return result;
                //    }
                //}

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && rightModel.Minutes > 0)
                {
                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        Bonus = double.Parse(rightModel.RightsID),
                        BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                        Reason = "积分退还",
                        RefID = order.OrderTradeNo,
                        RollBackRefID = string.Concat("rf_", request.OrderId),
                    });


                    result.Code = (int)bonusRes.Code;
                    result.Message = bonusRes.Message;
                    if (result.Code == 1)
                    {
                        await dzDiscountUseInfoRepo.DeleteManyAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.ParkID == request.ParkID &&
                                                                        x.OrderRecord == request.OrderRecord && x.OrderID == request.OrderId &&
                                                                        x.RightsName == rightModel.RightsID && x.Identify == "igc_custommade");
                    }
                }


                if (order.NewVersion.HasValue && order.NewVersion.Value == 2)
                {
                    if (request.DeductStates == 2 || request.DeductStates == 0)
                    {
                        result.Message = "积分核销状态不支持回滚";
                        return result;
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
        #endregion

    }
}
