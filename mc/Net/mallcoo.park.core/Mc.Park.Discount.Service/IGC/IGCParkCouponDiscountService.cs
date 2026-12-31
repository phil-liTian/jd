using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// IGC停车券优惠限制
    /// </summary>
    [ParameterCheck(false)]
    public class IGCParkCouponDiscountService : BaseDiscountService, IDiscountService
    {
        /// <summary>
        /// 实现接口
        /// </summary>
        /// <param name="mallID"></param>
        public IGCParkCouponDiscountService(long mallID)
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
            result.Data.ShowType = 0;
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
                // 需抵扣时长
                int diductionHour = (int)Math.Ceiling((decimal)request.ParkingMinutes / 60); // 停车时长(按整小时算，向上取整)
                #region 查询优惠规则是否存在 不存在时暂定不限制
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

                #region 判断当前是不是工作日
                ValidateDateRange validateDateRange = new ValidateDateRange();
                // 是否工作日
                bool isWorkDay = await validateDateRange.IsWordDay();
                // 获取每天最多可使用券数量，工作日取工作日限制，非工作日取非工作日限制
                var maxCouponNum = isWorkDay ? discountRule.WorkDayHourLimit : discountRule.HolidayHourLimit;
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
                    // 最多可使用券数量  需要抵扣时长 大于 可抵扣的最大时长 则 等于 可抵扣的最大时长 否则 等于需要抵扣时长
                    var canUserCouponCountLimit = diductionHour > (maxCouponNum - (int)useCount) ? (maxCouponNum - (int)useCount) : diductionHour;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    var canUserCouponList= couponList.Data.OrderBy(x => x.OverdueTime).Take(canUserCouponCountLimit).ToList();
                    // 由于是一张券一小时，所以直接固定
                    m.RightsID = string.Join(",", canUserCouponList.Select(o => o.VCode).ToList());
                    //m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                    m.Minutes = (int)canUserCouponList.Count*60;
                    m.RightsType =  1;
                    m.RightsName = $"您有{canUserCouponList.Count}小时停车券可以使用";
                    result.Data.RightsList.Add(m);
                }
                else
                {
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = "您没有可使用的停车券";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                    result.Message = Code.CodeEnum.DayUseLimit.GetDesc();
                    return result;
                }
                result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && discountRule.IsIntellegent;
                #endregion

                #endregion
                result.Data.IntellegentType = 1;
                //result.Data.SelectedMaxCount = maxCouponNum - (int)useCount;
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
                string rightIds = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightIds))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightIds = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightIds))
                {
                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    var checkRes = await CouponService.CheckCouponInfo(request.MallID, request.UID, rightIds.Split(',').ToList(), amount, minutes);
                    if (checkRes == null || checkRes.Code != 1)
                    {
                        result.Code = checkRes.Code;
                        result.Message = checkRes.Message;
                        return result;
                    }

                    var couponPostResponse = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                    {
                        MallID = request.MallID,
                        MallName = order.MallName,
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Parking,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                        IsAllSuccess = true,
                        OperatorID = request.UID,
                        OperatorName = "车场-商场",
                        UseInfoList = useInfoList,
                        OrderNo = request.BusinessID
                    });
                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;
                    if(couponPostResponse.Code== Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                            dzDiscountUseInfoRepo.InsertAsync(new DZDiscountUseInfo()
                            {
                                MallID = request.MallID,
                                ParkID = request.ParkID,
                                OrderID = request.OrderId,
                                UID = request.UID,
                                Mobile = request.Mobile,
                                PlateNo= order.PlateNo,
                                Type = 1,// 代表券
                                Identify="igc_custommade",
                                Minutes = minutes, // 记录时转为分钟
                                Amount = (int)amount,
                                RightsName=x,// 券码
                                OrderRecord = request.OrderRecord,
                                CreateTime = DateTime.Now,
                                CreateDate = DateTime.Now.Date.ToString("yyyy-MM-dd")
                            }
                        )); 
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = $"订单优惠项{request.OrderRecord}为空";
                    return result;
                }
            }
            catch
            {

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
                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && rightModel.Minutes > 0)
                {
                    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                    rightModel.RightsID.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = request.MallID, VCode = x, CancelDesc = "业务流程失败撤销" }));
                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
                    {
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Parking,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                        ChangePeopleID = request.UID,
                        ChangePeople = "车场系统",
                        CouponInfoList = couponInfoList,
                    });

                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;
                    if(result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(y =>
                                dzDiscountUseInfoRepo.DeleteOneAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.ParkID == request.ParkID &&
                                                                          x.OrderRecord == request.OrderRecord && x.OrderID == request.OrderId &&
                                                                          x.RightsName == y && x.Identify == "igc_custommade")
                                ) ;
                    }
                }
            }
            catch(Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }
        #endregion

    }
}
