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
    /// 太古汇 定制停车券
    /// </summary>
    [ParameterCheck]
    public class TghCouponDiscountService : BaseDiscountService, IDiscountService
    {
        private DZCommonRightSetRepo dzCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();
        static readonly int pageSize = 200;

        public TghCouponDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }//

        ///// <summary>
        ///// 权益优惠类型 不可叠加券2
        ///// </summary>
        //readonly int type = 2;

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
            result.Data.ShowType = 0;

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
                 || request.CardTitle == Code.CodeEnum.Exception.GetDesc()
                )
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = "";
                m.Amount = 0;
                m.Minutes = 0;
                m.RightsType = 0;
                result.Data.RightsList.Add(m);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            if (request.Bonus == -2)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"您的会员卡已冻结";
                return result;
            }
            if (string.IsNullOrEmpty(request.RefID) && string.IsNullOrEmpty(request.CardNo))
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"非会员";
                return result;
            }

            //var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            //if (park == null)
            //{
            //    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
            //    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
            //    return result;
            //}
            try
            {
                var rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == request.MallID);
                if (rightsSet == null || rightsSet.TghConfigSet == null)
                {
                    result.Code = 0;
                    result.Message = "未配置优惠规则";
                    return result;
                }
                if (!rightsSet.TghConfigSet.UsedNumberDailyLimit.HasValue || rightsSet.TghConfigSet.UsedNumberDailyLimit <= 0)
                {
                    result.Code = 0;
                    result.Message = "未配置限制数量";
                    return result;
                }
                var extend = JObject.Parse(request.ExtendFields);
                var dayOfTime = rightsSet.TghConfigSet.DayOfTime;
                DateTime startTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddHours(dayOfTime) : DateTime.Now.Date.AddDays(-1).AddHours(dayOfTime);
                DateTime endTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddDays(1).AddHours(dayOfTime) : DateTime.Now.Date.AddHours(dayOfTime);
                var used = await dzDiscountUseInfoRepo.CheckUsedToday(request.MallID, request.UID, (string)extend["PlateNo"], startTime, endTime);
                if (used)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "您已享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                    return result;
                }

                //result.Data.IsShow = true;//展示
                //result.Data.SelectedMaxCount = whiteInfo.CouponLimitType == 1 ? (whiteInfo.CouponUseNumber - couponUseNumber) : 0;//后台只限制每日使用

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
                        int count = couponList.Data.Count;
                        int canUseCount = rightsSet.TghConfigSet.UsedNumberDailyLimit.Value > couponList.Data.Count ? couponList.Data.Count : rightsSet.TghConfigSet.UsedNumberDailyLimit.Value;
                        var list = couponList.Data.Where(x => x.InsteadMoney > 0).OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime).Take(rightsSet.TghConfigSet.UsedNumberDailyLimit.Value);
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = string.Join(",", list.Select(x => x.VCode).ToArray());
                        m.Amount = (int)Math.Round(list.Sum(x => x.InsteadMoney) * 100);
                        m.Minutes = 0;
                        m.RightsType = 0;
                        m.RightsName = string.Format("您拥有{0}张停车券，使用{1}张共抵扣{2}元", count, canUseCount, (m.Amount / (double)100.0).ToString("0.##"));
                        result.Data.RightsList.Add(m);
                        //foreach (var item in couponList.Data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                        //{
                        //    RightsModel m = new RightsModel();
                        //    m.OrderRecord = request.OrderRecord;
                        //    m.RightsID = item.VCode;
                        //    m.Amount = (int)Math.Round(item.InsteadMoney * 100);
                        //    m.Minutes = (int)item.InsteadTime;
                        //    m.RightsType = item.InsteadMoney > 0 ? 0 : 1;
                        //    if (m.RightsType == 0)
                        //    {
                        //        m.RightsName = string.Format("{0}元停车抵用券", (m.Amount / (double)100.0).ToString("0.##"));
                        //    }
                        //    else if (m.RightsType == 1)
                        //    {
                        //        m.RightsName = string.Format("{0}停车抵用券", Revert(m.Minutes));
                        //    }
                        //    result.Data.RightsList.Add(m);
                        //}
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc() + "|仅支持标准版|" + request.MallID;
                    return result;
                }

                result.Data.IsShow = result.Data.RightsList.Count > 0;
                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无停车券可用";
                result.Data.PanelTips = "一个车牌一天只能使用一次";//whiteInfo.CouponLimitType == 1 ? "每日可使用" + whiteInfo.CouponUseNumber + "张停车券" : "";//后台只限制每日使用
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
        /// 核销停车券 不可叠加券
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
                    var rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (rightsSet == null || rightsSet.TghConfigSet == null)
                    {
                        result.Code = 0;
                        result.Message = "未配置优惠规则";
                        return result;
                    }
                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    rightIds.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    try
                    {
                        if (!rightsSet.TghConfigSet.UsedNumberDailyLimit.HasValue || rightsSet.TghConfigSet.UsedNumberDailyLimit <= 0)
                        {
                            result.Code = 0;
                            result.Message = "未配置限制数量";
                            return result;
                        }
                        var dayOfTime = rightsSet.TghConfigSet.DayOfTime;
                        DateTime startTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddHours(dayOfTime) : DateTime.Now.Date.AddDays(-1).AddHours(dayOfTime);
                        DateTime endTime = DateTime.Now.Hour >= dayOfTime ? DateTime.Now.Date.AddDays(1).AddHours(dayOfTime) : DateTime.Now.Date.AddHours(dayOfTime);
                        var used = await dzDiscountUseInfoRepo.CheckUsedToday(request.MallID, request.UID, order.PlateNo, startTime, endTime);
                        if (used)
                        {
                            result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                            result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                            return result;
                        }
                        
                        if (rightsSet.TghConfigSet.UsedNumberDailyLimit.Value < useInfoList.Count)
                        {
                            result.Code = 0;
                            result.Message = "数量限制";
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
                                Mallcoo.Extensions.NLogFactory.Instance.Warn($"[TghCouponDiscountService]{result.Message}|{request.MallID}|{order.UID}");
                            }
                        }
                        catch { }
                    }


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

                    if (result.Code == 1)
                    {
                        foreach (var rightID in rightIds.Split(','))
                        {
                            DZDiscountUseInfo dzDiscountUseInfo = new DZDiscountUseInfo();
                            dzDiscountUseInfo.MallID = order.MallID;
                            dzDiscountUseInfo.ParkID = order.ParkID;
                            dzDiscountUseInfo.PlateNo = !string.IsNullOrEmpty(order.PlateNo) ? order.PlateNo : order.Barcode;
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

        /// <summary>
        /// 回滚停车券 不可叠加券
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
    }
}
//需求：
//优惠规则名称：商场停车券抵扣
//默认选中：不默认选中
//优惠规则描述：您拥有a张停车券，使用b张共抵扣c元
//优惠规则c端形式：勾选式

//规则：
//1. 在主动缴费中与消费优惠互斥
//2. 顺序排在该商场的消费优惠之后
//2. 该优惠规则每人/每天/每车限使用一次
//3. 上条规则的使用记录与该商场消费优惠用同一张表，即实现这个人or这个车当前使用过消费优惠后，即不可使用停车券优惠规则。在无感停车中，因为消费优惠在前，当一辆车使用过消费优惠后，还有待付金额再到该停车券优惠规则后，因为这辆车或人已经使用过了，所以不能是用停车券
//5. 优惠规则支持后台配置每个用户/车辆一次最多使用停车券数量，支持输入正整数
//4. 上面优惠描述中，a为用户共有多少张停车券；b为用户本次使用的数量，该数量最大不超过后台配置的数量，如果用户有的券不到后台配置的数量时，使用用户所有的券；c为使用这些券产生的合计优惠金额（该商场只有金额券）
