using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    [ParameterCheck(false)]
    public class IGCCouponDiscountService : BaseDiscountService, IDiscountService
    {
        public IGCCouponDiscountService(long mallID)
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
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            try
            {
                var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                if (rightsSet == null || rightsSet.IGCCouponSet == null || rightsSet.IGCCouponSet.CardSetList == null || rightsSet.IGCCouponSet.CardSetList?.Count == 0)
                {
                    result.Code = 0;
                    result.Message = "未配置优惠规则";
                    return result;
                }
                var couponConfig = rightsSet.IGCCouponSet.CardSetList.Find(x => x.CardID == request.CardTypeID);
                if (couponConfig == null)
                {
                    result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                    return result;
                }
                ValidateDateRange validateDateRange = new ValidateDateRange();
                bool isWorkDay = await validateDateRange.IsWordDay();
                var maxCouponNum = isWorkDay ? couponConfig.WorkDayNum : couponConfig.HoliDayNum;
                var isNoLimit = isWorkDay ? couponConfig.WorkDayNumNoLimit : couponConfig.HoliDayNumNoLimit;

                var couponUseNumber = await parkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, DateTime.Now);
                if (couponUseNumber >= maxCouponNum && !isNoLimit)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                    return result;
                }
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

                if (couponList.Data != null)
                {
                    foreach (var item in couponList.Data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.VCode;
                        m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                        m.Minutes = (int)item.InsteadTime;
                        m.RightsType = item.InsteadMoney > 0 ? 0 : 1;
                        m.RightsName = item.Name;
                        //if (m.RightsType == 0)
                        //{
                        //    m.RightsName = string.Format("{0}元停车抵用券", (m.Amount / (double)100.0).ToString("0.##"));
                        //}
                        //else if (m.RightsType == 1)
                        //{
                        //    m.RightsName = string.Format("{0}停车抵用券", Revert(m.Minutes));
                        //}
                        result.Data.RightsList.Add(m);
                    }
                }
                result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && rightsSet.IGCCouponSet.IsIntellegent;
                var temp = new
                {
                    canExceed = rightsSet.IGCCouponSet.CouponCanExceed
                };
                result.Data.IntellegentType = 3;
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
                result.Data.SelectedMaxCount = isNoLimit?0:maxCouponNum - couponUseNumber;
                result.Data.IsShow = true;
                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
                result.Data.PanelTips = isNoLimit?"":"今日可使用" + maxCouponNum + "张停车券";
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
                if (!string.IsNullOrWhiteSpace(rightIds) && (amount > 0 || minutes > 0))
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
                        OperatorName = "车场-商场",//核销商场名称
                        UseInfoList = useInfoList,
                        OrderNo = request.BusinessID
                    });
                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;
                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                            parkCouponLogRepo.InsertAsync(new ParkCouponLog(mallID: order.MallID, parkId: order.ParkID, uid: order.UID, openId: order.OpenId, couponCode: x)));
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
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(request.OrderId);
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

                    if (result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                                parkCouponLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x));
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


    }
}
