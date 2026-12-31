using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.DiscountService.ContractModel;
using Mc.Mall.Code;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Park.Entity;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using MallCoo.Framework.MongoDB;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// BFC外滩金融中心11151 11152 
    /// 商户停车券（可叠加） 有限制
    /// </summary>
    [ParameterCheck]
    public class BFCCoupon2DiscountService : BaseDiscountService, IDiscountService
    {
        //XCParkCouponLogRepo xcParkCouponLogRepo = RepositoryContainer.Resolve<XCParkCouponLogRepo>();
        static readonly int pageSize = 200;

        public BFCCoupon2DiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }//

        /// <summary>
        /// 权益优惠类型 可叠加券1
        /// </summary>
        readonly int type = 1;

        /// <summary>
        /// 查询优惠 可叠加券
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
                var whiteInfo = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == park.ID && x.Type == type);
                if (whiteInfo == null)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "|未配置可叠加券";
                    return result;
                }

                result.Data.IsShow = true;//展示
                //result.Data.SelectedMaxCount = whiteInfo.CouponLimitType == 1 ? (whiteInfo.CouponUseNumber - couponUseNumber) : (whiteInfo.CouponLimitType == 2 ? whiteInfo.CouponUseNumberEveryTime : 0);

                //一个车牌一天只能使用一次
                var extend = JObject.Parse(request.ExtendFields);
                string key = !string.IsNullOrEmpty((string)extend["PlateNo"]) ? (string)extend["PlateNo"] : (string)extend["Barcode"];
                var used = await dzDiscountUseInfoRepo.CheckUsedToday(request.MallID, request.ParkID, key, DateTime.Now.ToString("yyyy-MM-dd"), type);
                if (used)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                    return result;
                }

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
                                if (m.RightsType == 0)
                                {
                                    m.RightsName = string.Format("{0}元停车抵用券", (m.Amount / (double)100.0).ToString("0.##"));
                                }
                                else if (m.RightsType == 1)
                                {
                                    m.RightsName = string.Format("{0}停车抵用券", Revert(m.Minutes));
                                }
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
                result.Data.PanelTips = "";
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
                    var whiteInfo = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == order.ParkID && x.Type == type);
                    if (whiteInfo == null)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = CodeEnum.Fail.GetDesc() + "|未配置可叠加券";
                        return result;
                    }
                    string key = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                    var used = await dzDiscountUseInfoRepo.CheckUsedToday(request.MallID, request.ParkID, key, DateTime.Now.ToString("yyyy-MM-dd"), type);
                    if (used)
                    {
                        result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                        result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                        return result;
                    }

                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    var checkRes = await CouponService.CheckCouponInfo(request.MallID, request.UID, rightIds.Split(',').ToList(), amount, minutes, true, whiteInfo.RuleIds);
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

                    if (result.Code == 1)
                    {
                        //rightIds.Split(',').ToList().ForEach(x =>
                        //    xcParkCouponLogRepo.InsertAsync(new XCParkCouponLog(order.MallID, order.ParkID, order.UID, order.OpenId, x, amount, minutes, type)));

                        foreach (var rightID in rightIds.Split(','))
                        {
                            DZDiscountUseInfo dzDiscountUseInfo = new DZDiscountUseInfo();
                            dzDiscountUseInfo.MallID = order.MallID;
                            dzDiscountUseInfo.ParkID = order.ParkID;
                            dzDiscountUseInfo.PlateNo = !string.IsNullOrEmpty(order.PlateNo) ? order.PlateNo : order.Barcode;
                            dzDiscountUseInfo.Type = type;
                            dzDiscountUseInfo.OrderID = order.ID;
                            dzDiscountUseInfo.UID = order.UID;
                            dzDiscountUseInfo.OrderRecord = request.OrderRecord;
                            dzDiscountUseInfo.Identify = rightID;
                            dzDiscountUseInfo.Amount = (int)amount;
                            dzDiscountUseInfo.Minutes = minutes;
                            await dzDiscountUseInfoRepo.InsertAsync(dzDiscountUseInfo);
                        }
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
                        //rightModel.RightsID.Split(',').ToList().ForEach(x =>
                        //{
                        //    xcParkCouponLogRepo.FindOneAndUpdateAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CouponCode == x, u => u.Set(y => y.Status, Park.Enum.Status.Normal));
                        //});

                        foreach (var item in rightModel.RightsID.Split(','))
                        {
                            await dzDiscountUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CreateDate == DateTime.Now.ToString("yyyy-MM-dd") && u.Identify == item);
                        }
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

        /// <summary>
        /// 新城验证 单车牌单日是否可使用权益
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        protected async Task<DiscountService.ContractModel.ResponseModel> CheckDiscountUsedInfo(long mallID, long parkID, string plateNo, int type, long uid)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            //查询各种优惠的单车牌限制数
            var discount = await parkCouponWhiteListRepo.GetAsync(x => x.MallID == mallID && x.ParkID == parkID && x.Type == 1);
            if (discount != null)
            {
                int useNumberLimit = 0;
                switch (type)
                {
                    case 1:
                        useNumberLimit = discount.PlateUseNumberByMultiCoupon;
                        break;
                    case 2:
                        useNumberLimit = discount.PlateUseNumberByCoupon;
                        break;
                    case 3:
                        useNumberLimit = discount.PlateUseNumberByMallAllowance;
                        break;
                    case 4:
                        useNumberLimit = discount.PlateUseNumberByMemberRight;
                        break;
                    case 5:
                        useNumberLimit = discount.PlateUseNumberByBonusRight;
                        break;
                }
                if (useNumberLimit > 0)
                {
                    //查询该车牌当天的优惠使用记录
                    var useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == mallID && x.PlateNo == plateNo && x.CreateTime == DateTime.Now.Date, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                    if (useInfo != null)
                    {
                        //判断当前用户的各个权益 同车牌无限使用
                        var userUsedRight = useInfo.UserUsedRightList.FirstOrDefault(x => x.UID == uid);
                        if (userUsedRight != null)
                        {
                            //if (userUsedRight.TypeList.Contains(type))
                            //{
                            //    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            //    result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                            //    return result;
                            //}
                        }
                        //判断车辆限制的用户数
                        else if (useInfo.UserUsedRightList.Count >= useNumberLimit)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                            return result;
                        }
                    }
                }
            }
            return result;
        }
    }
}

