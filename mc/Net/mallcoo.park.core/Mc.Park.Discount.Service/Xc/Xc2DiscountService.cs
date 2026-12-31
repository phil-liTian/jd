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
using MallCoo.Framework.MongoDB;
// 多个第三方优惠的时候，建多个Service更好，每个service查自己的优惠，入口都是同一个Third/Query?sn=，通过sn区分
namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 新城 新版
    /// </summary>
    [ParameterCheck]
    public class Xc2DiscountService : XcDiscountServiceBase, IDiscountService, IDiscountService1
    {

        XCParkCouponLogRepo xcParkCouponLogRepo = RepositoryContainer.Resolve<XCParkCouponLogRepo>();
        static readonly int pageSize = 200;

        public Xc2DiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }// = { 10649 };

        /// <summary>
        /// 权益优惠类型 不可叠加券2
        /// </summary>
        readonly int type = 2;
        /// <summary>
        /// 权益优惠类型 可叠加券1
        /// </summary>
        readonly int type1 = 1;

        /// <summary>
        /// 查询优惠 不可叠加券
        /// </summary>
        /// <param name="request"></param>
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
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|ExtendFields";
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
                var whiteInfo = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == park.ID && x.Type == type);
                if (whiteInfo == null)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "|未配置不可叠加券";
                    return result;
                }

                var couponUseNumber = await xcParkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, type, DateTime.Now);
                if (whiteInfo.CouponLimitType == 1 && couponUseNumber >= whiteInfo.CouponUseNumber)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                    return result;
                }

                var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, JObject.Parse(request.ExtendFields)["PlateNo"].ToString(), type, request.UID);
                if (check.Code != 1)
                {
                    result.Code = check.Code;
                    result.Message = check.Message;
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = check.Message;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }

                result.Data.IsShow = true;//展示
                result.Data.SelectedMaxCount = whiteInfo.CouponLimitType == 1 ? (whiteInfo.CouponUseNumber - couponUseNumber) : 0;//后台只限制每日使用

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
                            if (whiteInfo.RuleIds.Contains(item.RuleNo))
                            {
                                RightsModel m = new RightsModel();
                                m.OrderRecord = request.OrderRecord;
                                m.RightsID = item.VCode;
                                m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                                m.Minutes = (int)item.InsteadTime;
                                m.RightsType = item.InsteadMoney > 0 ? 0 : 1;
                                //edit by wulefu 20200721 券名称上要加过期时间 例如：周年庆10元停车券(1-14 过期）
                                //if (m.RightsType == 0)
                                //{
                                //    m.RightsName = string.Format("{0}元停车抵用券({1} 过期)", (m.Amount / (double)100.0).ToString("0.##"), item.OverdueTime.ToString("M-dd"));
                                //}
                                //else if (m.RightsType == 1)
                                //{
                                //    m.RightsName = string.Format("{0}停车抵用券({1} 过期)", Revert(m.Minutes), item.OverdueTime.ToString("M-dd"));
                                //}
                                m.RightsName = string.Format("{0}({1} 过期)", item.Name, item.OverdueTime.ToString("M-dd"));
                                result.Data.RightsList.Add(m);
                            }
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
                result.Data.PanelTips = whiteInfo.CouponLimitType == 1 ? "每日可使用" + whiteInfo.CouponUseNumber + "张停车券" : "";//后台只限制每日使用
            }
            catch (Exception ex)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
                return result;
                //result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                //result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
            }
            return result;
        }

        /// <summary>
        /// 查询优惠 可叠加券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts1(GetStandardRightsRequest request)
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
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|ExtendFields";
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
                var whiteInfo = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == park.ID && x.Type == type1);
                if (whiteInfo == null)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "|未配置可叠加券";
                    return result;
                }

                var couponUseNumber = await xcParkCouponLogRepo.GetCouponUseNumber(request.MallID, request.ParkID, request.UID, type1, DateTime.Now);
                if (whiteInfo.CouponLimitType == 1 && couponUseNumber >= whiteInfo.CouponUseNumber)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                    return result;
                }

                var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, JObject.Parse(request.ExtendFields)["PlateNo"].ToString(), type1, request.UID);
                if (check.Code != 1)
                {
                    result.Code = check.Code;
                    result.Message = check.Message;
                    result.Data.IsShow = false;
                    result.Data.Status = false;
                    result.Data.ListTips = check.Message;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }

                result.Data.IsShow = true;//展示
                //result.Data.SelectedMaxCount = whiteInfo.CouponLimitType == 1 ? (whiteInfo.CouponUseNumber - couponUseNumber) : 0;
                result.Data.SelectedMaxCount = whiteInfo.CouponLimitType == 1 ? (whiteInfo.CouponUseNumber - couponUseNumber) : (whiteInfo.CouponLimitType == 2 ? whiteInfo.CouponUseNumberEveryTime : 0);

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
                            if (whiteInfo.RuleIds.Contains(item.RuleNo))
                            {
                                RightsModel m = new RightsModel();
                                m.OrderRecord = request.OrderRecord;
                                m.RightsID = item.VCode;
                                m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                                m.Minutes = (int)item.InsteadTime;
                                m.RightsType = item.InsteadMoney > 0 ? 0 : 1;
                                //edit by wulefu 20200721 券名称上要加过期时间 例如：周年庆10元停车券(1-14 过期）
                                //if (m.RightsType == 0)
                                //{
                                //    m.RightsName = string.Format("{0}元停车抵用券({1} 过期)", (m.Amount / (double)100.0).ToString("0.##"), item.OverdueTime.ToString("M-dd"));
                                //}
                                //else if (m.RightsType == 1)
                                //{
                                //    m.RightsName = string.Format("{0}停车抵用券({1} 过期)", Revert(m.Minutes), item.OverdueTime.ToString("M-dd"));
                                //}
                                m.RightsName = string.Format("{0}({1} 过期)", item.Name, item.OverdueTime.ToString("M-dd"));
                                result.Data.RightsList.Add(m);
                            }
                        }

                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "|" + request.MallID;
                    return result;
                }

                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
                //result.Data.PanelTips = whiteInfo.CouponLimitType == 1 ? "每日可使用" + whiteInfo.CouponUseNumber + "张停车券" : "";
                result.Data.PanelTips = whiteInfo.CouponLimitType == 1 ? "每日可使用" + whiteInfo.CouponUseNumber + "张停车券" : (whiteInfo.CouponLimitType == 2 ? "每次可使用" + whiteInfo.CouponUseNumberEveryTime + "张停车券" : "");
            }
            catch (Exception ex)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
                return result;
                //result.Code = Code.CodeEnum.ThirdPartyEx.GetValue();
                //result.Message = Code.CodeEnum.ThirdPartyEx.GetDesc();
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
                    var check = await CheckDiscountUsedInfo(request.MallID, order.ParkID, order.PlateNo, type, request.UID);
                    if (check.Code != 1)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }
                    if (Mc.Util.Version.IsSPMall(request.MallID))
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
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                        return result;
                    }
                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                            xcParkCouponLogRepo.InsertAsync(new XCParkCouponLog(order.MallID, order.ParkID, order.UID, order.OpenId, x, amount, minutes, type)));

                        var useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.UID == order.UID && x.CreateTime == DateTime.Now.Date, sortExp: x => x.ID, sortType: SortType.Descending);
                        if (useInfo == null)
                        {
                            await InsertDiscountUseInfo(order, type);
                            return result;
                        }
                        useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.CreateTime == DateTime.Now.Date, sortExp: x => x.ID, sortType: SortType.Descending);
                        if (useInfo == null)
                        {
                            await InsertDiscountUseInfo(order, type);
                            return result;
                        }
                        var userUseRight = useInfo.UserUsedRightList.FirstOrDefault(x => x.UID == request.UID);
                        if (userUseRight == null)
                        {
                            var userUsedRight = new UserUsedRight();
                            userUsedRight.UID = request.UID;
                            userUsedRight.TypeList.Add(type);
                            useInfo.UserUsedRightList.Add(userUsedRight);
                        }
                        else
                        {
                            if (!userUseRight.TypeList.Contains(type))
                                userUseRight.TypeList.Add(type);
                        }
                        useInfo.UpdateTime = DateTime.Now;
                        await xcDiscountUseInfoRepo.UpdateOneAsync(x => x.ID == useInfo.ID, useInfo);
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
        /// 核销停车券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts1(DeductStandardRightsRequest request)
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
                    var check = await CheckDiscountUsedInfo(request.MallID, order.ParkID, order.PlateNo, type1, request.UID);
                    if (check.Code != 1)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }
                    if (Mc.Util.Version.IsSPMall(request.MallID))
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
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                        return result;
                    }
                    if (result.Code == 1)
                    {
                        rightIds.Split(',').ToList().ForEach(x =>
                            xcParkCouponLogRepo.InsertAsync(new XCParkCouponLog(order.MallID, order.ParkID, order.UID, order.OpenId, x, amount, minutes, type1)));

                        var useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.UID == order.UID && x.CreateTime == DateTime.Now.Date, sortExp: x => x.ID, sortType: SortType.Descending);
                        if (useInfo == null)
                        {
                            await InsertDiscountUseInfo(order, type1);
                            return result;
                        }
                        useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.CreateTime == DateTime.Now.Date, sortExp: x => x.ID, sortType: SortType.Descending);
                        if (useInfo == null)
                        {
                            await InsertDiscountUseInfo(order, type1);
                            return result;
                        }
                        var userUseRight = useInfo.UserUsedRightList.FirstOrDefault(x => x.UID == request.UID);
                        if (userUseRight == null)
                        {
                            var userUsedRight = new UserUsedRight();
                            userUsedRight.UID = request.UID;
                            userUsedRight.TypeList.Add(type1);
                            useInfo.UserUsedRightList.Add(userUsedRight);
                        }
                        else
                        {
                            if (!userUseRight.TypeList.Contains(type1))
                                userUseRight.TypeList.Add(type1);
                        }
                        useInfo.UpdateTime = DateTime.Now;
                        await xcDiscountUseInfoRepo.UpdateOneAsync(x => x.ID == useInfo.ID, useInfo);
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
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                        return result;
                    }
                    if (result.Code == 1)
                    {
                        //rightModel.RightsID.Split(',').ToList().ForEach(async x =>
                        //{
                        //    var pcLog = await xcParkCouponLogRepo.GetAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x, sortExp: y => y.CreateTime, sortType: SortType.Descending);
                        //    if (pcLog != null)
                        //    {
                        //        pcLog.Status = Park.Enum.Status.Normal;
                        //        await xcParkCouponLogRepo.UpdateOneAsync(u => u.ID == pcLog.ID, pcLog);
                        //    }
                        //});

                        //rightModel.RightsID.Split(',').ToList().ForEach(async rid =>
                        //{
                        //    await dzDiscountUseInfoRepo.DeleteOneAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ParkID == order.ParkID && x.Identify == rid);
                        //});

                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                        {
                            xcParkCouponLogRepo.FindOneAndDeleteAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x);
                        });

                        await DeleteDiscountUseInfo(order, type);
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

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts1(RollbackStandardRightsRequest request)
        {
            //return RollbackDiscounts(request);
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
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                        return result;
                    }
                    if (result.Code == 1)
                    {
                        //rightModel.RightsID.Split(',').ToList().ForEach(async x =>
                        //{
                        //    var pcLog = await xcParkCouponLogRepo.GetAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x, sortExp: y => y.CreateTime, sortType: SortType.Descending);
                        //    if (pcLog != null)
                        //    {
                        //        pcLog.Status = Park.Enum.Status.Normal;
                        //        await xcParkCouponLogRepo.UpdateOneAsync(u => u.ID == pcLog.ID, pcLog);
                        //    }
                        //});

                        //rightModel.RightsID.Split(',').ToList().ForEach(async rid =>
                        //{
                        //    await dzDiscountUseInfoRepo.DeleteOneAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ParkID == order.ParkID && x.Identify == rid);
                        //});

                        rightModel.RightsID.Split(',').ToList().ForEach(x =>
                        {
                            xcParkCouponLogRepo.FindOneAndDeleteAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x);
                        });

                        await DeleteDiscountUseInfo(order, type1);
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
