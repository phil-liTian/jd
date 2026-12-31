using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Entity;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using MongoDB.Driver;
using Mc.Park.Service;
using Mc.Park.Service.ContractModel;
using Newtonsoft.Json.Linq;
using Mc.Park.ThirdParty.Util;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 停车券 周期
    /// </summary>
    [ParameterCheck(false)]
    public class CycleCouponDiscountService : CycleServiceBase, IDiscountService
    {
        public CycleCouponDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        static readonly int pageSize = 200;

        private string type = "CycleCoupon";

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;

            #region 基础判断

            if (request.UID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.Status == Park.Enum.Status.Normal && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            var rightsSet = await GetRightSet(request.MallID, request.ParkID);
            if (rightsSet == null || rightsSet.JMRightSetO == null)
            {
                result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                return result;
            }

            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                }
                catch (Exception ex) { }
            }

            #region 次数限制

            if (rightsSet.CycleLimitSetModel.CycleLimitCount != 0)
            {
                var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, PlateNo, request.UID, rightsSet.CycleLimitSetModel, type: type);
                if (check.Code != 1)
                {
                    result.Code = check.Code;
                    result.Message = check.Message;
                    result.Data.IsShow = check.Code != 1100;
                    result.Data.Status = false;
                    result.Data.ListTips = check.Message;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
            }

            #endregion

            #endregion

            var couponUseNumber = await parkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, DateTime.Now);
            if (park.CouponLimitType == 1 && couponUseNumber >= park.CouponUseNumber)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "您已享受过优惠了";
                result.Data.RightsList.Add(new RightsModel());
                result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                return result;
            }

            result.Data.IsShow = true;//展示
            result.Data.SelectedMaxCount = park.CouponLimitType == 1 ? (park.CouponUseNumber - couponUseNumber) : (park.CouponLimitType == 2 ? park.CouponUseNumberEveryTime : 0);

            try
            {

                if (Mc.Util.Version.IsSPMall(request.MallID))
                {
                    // TODO:标准版停车券接入
                    var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.ParkingTicket },
                        UseState = CouponCenter.Enum.UseCouponState.Normal,
                        SearchType = 2,
                        MinID = 0,
                        PageSize = pageSize
                    });
                    if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                    {
                        result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                        result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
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
                            result.Data.RightsList.Add(m);
                        }
                    }
                }
                else
                {
                    var couponList = await McApi.GetInstance.GetApiParkCoupon(new GetParkCouponRequest() { MallID = request.MallID, UID = request.UID });
                    if (couponList.Code == Mall.Code.CodeEnum.Fail.GetValue())
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = Mall.Code.CodeEnum.Fail.GetDesc();
                        return result;
                    }

                    foreach (var item in couponList.Data.OrderByDescending(x => x.amount).ThenByDescending(x => x.time).ThenBy(x => x.et))
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.cid.ToString();
                        m.Amount = (int)Math.Round(item.amount * 100);
                        m.Minutes = item.time;
                        m.RightsType = item.amount > 0 ? 0 : 1;
                        m.RightsName = item.n;
                        result.Data.RightsList.Add(m);

                    }
                }
            }
            catch (Exception ex)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                return result;
            }

            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count > 0 ? "请选择，" + result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
            result.Data.PanelTips = park.CouponLimitType == 1 ? "每日可使用" + park.CouponUseNumber + "张停车券" : (park.CouponLimitType == 2 ? "每次可使用" + park.CouponUseNumberEveryTime + "张停车券" : "");
            result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && park.CouponIsIntellegent;
            result.Data.IntellegentType = 3;
            var temp = new
            {
                canExceed = park.CouponCanExceed
            };
            result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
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
                    #region 次数限制

                    var rightsSet = await GetRightSet(request.MallID, request.ParkID);
                    if (rightsSet == null || rightsSet.CycleLimitSetModel == null)
                    {
                        result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                        result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                        return result;
                    }

                    var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, order.PlateNo, request.UID, rightsSet.CycleLimitSetModel, "deduction", type, InsertDiscountUseInfo, rightsSet.JMRightSetO.DailyLimit != 0, order, rightIds);
                    if (check.Code != 1)
                    {
                        result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                        result.Message = Code.CodeEnum.DayUseLimit.GetDesc();
                        return result;
                    }

                    #endregion

                    if (Mc.Util.Version.IsSPMall(request.MallID))
                    {
                        //if (desStatus == Park.Enum.Status.Freezed)
                        //{
                        var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                        rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));
                        //request.ParkCouponCodeList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                        var checkRes = await CouponService.CheckCouponInfo(request.MallID, request.UID, rightIds.Split(',').ToList(), amount, minutes);
                        if (checkRes == null || checkRes.Code != 1)
                        {
                            result.Code = checkRes.Code;
                            result.Message = checkRes.Message;
                            return result;
                        }

                        var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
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
                    }
                    else
                    {
                        // 核销券
                        var couponPostResponse = await McApi.GetInstance.VerifyParkCoupon(new VerifyCouponRequest()
                        {
                            cidStr = EncryptHelper.WyDesEncrypt(rightIds/*string.Join(",", request.ParkCouponCodeList)*/, "maoku!@#"),
                            desStatus = "Used"
                            //desStatus = desStatus == Park.Enum.Status.Freezed ? "Used" : "Normal"
                        });
                        result.Code = couponPostResponse.Code;
                        result.Message = couponPostResponse.Message1;
                    }
                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                            parkCouponLogRepo.InsertAsync(new ParkCouponLog(mallID: order.MallID, parkId: order.ParkID, uid: order.UID, openId: order.OpenId, couponCode: x)));
                    }
                    else
                    {
                        await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightIds);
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
            finally
            {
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
                    if (Mc.Util.Version.IsSPMall(request.MallID))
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
                    }
                    else
                    {
                        // 核销券
                        var couponPostResponse = await McApi.GetInstance.VerifyParkCoupon(new VerifyCouponRequest()
                        {
                            cidStr = EncryptHelper.WyDesEncrypt(rightModel.RightsID, "maoku!@#"),
                            desStatus = "Normal"
                        });

                        result.Code = couponPostResponse.Code;
                        result.Message = couponPostResponse.Message1;
                    }
                    if (result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                                parkCouponLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x));
                        await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightModel.RightsID);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
            }
            return result;
        }

       
    }
}
