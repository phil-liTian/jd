using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Service.Repository;

using Mc.Mall.Code;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Park.Entity;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 商场停车券 HasFirstDis(对比ZYCouponDiscountService添加楼层判断)
    /// </summary>
    [ParameterCheck]
    public class ZYCoupon2DiscountService : BaseDiscountService, IDiscountService
    {
        //XCParkCouponLogRepo xcParkCouponLogRepo = RepositoryContainer.Resolve<XCParkCouponLogRepo>();
        static readonly int pageSize = 200;

        public ZYCoupon2DiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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
                if (rightsSet == null || rightsSet.ZYCouponSet == null)
                {
                    result.Code = 0;
                    result.Message = "未配置优惠规则";
                    return result;
                }
                string plateNo = string.Empty;
                bool HasFirstDis = false;
                var floor = "";
                if (!string.IsNullOrEmpty(request.ExtendFields))
                {
                    var extend = JObject.Parse(request.ExtendFields);
                    try
                    {
                        plateNo = (string)extend["PlateNo"];
                        HasFirstDis = (bool)extend["HasFirstDis"];
                        var ext = ((string)extend["Ext"]);
                        if (!string.IsNullOrWhiteSpace(ext))
                        {
                            var extJson = Newtonsoft.Json.Linq.JObject.Parse(ext);
                            var FeeAttachID = (string)extJson["FeeAttachID"];
                            if (!string.IsNullOrWhiteSpace(FeeAttachID))
                            {
                                var FeeAttachIDJson = Newtonsoft.Json.Linq.JObject.Parse(FeeAttachID);
                                floor = (string)FeeAttachIDJson["floor"];
                            }
                                
                        }
                    }
                    catch (Exception ex) { }
                }
                if (floor != "-2")
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "车辆不在购物中心停车区";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = 0;
                    result.Message = "车辆不在购物中心停车区";
                    return result;
                }
                // 定制，判断与线下优惠是否同时使用
                if (!rightsSet.ZYCouponSet.CanUseWithOffline && HasFirstDis)
                {
                    result.Code = 0;
                    result.Message = "与线下优惠不能同时使用";
                    return result;
                }
                var couponUseNumber = rightsSet.ZYCouponSet.CouponLimitType == 1 ? await parkCouponLogRepo.GetCouponUseNumber(request.MallID, 0, request.UID, DateTime.Now) : -1;
                var plateNoCouponUseNumber = rightsSet.ZYCouponSet.PlateNoCouponLimitType == 1 ? await parkCouponLogRepo.GetPlateNoCouponUseNumber(request.MallID, 0, DateTime.Now, plateNo) : -1;
                if (couponUseNumber >= rightsSet.ZYCouponSet.CouponUseNumber
                    || plateNoCouponUseNumber >= rightsSet.ZYCouponSet.PlateNoCouponUseNumber)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                    return result;
                }
                var minCouponLimit = 0;
                var everyDayTimes = 0;
                var everyOrderTimes = 0;
                switch (rightsSet.ZYCouponSet.CouponLimitType)
                {
                    case 0:
                        switch (rightsSet.ZYCouponSet.PlateNoCouponLimitType)
                        {
                            case 0:
                                minCouponLimit = 0;
                                break;
                            case 1:
                                minCouponLimit = rightsSet.ZYCouponSet.PlateNoCouponUseNumber - plateNoCouponUseNumber;
                                everyDayTimes = rightsSet.ZYCouponSet.PlateNoCouponUseNumber;
                                break;
                            case 2:
                                everyOrderTimes = rightsSet.ZYCouponSet.PlateNoCouponUseNumberEveryTime;
                                minCouponLimit = rightsSet.ZYCouponSet.PlateNoCouponUseNumberEveryTime;
                                break;
                        }
                        break;
                    case 1:
                        switch (rightsSet.ZYCouponSet.PlateNoCouponLimitType)
                        {
                            case 0:
                                minCouponLimit = rightsSet.ZYCouponSet.CouponUseNumber - couponUseNumber;
                                everyDayTimes = rightsSet.ZYCouponSet.CouponUseNumber;
                                break;
                            case 1:
                                minCouponLimit = Math.Min(rightsSet.ZYCouponSet.PlateNoCouponUseNumber - plateNoCouponUseNumber, rightsSet.ZYCouponSet.CouponUseNumber - couponUseNumber);
                                everyDayTimes = Math.Min(rightsSet.ZYCouponSet.PlateNoCouponUseNumber, rightsSet.ZYCouponSet.CouponUseNumber);
                                break;
                            case 2:
                                everyDayTimes = rightsSet.ZYCouponSet.CouponUseNumber;
                                everyOrderTimes = rightsSet.ZYCouponSet.PlateNoCouponUseNumberEveryTime;
                                minCouponLimit = Math.Min(rightsSet.ZYCouponSet.CouponUseNumber - couponUseNumber, rightsSet.ZYCouponSet.PlateNoCouponUseNumberEveryTime);
                                break;
                        }
                        break;
                    case 2:
                        switch (rightsSet.ZYCouponSet.PlateNoCouponLimitType)
                        {
                            case 0:
                                minCouponLimit = rightsSet.ZYCouponSet.CouponUseNumberEveryTime;
                                everyOrderTimes = rightsSet.ZYCouponSet.CouponUseNumberEveryTime;
                                break;
                            case 1:
                                minCouponLimit = Math.Min(rightsSet.ZYCouponSet.PlateNoCouponUseNumber - plateNoCouponUseNumber, rightsSet.ZYCouponSet.CouponUseNumberEveryTime);
                                everyDayTimes = rightsSet.ZYCouponSet.PlateNoCouponUseNumber;
                                everyOrderTimes = rightsSet.ZYCouponSet.CouponUseNumberEveryTime;
                                break;
                            case 2:
                                minCouponLimit = Math.Min(rightsSet.ZYCouponSet.PlateNoCouponUseNumberEveryTime, rightsSet.ZYCouponSet.CouponUseNumberEveryTime);
                                everyOrderTimes = Math.Min(rightsSet.ZYCouponSet.CouponUseNumberEveryTime, rightsSet.ZYCouponSet.PlateNoCouponUseNumberEveryTime);
                                break;
                        }
                        break;
                }

                result.Data.IsShow = true;//展示
                result.Data.SelectedMaxCount = minCouponLimit;
                var levelList = rightsSet.ZYCouponSet.MAList;
                bool ZYCouponSetIsOpen = rightsSet.ZYCouponSet.IsOpen && levelList?.Count > 0;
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
                            if (ZYCouponSetIsOpen && item.InsteadTime > 0)
                            {
                                var modelLevel = levelList.Where(x => x.Munite == item.InsteadTime).FirstOrDefault();
                                if (modelLevel != null)
                                {
                                    m.Amount = modelLevel.Amount;
                                    m.Minutes = 0;
                                }
                                else
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                                m.Minutes = (int)item.InsteadTime;
                            }
                            m.RightsType = m.Amount > 0 ? 0 : 1;
                            m.RightsName = item.Name;
                            result.Data.RightsList.Add(m);
                        }

                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                    return result;
                }

                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
                result.Data.PanelTips = everyDayTimes == 0 && everyOrderTimes == 0 ? "" : (everyDayTimes > 0 ? "每日可使用" + everyDayTimes + "张停车券" : "每次可使用" + everyOrderTimes + "张停车券");
                result.Data.IsIntellegent = result.Data.RightsList.Count > 0 && rightsSet.CouponIsIntellegent;
                result.Data.IntellegentType = 3;
                var temp = new
                {
                    canExceed = rightsSet.CouponCanExceed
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
        /// 核销停车券
        /// </summary>
        /// <param name="request"></param>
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
                if (!string.IsNullOrWhiteSpace(rightIds) && (amount > 0 || minutes > 0))
                {
                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    #region 通过券码获取对应信息

                    // 通过券码获取对应信息
                    // 检查类型，金额，时长，用户信息
                    try
                    {
                        var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                        if (rightsSet == null || rightsSet.ZYCouponSet == null)
                        {
                            result.Code = 0;
                            result.Message = "未配置优惠规则";
                            return result;
                        }
                        var levelList = rightsSet.ZYCouponSet.MAList;
                        bool ZYCouponSetIsOpen = rightsSet.ZYCouponSet.IsOpen && levelList?.Count > 0;

                        var vcodeList = rightIds.Split(',').ToList();
                        var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                        {
                            MallID = request.MallID,
                            UserID = request.UID,
                            VCodeList = vcodeList,
                            MinID = 0,
                            PageSize = pageSize
                        });
                        if (couponList.Code == Coupon.API.ClientCode.APIClientCode.Failure || (couponList.Code == Coupon.API.ClientCode.APIClientCode.Success && couponList.Data == null))
                        {
                            result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                            result.Message = "失败";
                            return result;
                        }
                        //
                        var couponDataList = couponList.Data;
                        if (couponDataList.Count != vcodeList.Count)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "核销失败-2";
                            return result;
                        }
                        double totalAmount = 0;
                        long totalMunite = 0;
                        for (int i = 0; i < couponDataList.Count; i++)
                        {
                            var item = couponDataList[i];
                            if (item.Type != CouponCenter.Enum.CardVoucherType.ParkingTicket)
                            {
                                result.Code = CodeEnum.Fail.GetValue();
                                result.Message = "核销失败-1";
                                return result;
                            }
                            // 定制信息，券的实际信息进行转换
                            if (ZYCouponSetIsOpen && item.InsteadTime > 0)
                            {
                                var modelLevel = levelList.Where(x => x.Munite == item.InsteadTime).FirstOrDefault();
                                if (modelLevel != null)
                                {
                                    totalAmount = totalAmount + modelLevel.Amount;
                                }
                                else
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                if (item.InsteadMoney > 0)
                                {
                                    totalAmount = totalAmount + item.InsteadMoney * 100;
                                }
                                else
                                {
                                    totalMunite = totalMunite + item.InsteadTime;
                                }
                            }
                        }
                        if (totalAmount != amount || totalMunite != minutes)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "核销失败-3";
                            return result;
                        }
                        result.Code = 1;
                    }
                    catch (Exception ex)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = ex.Message;
                        return result;
                    }
                    finally
                    {
                        try
                        {
                            if (result.Code != 1)
                            {
                                Mallcoo.Extensions.NLogFactory.Instance.Warn($"[ZYCoupon2DiscountService]{result.Message}|{request.MallID}|{request.UID}|{rightIds}");
                            }
                        }
                        catch { }
                    }
                    #endregion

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

                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                             parkCouponLogRepo.InsertAsync(new ParkCouponLog(mallID: order.MallID, parkId: order.ParkID, uid: order.UID, openId: order.OpenId, couponCode: x, order.PlateNo)));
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
        /// 回滚停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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
                    var couponPostResponse = await CouponService.CouponRollBack(request.UID, "车场系统", CouponCenter.Enum.CouponChangeChannelV2.Parking, couponInfoList);
                    result.Code = couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;

                    if (result.Code == 1)
                    {
                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                                parkCouponLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x && u.PlateNo == order.PlateNo));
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