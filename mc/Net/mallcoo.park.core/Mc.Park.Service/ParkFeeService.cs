using Mc.CacheEntity;
using Mc.Park.Cache;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;
using Mc.Park.Entity;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.PayCenter.Client;
using Mc.MVip.Contract.Param;
using Mc.MallCardHelper;
using Mc.Park.Service.Open.ContractModel;
using Mc.Park.ThirdService.ContractModel;
using Org.BouncyCastle.Ocsp;
using Microsoft.AspNetCore.Http;
using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Protocol.Std;
using Mallcoo.XmlConfigHelper;

namespace Mc.Park.Service
{
    /// <summary>
    /// 车费处理逻辑
    /// </summary>
    public class ParkFeeService : BasicParkService
    {
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkOrderService parkOrderService = new ParkOrderService();
        protected static ParkDeduThirdService parkDeduThirdService = new ParkDeduThirdService();
        protected static TicketService ticketService = new TicketService();
        protected static ParkDiscountService parkDiscountService = new ParkDiscountService();
        protected static ParkCustomService parkCustomService = new ParkCustomService();
        protected static ParkThirdService parkThirdService = new ParkThirdService();
        protected static PorscheService porscheService = new PorscheService();
        protected static OrderNodeTaskService orderNodeTaskService = new OrderNodeTaskService();
        protected static IHttpContextAccessor _httpContextAccessor=RepositoryContainer.Resolve<IHttpContextAccessor>();


        #region 停车费服务

        /// <summary>
        /// 获取停车费 已废弃
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkFeeResponse> GetParkFee(long mallID, long parkID, long uid, string openId, string plateNo
            , string barcode, string cardNo, /*long couponID, 废用byming20161011*/ string couponCodes
            , bool isUseBonus, double chooseBonus, bool isUseMallAllowance, bool isUseVipRights = true
            , bool isUseOtherRights = true, bool isVerifyWaitPay = false, ParkFeeOrder order = null
            , bool isCreateOrder = false, PayType payType = PayType.AliPay, string couponName = "")
        {
            GetParkFeeResponse result = new GetParkFeeResponse();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();

            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                long waitPayOrderId = 0;
                UserCModel userRes = null;
                MallCardCModel mallCardRes = null;

                bool IsUseRights = true;//增加是否使用权益开关，默认是可以使用

                if (uid != 0)
                {
                    //获取用户
                    user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                    if (user.Code == 1 && user.Data != null)
                    {
                        #region 判断是否只有当前会员的绑定车辆才可使用优惠的逻辑，只有开关打开时才有效
                        var bindCar = await bindCarInfoRepo.GetAsync(x => x.UID == uid && x.PlateNo == plateNo && x.MallID == park.MallID && x.IsDel == false);
                        var config = await parkAuthConfigRepo.GetAsync(x => x.MallID == park.MallID && x.ParkID == park.ID);
                        if (config != null && config.IsRightsUsedOnlyByMember && bindCar == null)
                        {
                            IsUseRights = false;
                        }

                        #endregion

                        if (isVerifyWaitPay)
                        {
                            ParkFeeOrder waitPayOrder = null;
                            if (uid > 0)
                            {
                                if (!string.IsNullOrWhiteSpace(plateNo))
                                {
                                    waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                                }
                                else
                                {
                                    waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.Barcode == barcode && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                                }
                            }

                            if (waitPayOrder != null)
                            {
                                result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                                result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                                result.Data = new ParkFeeModel() { WaitPayOrderId = waitPayOrder.ID };
                                return result;
                            }

                            waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                            waitPayOrderId = waitPayOrder == null ? 0 : waitPayOrder.ID;
                        }

                        userRes = user.Data;
                        //获取会员卡
                        mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = true });
                        if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                    }
                }

                double freeAmount = 0;
                double freeMinutes = 0;

                #region 会员权益

                // 会员权益
                double rightAmount = 0;
                double rightMinutes = 0;
                string memberRightsInfo = string.Empty;
                string memeberRightID = string.Empty;
                if (mallCardRes != null)
                {
                    var rightLog = await memberRightsLogRepo.GetAsync(x => x.MallID == mallID && x.UID == uid
                        && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
                    var memRight = await parkDeduService.GetMemberRight(mallID, mallCardRes.CardNo, mallCardRes.Mobile, mallCard, park);
                    if (rightLog == null && memRight.Code == 1)
                    {
                        var memberRights = park.MemberRights.Find(x => x.MemberLevel == mallCardRes.CardTitle);
                        if (memberRights != null)
                        {
                            if (memberRights.RightType == Enum.MallAllowanceType.Cash)
                            {
                                rightAmount = memberRights.MemberAmount;
                                if (rightAmount > 0)
                                    memberRightsInfo = string.Format("{1}会员免<span>{0}元</span>停车费", (rightAmount / (double)100.0).ToString("f2"), mallCardRes.CardTitle);
                            }
                            else
                            {
                                rightMinutes = memberRights.MemberTime;
                                if (rightMinutes > 0)
                                    memberRightsInfo = string.Format("{1}会员免<span>{0}</span>停车费", rightMinutes.Revert(), mallCardRes.CardTitle);
                            }
                        }
                        if (isUseVipRights)
                        {
                            memeberRightID = memRight.Data.RightID;
                            freeAmount += rightAmount;
                            freeMinutes += rightMinutes;
                        }
                    }

                    if (rightLog != null && memRight.Code == 1)
                        memberRightsInfo = string.Format("{0}会员免<span>{1}</span>停车费", mallCardRes.CardTitle, mallCardRes.CardTitle.Equals("至尊卡") ? "全额" : "3小时");
                }
                #endregion

                #region 第三方特权
                string err = string.Empty;
                double privilegeAmount = 0;
                double privilegeMinutes = 0;
                string privilegeID = string.Empty;
                string privilegeInfo = string.Empty;
                if (park.IsHaveThirdPrivilege && mallCardRes != null)
                {
                    // TODO 调用三方接口取第三方特权  
                    var thirdParkDedu = parkDeduThirdService.GetThirdParkDedu(mallID, mallCardRes, order, out err);
                    if (thirdParkDedu != null)
                    {
                        privilegeMinutes = thirdParkDedu.DeduMinutes;
                        privilegeAmount = thirdParkDedu.DeduAmount;
                        privilegeID = thirdParkDedu.DeduIds;
                        if (privilegeMinutes > 0)
                            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>停车费", privilegeMinutes.Revert()) : thirdParkDedu.DeduInfo;
                        if (privilegeAmount > 0)
                            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>元停车费", (privilegeAmount / (double)100.0).ToString("f2")) : thirdParkDedu.DeduInfo;
                    }

                    if (isUseOtherRights)
                    {
                        freeAmount += privilegeAmount;
                        freeMinutes += privilegeMinutes;
                    }
                }
                #endregion

                #region 商场补贴
                // 商场补贴
                string allowanceID = string.Empty;
                double mallFreeAmount = 0;
                double mallFreeMinutes = 0;
                if (userRes != null && park.IsHaveMallAllowance && park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd)
                {
                    var allowance = await parkDeduService.GetMallAllowance(mallID, parkID, uid, mallCardRes != null ? mallCardRes.CardNo : "", mallCardRes != null ? mallCardRes.Mobile : "", user, mallCard);
                    if (allowance.Code == 1)
                    {
                        mallFreeMinutes = allowance.Data.AllowanceTime;
                        mallFreeAmount = allowance.Data.AllowanceAmount;

                        if (isUseMallAllowance)
                        {
                            allowanceID = allowance.Data.AllowanceID;
                            freeAmount += mallFreeAmount;
                            freeMinutes += mallFreeMinutes;
                        }
                    }
                }
                #endregion

                #region 停车券
                // 停车券
                double couponFreeAmount = 0;
                double couponFreeMinutes = 0;
                //if ((!string.IsNullOrWhiteSpace(couponCodes)) && userRes != null)
                //{
                //    var parkCouponList = await parkDeduService.GetParkCoupon(mallID, uid, parkID);
                //    if (parkCouponList.Data != null && parkCouponList.Data.Count > 0)
                //    {
                //        var coupon = parkCouponList.Data.FirstOrDefault(x => x.CouponId == couponCodes);
                //        couponFreeAmount = coupon != null ? coupon.CouponAmountOffset : 0;
                //        couponFreeMinutes = coupon != null ? coupon.CouponTimeOffset : 0;
                //    }

                //    freeAmount += couponFreeAmount;
                //    freeMinutes += couponFreeMinutes;
                //}

                //多张停车券
                if (!string.IsNullOrWhiteSpace(couponCodes) && !couponCodes.Equals("0") && userRes != null)
                {
                    //用户券集合
                    var parkCouponList = await parkDeduService.GetParkCoupon(mallID, uid, parkID, 1000);
                    if (parkCouponList.Data != null && parkCouponList.Data.Count > 0)
                    {
                        foreach (var coupon in parkCouponList.Data)
                        {
                            foreach (var checkCouponCode in couponCodes.Split(','))
                            {
                                if (coupon.CouponId.Equals(checkCouponCode))
                                {
                                    couponFreeAmount += coupon.CouponAmountOffset;
                                    couponFreeMinutes += coupon.CouponTimeOffset;
                                }
                            }
                        }
                    }

                    freeAmount += couponFreeAmount;
                    freeMinutes += couponFreeMinutes;
                }
                #endregion

                //var parkService = await ParkServiceFactory.CreateParkService(mallID);
                //var parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, mallCardRes != null ? mallCardRes.RefID : "",
                //    mallCardRes != null ? mallCardRes.CardNo : "", userRes != null ? userRes.Mobile : "", (int)freeMinutes, Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero), parkId: park.ParkCode);
                GetPaymentRequest request = new GetPaymentRequest();
                request.MallID = mallID;
                request.PID = parkID;
                request.PlateNo = plateNo;
                request.Barcode = barcode;
                request.CardNo = cardNo;
                request.MemberCardID = mallCardRes != null ? mallCardRes.RefID : "";
                request.MemberCardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                request.MemberMobile = userRes != null ? userRes.Mobile : "";
                request.FreeMinutes = (int)freeMinutes;
                request.FreeAmount = Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero);
                request.ParkCode = park.ParkCode;
                ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);

                if (parkFee.Code != 1)
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }

                #region 新版积分 by liukang 2017-6-12
                ParkBonusRules parkBonusRules = null;
                double needBonus = 0;
                double bonusFreeAmount = 0;
                double bonusFreeMinutes = 0;
                string bonusMsg = "";
                int newBonusConvertTimeUnit = 0;
                Dictionary<string, double> dic = new Dictionary<string, double>();
                DateTime time = DateTime.Now;
                List<double> bonusConvertTime = new List<double>();
                List<ParkBonusRules> newParkBonusRulesList = new List<ParkBonusRules>();
                int deductionType = 0;

                #region 老版本积分数据迁移
                if (park.PaymentSupportTypes.Contains(PaymentSupporType.Bonus))
                {
                    var bonusRulesID = 0;
                    var leastBonus = Math.Floor(park.BonusConvertUnit / park.BaseBonusConvertUnit * park.BonusConvertRules);//最少兑换单位：元→积分
                    bonusRulesID = park.ParkBonusRulesList.Count + 1;
                    parkBonusRules = new ParkBonusRules(bonusRulesID: bonusRulesID, bonusConvertTimeType: BonusConvertTimeType.AllTime, planEndTime: DateTime.Now, planStartTime: DateTime.Now,
                        maxBonbus: 0, leastBonus: leastBonus, newBonusConvertTime: 0, newBonusConvertRules: park.BonusConvertRules,
                        deductionType: 0, newBonusConvertUnit: park.BaseBonusConvertUnit, newIsOpenBonusUnit: park.IsOpenBonusUnit, bonusLimitType: 1, number: 0, newBonusConvertTimeUnit: 0);
                    park.ParkBonusRulesList.Add(parkBonusRules);
                    park.PaymentSupportTypes.Remove(PaymentSupporType.Bonus);
                    park.PaymentSupportTypes.Add(PaymentSupporType.NewBonus);

                    await parkRepo.UpdateOneAsync(x => x.ID == park.ID, park);
                }
                #endregion

                if (mallCardRes != null && mallCardRes.Bonus <= 0)
                    bonusMsg = "无积分可用";
                if (park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.NewBonus) && mallCardRes != null && mallCardRes.Bonus > 0)
                {
                    //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                    foreach (ParkBonusRules parkBonusRulesList in park.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                    {
                        switch (parkBonusRulesList.BonusConvertTimeType)
                        {
                            case Enum.BonusConvertTimeType.PlanTime:
                                if (time >= parkBonusRulesList.PlanStartTime && time <= parkBonusRulesList.PlanEndTime)
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.Holiday:
                                var calendarList = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);
                                if (calendarList.Contains(time.ToString("yyyy-MM-dd")))
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.Workday:
                                if (time.DayOfWeek != DayOfWeek.Saturday && time.DayOfWeek != DayOfWeek.Sunday)
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.Weekend:
                                if (time.DayOfWeek == DayOfWeek.Saturday || time.DayOfWeek == DayOfWeek.Sunday)
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.AllTime:
                                newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            default:
                                break;
                        }
                    }
                    if (newParkBonusRulesList != null && newParkBonusRulesList.Count > 0)
                    {
                        //当前时间段对应的积分规则
                        parkBonusRules = (ParkBonusRules)newParkBonusRulesList.Find(x => x.BonusConvertTimeType == newParkBonusRulesList.Min(y => y.BonusConvertTimeType));
                        deductionType = parkBonusRules.DeductionType;
                        //积分使用次数限制
                        if (parkBonusRules.BonusLimitType == 1 || (parkBonusRules.BonusLimitType == 0 && await parkBonusLogRepo.GetBonusNumber(mallID, parkID, uid, time) < parkBonusRules.Number))
                        {
                            //积分抵扣金额
                            if (parkBonusRules.DeductionType == 0)
                            {
                                //定制
                                double bonusRules = parkBonusRules.NewBonusConvertRules;
                                if (double.TryParse(mallID.GetDefaultConfig(mallCardRes.CardTitle), out bonusRules)) parkBonusRules.NewBonusConvertRules = bonusRules;

                                if (parkBonusRules.NewBonusConvertUnit == 0) parkBonusRules.NewBonusConvertUnit = 1;
                                if (parkBonusRules.NewIsOpenBonusUnit)
                                {
                                    if (parkBonusRules.LeastBonus == 0 || ((parkBonusRules.LeastBonus % parkBonusRules.NewBonusConvertRules) != 0)) parkBonusRules.LeastBonus = 1 * parkBonusRules.NewBonusConvertRules;
                                    //最小兑换单位对应积分数
                                    var leastBonusUnit = parkBonusRules.LeastBonus;
                                    //最小兑换单位对应金额数
                                    var leastBonusMoney = Math.Floor(leastBonusUnit / parkBonusRules.NewBonusConvertRules * parkBonusRules.NewBonusConvertUnit);
                                    //车费对应最大抵扣金额（向下取整）
                                    var leastMoney = Math.Ceiling(Math.Floor(parkFee.Data.NeedPayAmount / leastBonusMoney / (double)100.0) * leastBonusMoney);
                                    //车费最大抵扣积分（向下取整）
                                    var leastBonus = Math.Ceiling(leastMoney / parkBonusRules.NewBonusConvertUnit * parkBonusRules.NewBonusConvertRules);
                                    //需要使用积分
                                    needBonus = leastBonus >= mallCardRes.Bonus ? Math.Ceiling(Math.Floor(mallCardRes.Bonus / leastBonusUnit) * leastBonusUnit) : leastBonus;
                                    //设置了用户最多可使用
                                    if (parkBonusRules.MaxBonbus > 0)
                                        needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                    if (mallCardRes.Bonus < leastBonusUnit || needBonus == 0)
                                        bonusMsg = "当前积分暂不可抵扣车费";
                                }
                                else
                                {
                                    needBonus = Math.Ceiling(parkFee.Data.NeedPayAmount * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0) >= mallCardRes.Bonus ? mallCardRes.Bonus : Math.Ceiling(parkFee.Data.NeedPayAmount * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0);
                                    //设置了用户最多可使用
                                    if (parkBonusRules.MaxBonbus > 0)
                                        needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                }

                                bonusFreeAmount = Math.Round((needBonus / (parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0)), 0, MidpointRounding.AwayFromZero);
                                if (parkFee.Data.NeedPayAmount == 0) bonusMsg = "0元无需使用积分";
                                if (needBonus > 0) bonusMsg = string.Format("可使用{0}积分抵扣{1}元", needBonus, ((decimal)bonusFreeAmount / (decimal)100.0).ToString("f2"));
                                dic.Add(needBonus.ToString("f2"), bonusFreeAmount);
                                needBonus = 0;
                            }
                            //积分抵扣时长
                            else if (parkBonusRules.DeductionType == 1)
                            {
                                bonusMsg = "请选择抵扣积分项";
                                //最多可用积分
                                var mostBonus = Math.Floor(mallCardRes.Bonus / parkBonusRules.NewBonusConvertRules);
                                bonusConvertTime.Add(mostBonus);
                                //最多可用时长
                                var mostTime = Math.Ceiling(parkFee.Data.ParkingMinutes / ((parkBonusRules.NewBonusConvertTimeUnit == 0) ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60));
                                bonusConvertTime.Add(mostTime);
                                if (parkBonusRules.MaxBonbus > 0)
                                    bonusConvertTime.Add(Math.Floor(parkBonusRules.MaxBonbus / parkBonusRules.NewBonusConvertRules));

                                for (int i = (int)bonusConvertTime.Min(); i > 0; i--)
                                {
                                    dic.Add((parkBonusRules.NewBonusConvertRules * i).ToString("f2"), parkBonusRules.NewBonusConvertTime * i);
                                }
                                newBonusConvertTimeUnit = parkBonusRules.NewBonusConvertTimeUnit;

                                if (dic.Count == 0)
                                    bonusMsg = "当前积分暂不可抵扣车费";
                            }
                        }
                        else
                        {
                            bonusMsg = "您本日可用积分抵扣的次数不足";
                        }
                    }
                }

                if (chooseBonus > 0 && dic.ContainsKey(chooseBonus.ToString("f2"))) //判断是否非法操作
                {
                    if (parkBonusRules.DeductionType == 0)
                    {
                        needBonus = chooseBonus;
                        freeAmount += bonusFreeAmount;
                    }
                    else
                    {
                        needBonus = chooseBonus;
                        bonusFreeMinutes = parkBonusRules.NewBonusConvertTimeUnit == 0 ? dic[chooseBonus.ToString("f2")] : dic[chooseBonus.ToString("f2")] * 60;
                        freeMinutes += bonusFreeMinutes;
                    }

                    //parkFee.Data.FreeAmount += bonusFreeAmount;
                    // 测试用户使用积分时不再重复调用车场接口 20170531恢复使用积分调用车场接口
                    //parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, mallCardRes != null ? mallCardRes.RefID : "",
                    //mallCardRes != null ? mallCardRes.CardNo : "", userRes != null ? userRes.Mobile : "", (int)freeMinutes, Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero), parkId: park.ParkCode);
                    request = new GetPaymentRequest();
                    request.MallID = mallID;
                    request.PID = parkID;
                    request.PlateNo = plateNo;
                    request.Barcode = barcode;
                    request.CardNo = cardNo;
                    request.MemberCardID = mallCardRes != null ? mallCardRes.RefID : "";
                    request.MemberCardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                    request.MemberMobile = userRes != null ? userRes.Mobile : "";
                    request.FreeMinutes = (int)freeMinutes;
                    request.FreeAmount = Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero);
                    request.ParkCode = park.ParkCode;
                    parkFee = await parkThirdService.GetParkingPaymentInfo(request);

                    if (parkFee.Code != 1)
                    {
                        result.Code = parkFee.Code;
                        result.Message = parkFee.Message;
                        return result;
                    }
                }
                #endregion

                #region 构建返回数据
                result.Data = GetParkFeeData(parkFee.Data);
                //result.Data.DeductionType = parkBonusRules.DeductionType;
                result.Data.DeductionType = deductionType;
                result.Data.NewBonusConvertTimeUnit = newBonusConvertTimeUnit;
                result.Data.DicBonusConvertTime = dic;
                result.Data.IsSupportBonus = ((mallCardRes != null) && park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.NewBonus));
                result.Data.IsSupportCoupons = (park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.Coupon));
                result.Data.BonusMsg = bonusMsg;
                result.Data.BonusTip = isUseBonus && (!string.IsNullOrWhiteSpace(mallCard.Message)) ? mallCard.Message : "";
                result.Data.PlateNo = string.IsNullOrWhiteSpace(plateNo) ? "" : string.IsNullOrEmpty(parkFee.Data.PlateNo) ? plateNo : parkFee.Data.PlateNo;
                result.Data.Barcode = string.IsNullOrWhiteSpace(barcode) ? "" : string.IsNullOrEmpty(parkFee.Data.Barcode) ? barcode : parkFee.Data.Barcode;
                result.Data.MallAllowanceAmount = mallFreeAmount;
                result.Data.MallAllowanceTime = mallFreeMinutes;
                result.Data.Bonus = needBonus;
                result.Data.BonusOffsetAmount = bonusFreeAmount;
                result.Data.BonusOffsetTime = bonusFreeMinutes;
                result.Data.MemberRightAmount = rightAmount;
                result.Data.MemberRightTime = rightMinutes;
                result.Data.MemberRights = string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo;
                result.Data.ThirdPrivilegesAmount = privilegeAmount;
                result.Data.ThirdPrivilegesTime = privilegeMinutes;
                result.Data.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                result.Data.ThirdPrivileges = string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo;
                result.Data.IsAccessPC = park.IsAccessPC;
                result.Data.RigsterGuide = park.RegisterGuide;
                result.Data.WaitPayOrderId = waitPayOrderId;

                result.Data.MallName = park.MallName;
                result.Data.ParkName = park.ParkName;
                result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
                result.Data.DelayTime = park.DelayTime;
                result.Data.IsUseRights = IsUseRights;
                #endregion

                #region 创建订单
                if (isCreateOrder && order != null)
                {
                    // 与车场结算时金额为0元不创建订单，给予用户提示
                    if (!ConfigUtil.IsNotifyPark.Contains(mallID.ToString()) && parkFee.Data.ParkingFee == 0)
                    {
                        result.Code = Mall.Code.CodeEnum.Error.GetValue();
                        result.Message = "未进入计费时间范畴，请您尽快离场";
                        return result;
                    }

                    var freeMinutesCvrAmount = Math.Round(parkFee.Data.FreeAmount - freeAmount, 2, MidpointRounding.AwayFromZero);
                    freeMinutesCvrAmount = freeMinutesCvrAmount < 0 ? 0 : freeMinutesCvrAmount;

                    //edit by wulefu 2018-04-24 取消优惠平摊到所有的优惠中
                    //var memberRightsTimeCvrAmount = freeMinutes > 0 ? Math.Round(rightMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var privilegeTimeCvrAmount = freeMinutes > 0 ? Math.Round(privilegeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var mallFreeMinutesCvrAmount = freeMinutes > 0 ? Math.Round(mallFreeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var couponFreeMinutesCvrAmount = freeMinutes > 0 ? Math.Round(couponFreeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var bonusFreeMinutesCvrAmount = freeMinutes > 0 ? Math.Round(bonusFreeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    var memberRightsTimeCvrAmount = 0;
                    var privilegeTimeCvrAmount = 0;
                    var mallFreeMinutesCvrAmount = 0;
                    var couponFreeMinutesCvrAmount = 0;
                    var bonusFreeMinutesCvrAmount = 0;

                    order.MemberRightsID = memeberRightID;
                    order.MemberRights = isUseVipRights ? (string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo) : "无";
                    order.MemberRightTimeOffset = isUseVipRights ? rightMinutes : 0;
                    order.MemberRightAmountOffset = isUseVipRights ? rightAmount + memberRightsTimeCvrAmount : 0;
                    order.ThirdPrivilegeID = privilegeID;
                    order.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                    order.ThirdPrivileges = isUseOtherRights ? (string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo) : "无";
                    order.ThirdPrivilegeTimeOffset = isUseOtherRights ? privilegeMinutes : 0;
                    order.ThirdPrivilegeAmountOffset = isUseOtherRights ? privilegeAmount + privilegeTimeCvrAmount : 0;
                    order.MallAllowanceID = allowanceID;
                    order.MallTimeOffset = isUseMallAllowance ? mallFreeMinutes : 0;
                    order.MallAmountOffset = isUseMallAllowance ? mallFreeAmount + mallFreeMinutesCvrAmount : 0;
                    order.Bonus = isUseBonus ? needBonus : 0;
                    order.BonusAmountOffset = isUseBonus ? bonusFreeAmount + bonusFreeMinutesCvrAmount : 0;
                    order.BonusTimeOffset = isUseBonus ? bonusFreeMinutes : 0;
                    //add by wulefu 2018-01-22
                    //强制修改这两个字段
                    if (order.Bonus == 0)
                    {
                        order.BonusAmountOffset = 0;
                        order.BonusTimeOffset = 0;
                    }
                    order.CouponCodes = couponCodes;
                    order.CouponNames = couponName;
                    order.CouponAmountOffset = couponFreeAmount + couponFreeMinutesCvrAmount;
                    order.CouponTimeOffset = couponFreeMinutes;
                    order.FreeMinutes = freeMinutes;
                    order.FreeMinutesValue = freeMinutesCvrAmount;//< 0 ? 0 : freeMinutesCvrAmount;
                    order.FreeAmount = parkFee.Data.FreeAmount;
                    order.PlateNo = string.IsNullOrWhiteSpace(parkFee.Data.PlateNo) ? plateNo : parkFee.Data.PlateNo;
                    order.Barcode = string.IsNullOrWhiteSpace(parkFee.Data.Barcode) ? barcode : parkFee.Data.Barcode;
                    order.EntryTime = parkFee.Data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss");
                    order.Memo = string.Format("该单会员权益抵扣{0}分钟,抵扣{1}分，共抵扣{2}分，商场补贴抵扣{3}分钟，抵扣{4}分，共抵扣{5}分，停车券{6}抵扣{7}分钟，抵扣{8}分，共抵扣{9}分，积分{10}抵扣{11}分钟,抵扣{12}分,共抵扣{13}分,{14}抵扣{15}分钟,抵扣{16}分,共抵扣{17}分",
                        order.MemberRightTimeOffset, order.MemberRightAmountOffset, order.MemberRightAmountOffset, order.MallTimeOffset, order.MallAmountOffset, order.MallAmountOffset, couponCodes, couponFreeMinutes, couponFreeAmount, order.CouponAmountOffset, order.Bonus, order.BonusTimeOffset, order.BonusAmountOffset, order.BonusAmountOffset,
                        order.ThirdPrivilegeDescribe, order.ThirdPrivilegeTimeOffset, order.ThirdPrivilegeAmountOffset, order.ThirdPrivilegeAmountOffset);
                    if (parkFee.Extension.Count > 0)
                    {
                        order.Extensions = parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value;
                    }
                    order.FeeID = parkFee.Data.FeeId;
                    order.FeeAttachID = parkFee.Data.FeeAttachID;
                    order.MallID = mallID;
                    order.MallName = park.MallName;
                    order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
                    order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, payType);
                    order.OrderPrice = parkFee.Data.NeedPayAmount;
                    order.ParkID = parkID;
                    order.ThirdParkID = park.ParkID;
                    order.ThirdParkCode = string.IsNullOrWhiteSpace(parkFee.Data.ParkCode) ? park.ParkCode : parkFee.Data.ParkCode;
                    order.ThirdPayParkID = park.ThirdPayParkID;
                    order.PaidAmount = parkFee.Data.PaidAmount;
                    order.ParkingFee = parkFee.Data.ParkingFee;
                    order.ParkingTotalFee = parkFee.Data.ParkingTotalFee;
                    order.ParkingMinutes = parkFee.Data.ParkingMinutes;
                    order.PayType = payType;
                    order.UID = uid;
                    order.OpenId = openId;
                    order.ParkName = park.ParkName;
                    order.MemberInfo = new ParkMemberInfo(
                        userRes != null ? userRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.RefID : "",
                        mallCardRes != null ? mallCardRes.CardNo : "",
                        mallCardRes != null ? mallCardRes.CardTitle : "",
                        mallCardRes != null ? mallCardRes.Bonus : 0
                    ); 
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, (int)order.MemberRightAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.ThirdPrivilege, order.ThirdPrivilegeID, (int)order.ThirdPrivilegeTimeOffset, (int)order.ThirdPrivilegeAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, allowanceID, (int)order.MallTimeOffset, (int)order.MallAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, (int)order.CouponAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, (int)order.BonusAmountOffset));
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;// add by wulefu 2018-04-20
                    
                    //add by wulefu 201811-15
                    order.TotalDiscount = (int)(order.ParkingFee - order.OrderPrice);


                    #region 兼容新的"标准字段"(1商场补贴，2会员权益，3商场停车券，4积分)
                    order.StandardFeeIDs1 = order.MallAllowanceID;
                    order.StandardFeeAmountOffest1 = order.MallAmountOffset.ToString();
                    order.StandardFeeTimeOffset1 = order.MallTimeOffset.ToString();
                    order.StandardFeeName1 = "商场补贴";

                    order.StandardFeeIDs2 = order.MemberRightsID;
                    order.StandardFeeAmountOffest2 = order.MemberRightAmountOffset.ToString();
                    order.StandardFeeTimeOffset2 = order.MemberRightTimeOffset.ToString();
                    order.StandardFeeName2 = "会员权益";

                    order.StandardFeeIDs3 = order.CouponCodes;
                    order.StandardFeeAmountOffest3 = order.CouponAmountOffset.ToString();
                    order.StandardFeeTimeOffset3 = order.CouponTimeOffset.ToString();
                    order.StandardFeeName3 = "商场停车券";

                    order.StandardFeeIDs4 = order.Bonus.ToString();
                    order.StandardFeeAmountOffest4 = order.BonusAmountOffset.ToString();
                    order.StandardFeeTimeOffset4 = order.BonusTimeOffset.ToString();
                    order.StandardFeeName4 = "商场积分";

                    order.CustomFeeAmountOffest11 = order.ThirdPrivilegeAmountOffset.ToString("#.0");
                    order.CustomFeeName11 = (!string.IsNullOrWhiteSpace(order.ThirdPrivilegeDescribe) ? order.ThirdPrivilegeDescribe : "第三方优惠");
                    order.CustomFeeTimeOffset11 = order.ThirdPrivilegeTimeOffset.ToString("#.0");
                    order.CustomFeeIDs11 = order.ThirdPrivilegeID;

                    #endregion

                    #region 订单中增加流水号
                    //add by wulefu 2018-04-20
                    var enterInfo = await enterInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.ParkID == order.ParkID && x.CarStatus == 1, null, x => x.ID, SortType.Descending);
                    if (enterInfo != null)
                    {
                        order.SerialNumber = enterInfo.TradeID;
                    }
                    #endregion
                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                    ParkFeeOrderLog log = new ParkFeeOrderLog(order, "业务系统--->创建订单，订单状态为待支付");
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }
                #endregion
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        /// <summary>
        /// 获取停车费快照
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<GetParkFeeResponse> GetParkFeeSnapShot(long mallID, long parkID, long uid, long orderID)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            var order = await parkFeeOrderRepo.GetAsync(x => x.ID == orderID && x.MallID == mallID && x.UID == uid);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }
            if (order.OrderStatus != Park.Enum.PayOrderStatus.WaitPay)
            {
                result.Code = Code.CodeEnum.OrderOut.GetValue();
                result.Message = Code.CodeEnum.OrderOut.GetDesc();
                return result;
            }

            //var parkService = await ParkServiceFactory.CreateParkService(mallID);
            //var parkFee = await parkService.GetParkingPaymentInfo(order.PlateNo, order.Barcode, "", order.MemberInfo.CardID,
            //   order.MemberInfo.CardNo, order.MemberInfo.Mobile, 0, 0, parkId: park.ParkCode);
            GetPaymentRequest request = new GetPaymentRequest();
            request.MallID = mallID;
            request.PID = parkID;
            request.PlateNo = order.PlateNo;
            request.Barcode = order.Barcode;
            request.CardNo = "";
            request.MemberCardID = order.MemberInfo.CardID;
            request.MemberCardNo = order.MemberInfo.CardNo;
            request.MemberMobile = order.MemberInfo.Mobile;
            request.FreeMinutes = 0;
            request.FreeAmount = 0;
            request.ParkCode = park.ParkCode;
            ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);

            if (parkFee.Code != 1)
            {
                result.Code = parkFee.Code;
                result.Message = parkFee.Message;
                return result;
            }

            if (parkFee.Data.ParkingTotalFee != order.ParkingTotalFee)
            {
                await parkDeduService.CreateRefundOrder("", 0, "业务系统--->由于停车费发生变动，系统自动发起取消订单，创建回滚单", "由于停车费发生变动，系统自动发起取消订单", order);

                result.Code = Code.CodeEnum.ParkFeeChange.GetValue();
                result.Message = Code.CodeEnum.ParkFeeChange.GetDesc();
                return result;
            }

            result.Data = Mc.Util.ModelConverter.ConvertObject<ParkFeeOrder, ParkFeeModel>(order);
            result.Data.MallAllowanceAmount = order.MallAmountOffset;
            result.Data.MallAllowanceTime = order.MallTimeOffset;
            result.Data.CouponCode = order.CouponCodes;
            result.Data.CouponName = order.CouponNames;
            result.Data.CouponTimeOffset = order.CouponTimeOffset;
            result.Data.CouponAmountOffset = order.CouponAmountOffset;
            result.Data.BonusOffsetAmount = order.BonusAmountOffset;
            result.Data.BonusOffsetTime = order.BonusTimeOffset;
            result.Data.MemberRightAmount = order.MemberRightAmountOffset;
            result.Data.MemberRightTime = order.MemberRightTimeOffset;
            result.Data.MemberRights = order.MemberRights;
            result.Data.ThirdPrivilegesAmount = order.ThirdPrivilegeAmountOffset;
            result.Data.ThirdPrivilegesTime = order.ThirdPrivilegeTimeOffset;
            result.Data.ThirdPrivilegeDescribe = order.ThirdPrivilegeDescribe;
            result.Data.ThirdPrivileges = order.ThirdPrivileges;
            result.Data.NeedPayAmount = order.OrderPrice;
            result.Data.IsAccessPC = park.IsAccessPC;
            result.Data.ExpireTime = order.CreateTime.AddMinutes(Mc.Park.Service.ConfigUtil.ExpireMinutes).ToString();

            result.Data.MallName = park.MallName;
            result.Data.ParkName = park.ParkName;
            result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
            result.Data.DelayTime = park.DelayTime;
            result.Data.CarInputType = order.CarInputType;

            return result;
        }

        /// <summary>
        ///提交线下停车费订单
        /// </summary>
        /// <returns></returns>
        public async Task<SetParkFeeResponse> SetParkFee(long mallID, long parkID, long uid, string openId, string plateNo, string barcode, string feeId, string entryTime, int parkingMinutes, double parkingFee, PayType payType = PayType.AliPay, string extensions = "")
        {
            SetParkFeeResponse result = new SetParkFeeResponse();

            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                #region 创建订单
                ParkFeeOrder order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID
                                        && x.ParkID == parkID
                                        && x.PlateNo == plateNo
                                        && x.FeeID == feeId
                                        && x.OrderPrice == parkingFee
                                        && x.PayType == payType
                                        && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay
                                        && x.CreateTime > DateTime.Now.AddMinutes(-10)
                                    );
                if (order == null)
                {
                    order = new ParkFeeOrder();
                    order.MallID = mallID;
                    order.MallName = park.MallName;
                    order.FeeID = feeId;
                    order.PlateNo = plateNo;
                    order.Barcode = barcode;
                    order.EntryTime = entryTime;
                    order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
                    order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, payType);
                    order.OrderPrice = parkingFee;
                    order.ParkID = parkID;
                    order.ThirdParkID = park.ParkID;
                    order.ThirdParkCode = park.ParkCode;
                    order.ParkingFee = parkingFee;
                    order.ParkingTotalFee = parkingFee;
                    order.ParkingMinutes = parkingMinutes;
                    order.PayType = payType;
                    order.UID = uid;
                    order.OpenId = openId;
                    order.ParkName = park.ParkName;
                    order.PayChannel = 1;
                    order.MemberRights = "无";
                    order.Extensions = extensions;
                    order.VerifyStatus = Enum.VerifyStatus.VerifySuccess;
                    order.Memo = "线下扫码订单，仅提供线上支付功能";
                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                    ParkFeeOrderLog log = new ParkFeeOrderLog(order, "创建线下扫码订单，订单状态为待支付");
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }

                result.Data = Mc.Util.ModelConverter.ConvertObject<ParkFeeOrder, ParkFeeModel>(order);
                result.Data.NeedPayAmount = order.OrderPrice;
                #endregion
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        /// <summary>
        /// 支付停车费（仅支持1.0）
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkOrderResponse> PayParkFee(long mallID, long parkID, long uid, string openId, string plateNo, string barcode, string cardNo, string couponCodes, bool isUseBonus, double chooseBonus, bool isUseMallAllowance, bool isUseVipRights, bool isUseOtherRights, PayType payType, bool isCreateOrder = true, long orderID = 0)
        {
            PayOrderRequest payOrder = new PayOrderRequest();
            GetPayParkFeeResponse verifyRes = new GetPayParkFeeResponse();
            GetParkOrderResponse result = new GetParkOrderResponse();
            ParkFeeOrder order = new ParkFeeOrder();

            if (orderID == 0)
            {
                var parkFee = await GetParkFee(mallID, parkID, uid, openId, plateNo, barcode, cardNo, couponCodes, isUseBonus, chooseBonus, isUseMallAllowance, isUseVipRights, isUseOtherRights, false, order, isCreateOrder, payType);
                if (parkFee.Code != Mall.Code.CodeEnum.Success.GetValue())
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }

                //#region 核销抵扣
                //verifyRes = await parkDeduService.ParkDeduVerify(order);
                //#endregion
            }
            else
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID);
                if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                {
                    result.Code = Code.CodeEnum.OrderOut.GetValue();
                    result.Message = Code.CodeEnum.OrderOut.GetDesc();
                    return result;
                }
            }

            //if (order.VerifyStatus != Enum.VerifyStatus.VerifySuccess)
            //{
            //    // 创建退款单
            //    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, "业务系统--->发起支付核销失败，创建回滚单", "抵扣核销失败", order);

            //    result.Code = verifyRes.Code;
            //    result.Message = verifyRes.Message;
            //    return result;
            //}

            result.Data = parkOrderService.GetParkFeeOrderData(order);
            return result;
        }

        /// <summary>
        /// 支付停车费 (仅支持2.0)
        /// </summary>
        /// <returns></returns>
        public async Task<PayParkFeeResponse> PayParkFeeV2(long mallID, long parkID, long uid, string openId, string plateNo, string barcode, string cardNo, string couponCodes, string couponName, bool isUseBonus, double chooseBonus, bool isUseMallAllowance, bool isUseVipRights, bool isUseOtherRights, PayType payType, string returnUrl, bool isCreateOrder = true, long orderID = 0)
        {
            PayOrderRequest payOrder = new PayOrderRequest();
            GetPayParkFeeResponse verifyRes = new GetPayParkFeeResponse();
            PayParkFeeResponse result = new PayParkFeeResponse();
            ParkFeeOrder order = new ParkFeeOrder();

            if (orderID == 0)
            {
                var parkFee = await GetParkFee(mallID, parkID, uid, openId, plateNo, barcode, cardNo, couponCodes, isUseBonus, chooseBonus, isUseMallAllowance, isUseVipRights, isUseOtherRights, false, order, isCreateOrder, payType, couponName);
                if (parkFee.Code != Mall.Code.CodeEnum.Success.GetValue())
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }

                #region 核销抵扣
                verifyRes = await parkDeduService.ParkDeduVerify(order);
                #endregion
            }
            else
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID);
                if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                {
                    result.Code = Code.CodeEnum.OrderOut.GetValue();
                    result.Message = Code.CodeEnum.OrderOut.GetDesc();
                    return result;
                }
            }

            if (order.VerifyStatus != Enum.VerifyStatus.VerifySuccess)
            {
                // 创建退款单
                await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, "业务系统--->发起支付核销失败，创建回滚单", "抵扣核销失败", order);

                result.Code = verifyRes.Code;
                result.Message = verifyRes.Message;
                return result;
            }

            string payOrderId = string.Empty;
            if (order.OrderPrice == 0)
            {
                await PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.MemberPoint, order);
            }
            else
            {
                #region 请求支付中心生成支付订单
                payOrder.OrderNo = order.OrderTradeNo;
                payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                payOrder.MallId = order.MallID;
                payOrder.OrderDes = string.Format("停车费用-{1}-{2}-{0}元", payOrder.Amount, order.MallName, order.PlateNo);
                if (string.IsNullOrEmpty(order.PlateNo))
                {
                    payOrder.ExtendStr = "{\"小票号\":\"" + order.Barcode + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                }
                else
                {
                    payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                }
                payOrder.UserId = order.UID;
                payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes; //订单过期时间
                payOrder.PayTarget = 3;
                payOrder.ReturnUrl = string.Concat(returnUrl, order.ID, "&orid=", order.ID);
                payOrder.CreateTime = DateTime.Now;
                payOrder.RouteParam = new Dictionary<string, string>();
                payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());
                //add by wulefu 2018-01-31产品需要传车场ID
                payOrder.ParkingExtend = new ParkingExtenssion()
                {
                    AllowNoSecPay = false,
                    CarNumber = order.PlateNo,
                    ParkingId = order.ParkID.ToString(),
                    AliParkingId = ""
                };
                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);

                    result.Code = createPayOrder.Code;
                    result.Message = createPayOrder.Message;
                    return result;
                }
                payOrderId = createPayOrder.Data.PayOrderId;
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderID, payOrderId).Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->创建支付中心支付单,更新PayOrderID为{0}", payOrderId)));
                #endregion
            }

            result.Data = new PayParkFeeModelV2() { PayOrderId = payOrderId, OrderID = order.ID };
            return result;
        }

        /// <summary>
        /// 退款通知
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };

            var refundOrder = await parkFeeRefundOrderRepo.GetAsync(x => x.RefundOrderTradeNo == notify.RefundNo);
            if (refundOrder == null)
            {
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(notify.RefundNo, "退款服务--->退款订单未找到，终止退款"));
                return result;
            }

            if (notify.Success)
            {
                //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->订单金额退款成功"));
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->收到支付中心退款结果通知，退款结果：成功"));
                var order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == refundOrder.OrderTradeNo, x=>x.Set(u => u.ParkRefundStatus, Enum.ParkRefundStatus.RefundSuccess).Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundedPrice, refundOrder.RefundPrice).Set(u => u.RefundPaymentPlatformTradeNo, notify.TransactionId).Set(u => u.RefundStatus, Enum.RefundStatus.RefundSuccess).Set(u => u.UpdateTime, DateTime.Now)/*.Set(u => u.PayCenterRefundOrderID, notify.RefundId)*//*.Set(u=>u.RefundStatus, Enum.RefundStatus.DeduRefunding)*/);
                //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(notify.RefundNo, "退款服务--->订单金额退款成功"));
                //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(notify.RefundNo, "退款服务--->收到支付中心退款结果通知，退款结果：成功"));
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->收到支付中心退款结果通知，退款结果：成功"));

                //refundOrder.RefundedPrice = refundOrder.RefundPrice;
                //var refundDedu = await parkDeduService.ParkDeduPreRollBack(refundOrder.ID, refundOrder);
                //if (refundDedu.Code != 1)
                //{
                //    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.NeedRefundRetry).Set(u => u.UpdateTime, DateTime.Now));
                //}

                // 退款成功，进行处理,流水号核销返回
                if (CommonUtil.IsNosecPayType(order.PayType) && !string.IsNullOrWhiteSpace(order.PlateNo) && CommonUtil.IsVehicleNumber(order.PlateNo))
                {
                    await enterInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.PlateNo == order.PlateNo && x.GlobalSerialNumber == order.SerialNumber,
            x => x.Set(m => m.verifyStatus, Enum.VerifyStatus.NotVerify).Set(m => m.VSUpdateTime, DateTime.Now));
                }
            }
            else
            {
                var body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(refundOrder.OrderTradeNo, string.Format("退款服务--->收到支付中心退款结果通知，退款结果：失败，支付中心回调报文：{0}", body)));
                //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(refundOrder.OrderTradeNo, string.Format("退款服务--->订单金额退款失败，支付中心回调报文：{0}", body)));
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == refundOrder.OrderTradeNo, x => x.Set(u => u.ParkRefundStatus, Enum.ParkRefundStatus.RefundFail).Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.RefundFail).Set(u => u.UpdateTime, DateTime.Now));
                //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(notify.RefundNo, string.Format("退款服务--->订单金额退款失败，支付中心回调报文：{0}", body)));
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->收到支付中心退款结果通知，退款结果：失败，支付中心回调报文：{0}", body)));
            }

            return result;
        }

        /// <summary>
        /// 支付成功通知
        /// </summary>
        /// <param name="paymentPlatformTradeNo"></param>
        /// <param name="orderPrice"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<GetPayParkFeeResponse> PayParkFeeNotify(string orderTradeNo, double orderPrice, string paymentPlatformTradeNo, DateTime payTime, PayType payType)
        {
            string desc = string.Empty;
            ParkFeeOrderLog log = null;
            GetPayParkFeeResponse result = new GetPayParkFeeResponse();
            string memo = "订单找不到，无法获取订单备注";

            var order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == orderTradeNo && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            try
            {
                if (order == null)
                {
                    desc = string.Format("业务系统--->交易号为:{0}的待支付的订单找不到", orderTradeNo);
                    log = new ParkFeeOrderLog(orderTradeNo, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = desc;
                    return result;
                }

                memo = order.Memo;
                order.PayTime = payTime;
                order.PayType = payType;
                order.OrderStatus = Park.Enum.PayOrderStatus.Payed;
                order.PaymentPlatformTradeNo = string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? paymentPlatformTradeNo : string.Format("{0}+{1}", order.PaymentPlatformTradeNo, paymentPlatformTradeNo);
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayTime, payTime).Set(u => u.PayType, payType).Set(u => u.OrderStatus, Park.Enum.PayOrderStatus.Payed).Set(u => u.PaymentPlatformTradeNo, order.PaymentPlatformTradeNo));

                desc = string.Format("业务系统--->交易号为:{0}的待支付的订单更改状态为已支付", orderTradeNo);
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                if (order.OrderPrice != orderPrice)
                {
                    desc = string.Format("业务系统--->交易号为:{0}的已支付的订单价格不等于{1}", orderTradeNo, orderPrice);
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = desc;
                    return result;
                }

                #region 第三方特权核销
                if (!string.IsNullOrWhiteSpace(order.ThirdPrivilegeID))
                {
                    var err = string.Empty;
                    // TODO核销第三方特权                   
                    if (!parkDeduThirdService.UseThirdParkDedu(order.MallID, order, out err))
                    {
                        order.VerifyStatus = Enum.VerifyStatus.ThirdPrivilegeVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);
                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单券（ID:{1}）核销失败,原因：{2}", orderTradeNo, order.CouponCodes, err);
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code =2; //Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = desc;
                        return result;
                    }
                    else
                    {
                        try
                        {
                            var park = await parkRepo.GetAsync(x => x.ID == order.ParkID && x.MallID == order.MallID);
                            var sendRes = await McApi.GetInstance.SendTemplateMessage(new SendTemplateMessageRequest()
                            {
                                mid = order.MallID,
                                uid = order.UID,
                                parkFeeInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                                {
                                    DelayTime = park == null ? 15 : park.DelayTime,
                                    OrderPrice = order.OrderPrice,
                                    ParkingMinutes = order.ParkingMinutes,
                                    FreeMinutes = order.FreeMinutes
                                })
                            });

                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单推送微信模板消息成功,返回结果为{1}", orderTradeNo, Newtonsoft.Json.JsonConvert.SerializeObject(sendRes));
                            log = new ParkFeeOrderLog(order, desc);
                            await parkFeeOrderLogRepo.InsertAsync(log);
                        }
                        catch (Exception ex)
                        {
                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单推送微信模板消息异常,原因：{1}", orderTradeNo, ex.Message);
                            log = new ParkFeeOrderLog(order, desc);
                            await parkFeeOrderLogRepo.InsertAsync(log);
                        }
                    }

                }
                #endregion

                var verifyRes = await parkDeduService.ParkDeduVerify(order);
                if (order.VerifyStatus != Enum.VerifyStatus.VerifySuccess)
                {
                    result.Code = verifyRes.Code;
                    result.Message = verifyRes.Message;
                    return result;
                }

                //var parkService = await ParkServiceFactory.CreateParkService(order.MallID);
                //var parkFee = await parkService.PayParkingFee(order);
                //新版缴费接口
                GetPayParkingFeeRequest request = new GetPayParkingFeeRequest()
                {
                    MallID = order.MallID,
                    PID = order.ParkID,
                    PlateNo = order.PlateNo,
                    orderDetails = Newtonsoft.Json.JsonConvert.SerializeObject(order)
                };
                var parkFee = await parkThirdService.PayParkingFee(request);

                desc = string.Format("业务系统--->车场接口返回：{0}", (parkFee.Extension != null && parkFee.Extension.Count > 0) ? parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value : "");
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                if (parkFee.Code != 1 || !parkFee.Data)
                {
                    order.ExternCallStatus = Enum.ExternCallStatus.Fail;
                    order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-05-09
                    await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);

                    desc = string.Format("业务系统--->交易号为:{0}的订单,支付成功，通知车场失败，原因:{1}", orderTradeNo, parkFee.Message);
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    result.Code = parkFee.Code;
                    result.Message = desc;
                    return result;
                }

                order.ExternCallStatus = Enum.ExternCallStatus.Success;
                order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-05-09
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);

                desc = string.Format("业务系统--->交易号为:{0}的订单,支付成功，通知车场成功", orderTradeNo);
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);


                //if (order.UID > 0 || !string.IsNullOrWhiteSpace(order.OpenId))
                //{
                //    //记录常用车牌
                //    await commonPlateRepo.AddorUpdate(new CommonPlate(order.MallID, order.ParkID, order.UID, order.OpenId, order.PlateNo));
                //}
                //使用日志
                await parkDeduService.AddUseLog(order);

                result.Data = new PayParkFeeModel() { result = desc };

                return result;
            }
            catch (CustomException ex)
            {
                desc = string.Format("业务系统--->交易号为:{0}的待支付的订单处理时出现异常，异常信息：{1}", orderTradeNo, string.Concat(ex.Message, ex.StackTrace));
                log = new ParkFeeOrderLog(orderTradeNo, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                desc = string.Format("业务系统--->交易号为:{0}的待支付的订单处理时出现异常，异常信息：{1}", orderTradeNo, string.Concat(ex.Message, ex.StackTrace));
                log = new ParkFeeOrderLog(orderTradeNo, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            finally
            {
                //回滚会员权益
                if ((order != null) && ((order.VerifyStatus != Enum.VerifyStatus.VerifySuccess && order.VerifyStatus != VerifyStatus.RightVerifyFail) || (order.VerifyStatus == Enum.VerifyStatus.VerifySuccess && order.ExternCallStatus != Enum.ExternCallStatus.Success)) && (!string.IsNullOrWhiteSpace(order.MemberRightsID)))
                {
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == order.MemberRightsID && x.Status == Status.Freezed, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                    desc = string.Format("业务系统--->交易号为:{0}的订单缴费流程失败，会员权益回滚", orderTradeNo);
                    log = new ParkFeeOrderLog(orderTradeNo, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }

                //回滚商场补贴
                if ((order != null) && ((order.VerifyStatus != Enum.VerifyStatus.VerifySuccess && order.VerifyStatus != VerifyStatus.AllowanceVerifyFail) || (order.VerifyStatus == Enum.VerifyStatus.VerifySuccess && order.ExternCallStatus != Enum.ExternCallStatus.Success)) && (!string.IsNullOrWhiteSpace(order.MallAllowanceID)))
                {
                    await parkMallAllowanceRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == order.MallAllowanceID && x.Status == Status.Freezed, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                    desc = string.Format("业务系统--->交易号为:{0}的订单缴费流程失败，商场补贴回滚", orderTradeNo);
                    log = new ParkFeeOrderLog(orderTradeNo, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }

                log = new ParkFeeOrderLog(orderTradeNo, string.Format("业务系统--->{0}", memo));
                await parkFeeOrderLogRepo.InsertAsync(log);

                await Notify(order);  // 根据订单状态判断是否通知开发
            }
        }

        /// <summary>
        /// 支付成功通知
        /// </summary>
        /// <param name="paymentPlatformTradeNo"></param>
        /// <param name="orderPrice"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayParkFeeNotifyV2(string orderTradeNo, double orderPrice, string paymentPlatformTradeNo
            , DateTime payTime, Enum.PayType payType, ParkFeeOrder order = null, string user_id = "", string payOrderId = "",bool isParkSelf = false, string AppId = "")
        {
            string prePark = (isParkSelf ? "车场" : "");
            string desc = string.Empty;
            //string thirdTradeNo = ""; 
            ParkFeeOrderLog log = null;
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            string memo = "订单找不到，无法获取订单备注";
            if (order == null)
                order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == orderTradeNo /* && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay*/, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            try
            {
                if (order == null)
                {
                    desc = string.Format("业务系统--->交易号为:{0}的订单找不到", orderTradeNo);
                    log = new ParkFeeOrderLog(orderTradeNo, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = desc;
                    return result;
                }

                var isCalling = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.NotCall
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.Calling)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                if (isCalling == null)
                {
                    if (!(order.ExternCallStatus == ExternCallStatus.Fail || order.ExternCallStatus == ExternCallStatus.Success))
                    {
                        desc = $"业务系统--->收到{prePark}支付中心支付结果回调，回调通知正在处理中";
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = Code.CodeEnum.NotifyCalling.GetValue();
                        result.Message = Code.CodeEnum.NotifyCalling.GetDesc();
                        return result;
                    }
                }

                #region 服务商身份
                string FWSID = string.Empty;
                switch (payType)
                {
                    case PayType.AliAppPay:
                    case PayType.AliJsPay:
                    case PayType.AliNoSec:
                    case PayType.AliPay:
                    case PayType.AliPayWap:
                    case PayType.AliWapPay:
                    case PayType.AliMinPay:
                        FWSID = user_id;
                        break;
                    default:
                        FWSID = order.FWSIdentity;
                        break;
                }

                #endregion

                //在【主动缴费时】支付中心不会把订单改为已支付，只有通知了以后，在该函数中改为已支付
                //在【无感支付】中，在无感支付接口中已经把订单改为已支付，但支付宝在通知时再同步订单到支付
                //目前在小程序支付中和支付宝当面付目前有不确定的地方。
                if (order.OrderStatus != Park.Enum.PayOrderStatus.WaitPay)
                {
                    if (order.PayChannel == 2 || order.PayChannel == 1)
                    {
                        if (order.OrderStatus != Park.Enum.PayOrderStatus.Payed)
                        {
                            memo = "订单状态异常，已发起退款";
                            //现已不同步到支付宝 edit by wulefu 2019-11-21
                            //if (order.PayType == PayType.AliNoSec || order.PayType == PayType.AliJsPay)
                            //{
                            //    await ParkFeeOrderSync(order.OrderTradeNo, user_id, payOrderId, paymentPlatformTradeNo, payTime, null);
                            //}
                            // 创建退款单
                            await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, "免密支付超时,创建退款单进行退款", "免密支付超时", order);
                        }
                        if (order.PayType == PayType.WxNoSec || order.PayType == PayType.AliNoSec || order.PayType == PayType.CmbNoSecPay || order.PayType == PayType.JdNoSecPay
                            || order.PayType == PayType.WxPointNoSec)
                        {
                            //如果是微信免密支付，需要单独处理,加上支付宝免密支付 add by wulefu 20200114
                            order.PayTime = payTime;
                            order.PaymentPlatformTradeNo = paymentPlatformTradeNo;
                            order.PayOrderID = payOrderId;
                            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID,
                                x => x.Set(u => u.PayTime, payTime)
                                .Set(u => u.PaymentPlatformTradeNo, paymentPlatformTradeNo)
                                .Set(u => u.PayOrderID, payOrderId));
                        }
                        memo = $"收到{prePark}支付中心支付结果回调，支付状态修改为已支付（{payType}）";
                        log = new ParkFeeOrderLog(orderTradeNo, memo);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }
                    else
                    {
                        if (order.OrderStatus == Park.Enum.PayOrderStatus.Refunding || order.OrderStatus == Park.Enum.PayOrderStatus.RefundSuccess)
                        {
                            desc = $"业务系统--->收到{prePark}支付中心支付结果通知，交易已关闭，稍后自动进行退款";
                            log = new ParkFeeOrderLog(orderTradeNo, desc);
                            await parkFeeOrderLogRepo.InsertAsync(log);
                            //通知到来时，订单已进入取消状态，则创建退款单
                            await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, "取消订单补偿,创建退款单进行退款", "取消订单补偿", order);

                            if (order.PayStatus != Park.Enum.PayOrderStatus.Payed 
                                || (order.PayStatus == Park.Enum.PayOrderStatus.Payed && payType == PayType.WxNoSec)
                                || (order.PayStatus == Park.Enum.PayOrderStatus.Payed && payType == PayType.WxPointNoSec))
                            {
                                order.PayTime = payTime;
                                order.PayType = payType;
                                if (order.OrderPrice > 0)
                                {
                                    order.PayStatus = Park.Enum.PayOrderStatus.Payed;
                                }
                                if (string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo))
                                {
                                    order.PaymentPlatformTradeNo = paymentPlatformTradeNo;
                                }
                                else if (!string.IsNullOrWhiteSpace(paymentPlatformTradeNo) && (order.PaymentPlatformTradeNo + "+").IndexOf(paymentPlatformTradeNo + "+") < 0)
                                {
                                    order.PaymentPlatformTradeNo = $"{order.PaymentPlatformTradeNo}+{paymentPlatformTradeNo}";
                                }
                                //order.PaymentPlatformTradeNo = string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? paymentPlatformTradeNo 
                                //    : string.Format("{0}+{1}", order.PaymentPlatformTradeNo, paymentPlatformTradeNo);
                                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID,
                                   x => x.Set(u => u.PayTime, order.PayTime)
                                   .Set(u => u.PayType, order.PayType)
                                   .Set(u => u.PaymentPlatformTradeNo, order.PaymentPlatformTradeNo)
                                   .Set(u => u.PayStatus, order.PayStatus)
                                   .Set(u => u.FWSIdentity, FWSID)
                               );
                            }
                        }
                        else
                        {
                            desc = $"业务系统--->收到{prePark}支付中心支付结果回调，支付结果：已支付（{payType}）";
                            log = new ParkFeeOrderLog(orderTradeNo, desc);
                            await parkFeeOrderLogRepo.InsertAsync(log);

                            //线上免密支付通知补偿修改支付渠道信息,加上支付宝免密支付 add by wulefu 20200114
                            if (payType == PayType.WxNoSec || payType == PayType.WxPointNoSec
                                || payType == PayType.AliNoSec || order.PayType == PayType.CmbNoSecPay || order.PayType == PayType.JdNoSecPay)
                            {
                                order.PayTime = payTime;
                                order.PayType = payType;
                                if (order.OrderPrice > 0)
                                {
                                    order.PayStatus = Park.Enum.PayOrderStatus.Payed;
                                }
                                if (string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo))
                                {
                                    order.PaymentPlatformTradeNo = paymentPlatformTradeNo;
                                }
                                else if (!string.IsNullOrWhiteSpace(paymentPlatformTradeNo) && (order.PaymentPlatformTradeNo + "+").IndexOf(paymentPlatformTradeNo + "+") < 0)
                                {
                                    order.PaymentPlatformTradeNo = $"{order.PaymentPlatformTradeNo}+{paymentPlatformTradeNo}";
                                }
                                //order.PaymentPlatformTradeNo = string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? paymentPlatformTradeNo : string.Format("{0}+{1}", order.PaymentPlatformTradeNo, paymentPlatformTradeNo);
                                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID,
                                   x => x.Set(u => u.PayTime, order.PayTime)
                                   .Set(u => u.PayType, order.PayType)
                                   .Set(u => u.PaymentPlatformTradeNo, order.PaymentPlatformTradeNo)
                                   .Set(u => u.PayStatus, order.PayStatus)
                                   .Set(u => u.FWSIdentity, FWSID)
                               );
                            }
                        }
                        //desc = string.Format("业务系统--->交易号为:{0}的订单的状态非待支付", orderTradeNo);
                        //log = new ParkFeeOrderLog(orderTradeNo, desc);
                        //await parkFeeOrderLogRepo.InsertAsync(log);
                    }

                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.NotCall)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);

                    result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                    result.Message = desc;
                    return result;
                }

                memo = order.Memo;
                order.PayTime = payTime;
                order.PayType = payType;
                order.OrderStatus = Park.Enum.PayOrderStatus.Payed;
                if (order.OrderPrice > 0)
                {
                    order.PayStatus = Park.Enum.PayOrderStatus.Payed;
                }
                order.FWSIdentity = FWSID;
                order.PayCenterAppID = AppId;
                //order.ParkOrderStatus = ParkOrderStatus.Payed;//add by wulefu 2018-04-20
                order.PaymentPlatformTradeNo = string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? paymentPlatformTradeNo : string.Format("{0}+{1}", order.PaymentPlatformTradeNo, paymentPlatformTradeNo);
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID,
                    x => x.Set(u => u.PayTime, payTime)
                    .Set(u => u.PayType, payType)
                    .Set(u => u.OrderStatus, Park.Enum.PayOrderStatus.Payed)
                    .Set(u => u.PaymentPlatformTradeNo, order.PaymentPlatformTradeNo)
                    //.Set(u => u.ParkOrderStatus, order.ParkOrderStatus)
                    .Set(u => u.PayStatus, order.PayStatus)
                    .Set(u => u.FWSIdentity, FWSID)
                );

                //desc = string.Format("业务系统--->交易号为:{0}的待支付的订单更改状态为已支付", orderTradeNo);
                desc = $"业务系统--->收到{prePark}支付中心支付结果回调，支付结果：（已支付）";
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                //主动支付时同步接口---edit by wulefu2018-03-30
                //现已不同步到支付宝 edit by wulefu 2019-11-21
                //if (order.PayType == PayType.AliNoSec || order.PayType == PayType.AliJsPay)
                //{
                //    //await ParkFeeOrderSync("", "", "", "", DateTime.Now, order);
                //    await ParkFeeOrderSync(orderTradeNo, user_id, payOrderId, paymentPlatformTradeNo, payTime, null);
                //}

                if (order.OrderPrice != orderPrice)
                {
                    desc = string.Format("业务系统--->交易号为:{0}的已支付的订单价格不等于{1}", orderTradeNo, orderPrice);
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    //// 创建退款单
                    //await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, string.Format("{0},创建退款单进行退款", desc), "已支付的订单价格不符", order);

                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.NotCall)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);

                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = desc;
                    return result;
                }

                #region 第三方特权核销
                if (!string.IsNullOrWhiteSpace(order.ThirdPrivilegeID))
                {
                    var err = string.Empty;
                    // TODO核销第三方特权                   
                    if (!parkDeduThirdService.UseThirdParkDedu(order.MallID, order, out err))
                    {
                        order.VerifyStatus = Enum.VerifyStatus.ThirdPrivilegeVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);
                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单券（ID:{1}）核销失败,原因：{2}", orderTradeNo, order.CouponCodes, err);
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.NotCall)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);

                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = desc;
                        return result;
                    }
                    else
                    {
                        try
                        {
                            var park = await parkRepo.GetAsync(x => x.ID == order.ParkID && x.MallID == order.MallID);
                            var sendRes = await McApi.GetInstance.SendTemplateMessage(new SendTemplateMessageRequest()
                            {
                                mid = order.MallID,
                                uid = order.UID,
                                parkFeeInfo = Newtonsoft.Json.JsonConvert.SerializeObject(new
                                {
                                    DelayTime = park == null ? 15 : park.DelayTime,
                                    OrderPrice = order.OrderPrice,
                                    ParkingMinutes = order.ParkingMinutes,
                                    FreeMinutes = order.FreeMinutes
                                })
                            });

                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单推送微信模板消息成功,返回结果为{1}", orderTradeNo, Newtonsoft.Json.JsonConvert.SerializeObject(sendRes));
                            log = new ParkFeeOrderLog(order, desc);
                            await parkFeeOrderLogRepo.InsertAsync(log);
                        }
                        catch (Exception ex)
                        {
                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单推送微信模板消息异常,原因：{1}", orderTradeNo, ex.Message);
                            log = new ParkFeeOrderLog(order, desc);
                            await parkFeeOrderLogRepo.InsertAsync(log);
                        }
                    }

                }
                #endregion

                #region 定制核销
                result = await CustomParkDedu(order);
                #endregion


                //如果是失败订单怎直接返回
                var isFailOrder = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success || x.ParkOrderStatus == Enum.ParkOrderStatus.Payed)
               , x => x.Set(u => u.UpdateTime, DateTime.Now));
                if (isFailOrder != null)
                {
                    if (isFailOrder.ParkOrderStatus == Enum.ParkOrderStatus.Fail)
                    {
                        desc = $"业务系统--->收到{prePark}支付中心支付结果通知，线上停车场订单已完结（交易失败），稍后自动进行退款";
                        log = new ParkFeeOrderLog(orderTradeNo, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                        //通知到来时，订单已进入取消状态，则创建退款单
                        await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, "取消订单补偿,创建退款单进行退款", "取消订单补偿", order);
                    }
                    else if (isFailOrder.ParkOrderStatus == Enum.ParkOrderStatus.Success)
                    {
                        desc = $"业务系统--->收到{prePark}支付中心支付结果通知，线上停车场订单已完结（交易成功）";
                        log = new ParkFeeOrderLog(orderTradeNo, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }
                    else
                    {
                        desc = $"业务系统--->收到{prePark}支付中心支付结果通知，线上停车场订单已完结（已支付），稍后自动进行退款";
                        log = new ParkFeeOrderLog(orderTradeNo, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);
                    }

                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.NotCall)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);

                    result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                    result.Message = desc;
                    return result;
                }

                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && (x.ParkOrderStatus == Enum.ParkOrderStatus.WaitPay)
               , x => x.Set(u => u.UpdateTime, DateTime.Now).Set(u => u.ParkOrderStatus, Enum.ParkOrderStatus.Payed));


                //order.PaymentPlatformTradeNo = thirdTradeNo;

                //var parkService = await ParkServiceFactory.CreateParkService(order.MallID);
                //var parkFee = await parkService.PayParkingFee(order);
                //新版缴费接口
                GetPayParkingFeeRequest request = new GetPayParkingFeeRequest() {
                    MallID = order.MallID,
                    PID = order.ParkID,
                    PlateNo = order.PlateNo,
                    orderDetails = Newtonsoft.Json.JsonConvert.SerializeObject(order)
                };
                var parkFee = await parkThirdService.PayParkingFee(request);
       
         //order.PaymentPlatformTradeNo = string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo) ? paymentPlatformTradeNo : string.Format("{0}+{1}", order.PaymentPlatformTradeNo, paymentPlatformTradeNo);

                //desc = string.Format("业务系统--->车场接口返回：{0}", (parkFee.Extension != null && parkFee.Extension.Count > 0) ? parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value : "");
                //log = new ParkFeeOrderLog(order, desc);
                //await parkFeeOrderLogRepo.InsertAsync(log);

                if (parkFee.Code != 1 || !parkFee.Data)
                {
                    desc = $"通知车场结果：失败，车场接口返回内容：{((parkFee.Extension != null && parkFee.Extension.Count > 0) ? parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value : "")}";
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    order.ExternCallStatus = Enum.ExternCallStatus.Fail;
                    order.ParkOrderStatus = ParkOrderStatus.Fail;//add by wulefu 2018-04-20
                    await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);

                    //订单节点任务
                    await orderNodeTaskService.AddOrderNodeTask(order);

                    desc = $"线上停车场订单完结，更新订单状态为：交易失败，原因:{parkFee.Message}";
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    //desc = string.Format("业务系统--->交易号为:{0}的订单,支付成功，通知车场失败，原因:{1}", orderTradeNo, parkFee.Message);
                    //log = new ParkFeeOrderLog(order, desc);
                    //await parkFeeOrderLogRepo.InsertAsync(log);

                    // 创建退款单
                    //await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, string.Format("{0},创建退款单进行退款", desc), "通知车场失败");
                    await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, $"交易失败，订单准备回滚", "通知车场失败");

                    result.Code = parkFee.Code;
                    result.Message = desc;
                    return result;
                }

                desc = $"通知车场结果：成功，车场接口返回内容：{((parkFee.Extension != null && parkFee.Extension.Count > 0) ? parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value : "")}";
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20
                order.ExternCallStatus = Enum.ExternCallStatus.Success;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);

                //desc = string.Format("业务系统--->交易号为:{0}的订单,支付成功，通知车场成功", orderTradeNo);
                //log = new ParkFeeOrderLog(order, desc);
                //await parkFeeOrderLogRepo.InsertAsync(log);
                desc = $"线上停车场订单完结，更新订单状态为：交易成功";
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                //if (order.UID > 0 || !string.IsNullOrWhiteSpace(order.OpenId))
                //{
                //    //记录常用车牌
                //    await commonPlateRepo.AddorUpdate(new CommonPlate(order.MallID, order.ParkID, order.UID, order.OpenId, order.PlateNo));
                //}
                //使用日志
                await parkDeduService.AddUseLog(order);
                //result.Data = new PayParkFeeModel() { result = desc };

                //订阅入队
                try
                { 
                    PayParkFeeNotifyPubMsgModel enterOrExitNotifyPubMsgModel = new PayParkFeeNotifyPubMsgModel
                    {
                        MallID = order.MallID,
                        ParkName = order.ParkName,
                        PlateNo = order.PlateNo,
                        Time = DateTime.Now,
                        UID = order.UID,
                        OrderPrice = order.OrderPrice / 100.0,
                        FreeAmount = order.FreeAmount / 100.0,
                        Action = (order.PayChannel == 0 ? 1 : 2),
                        OrderTradeNo = order.OrderTradeNo,
                        ParkingMinutes = order.ParkingMinutes,
                        InTime = order.EntryTime,
                        Barcode = order.Barcode,
                        CarType = CommonUtil.GetCarType(order.PlateNo).GetValue(),
                        ParkOrderStatus = order.ParkOrderStatus.GetValue(),
                        PayStatus = order.PayStatus.GetValue()
                    };
                    var publishResult = RabbitMqHelper.RabbitClient.Publish(enterOrExitNotifyPubMsgModel, ConfigUtil.RabbitMq_PayParkFee_RouteKey, ConfigUtil.RabbitMq_PayParkFee);
                }
                catch { }
                #region 添加优惠信息 ， 修改到订单节点任务添加
                //try
                //{
                //    if(order.FreeAmount > 0)
                //    {
                //        #region 对目前20个（20190814）保留字段进行循环操作
                //        StringBuilder sb_id = new StringBuilder();
                //        StringBuilder sb_name = new StringBuilder();
                //        StringBuilder sb_amount = new StringBuilder();
                //        StringBuilder sb_time = new StringBuilder();
                //        List<DeductionLog> dList = new List<DeductionLog>();
                //        DeductionLog deductionLog = null;
                //        for(int i = 1; i < 21; i++)
                //        {
                //            sb_id.Clear();
                //            sb_name.Clear();
                //            sb_amount.Clear();
                //            sb_time.Clear();
                //            if (i <= 10)
                //            {
                //                sb_id.Append(CommonUtil.GetModelValue($"StandardFeeIDs{i}", order));
                //                sb_name.Append(CommonUtil.GetModelValue($"StandardFeeName{i}", order));
                //                sb_amount.Append(CommonUtil.GetModelValue($"StandardFeeAmountOffest{i}", order));
                //                sb_time.Append(CommonUtil.GetModelValue($"StandardFeeTimeOffset{i}", order));
                //            }
                //            else
                //            {
                //                sb_id.Append(CommonUtil.GetModelValue($"CustomFeeIDs{i}", order));
                //                sb_name.Append(CommonUtil.GetModelValue($"CustomFeeName{i}", order));
                //                sb_amount.Append(CommonUtil.GetModelValue($"CustomFeeAmountOffest{i}", order));
                //                sb_time.Append(CommonUtil.GetModelValue($"CustomFeeTimeOffset{i}", order));
                //            }
                //            if(!string.IsNullOrWhiteSpace(sb_amount.ToString()) || !string.IsNullOrWhiteSpace(sb_time.ToString()))
                //            {
                //                int amount = 0;
                //                int.TryParse(sb_amount.ToString(), out amount);
                //                int time = 0;
                //                int.TryParse(sb_time.ToString(), out time);
                //                if(amount > 0 || time > 0)
                //                {
                //                    deductionLog = new DeductionLog()
                //                    {
                //                        Identify = sb_id.ToString(),
                //                        Name = sb_name.ToString(),
                //                        Amount = sb_amount.ToString(),
                //                        Time = sb_time.ToString(),
                //                        CreateTime = DateTime.Now,
                //                        UID = order.UID,
                //                        PlateNo = order.PlateNo,
                //                        PayType = order.PayType,
                //                        PayChannel = order.PayChannel,
                //                        OrderCreateTime = order.CreateTime,
                //                        MallID = order.MallID,
                //                        OrderID = order.ID
                //                    };
                //                    dList.Add(deductionLog);
                //                }
                //                //await deductionLogRepo.InsertAsync(deductionLog);
                //            }
                //        }
                //        await deductionLogRepo.InsertBatchAsync(dList);

                //        #endregion
                //    }
                //}
                //catch{}
                #endregion
                return result;
            }
            catch (CustomException ex)
            {
                desc = string.Format("业务系统--->交易号为:{0}的待支付的订单处理时出现异常，异常信息：{1}", orderTradeNo, string.Concat(ex.Message, ex.StackTrace));
                log = new ParkFeeOrderLog(orderTradeNo, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                // 创建退款单
                //await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, string.Format("{0},创建退款单进行退款", desc), "内部异常");
                await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, $"交易失败，订单准备回滚", "内部异常");

                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                desc = string.Format("业务系统--->交易号为:{0}的待支付的订单处理时出现异常，异常信息：{1}", orderTradeNo, string.Concat(ex.Message, ex.StackTrace));
                log = new ParkFeeOrderLog(orderTradeNo, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                // 创建退款单
                //await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, string.Format("{0},创建退款单进行退款", desc), "内部异常");
                await parkDeduService.CreateRefundOrder(orderTradeNo, orderPrice, $"交易失败，订单准备回滚", "内部异常");

                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            finally
            {
                if (!order.NewVersion.HasValue)
                {
                    log = new ParkFeeOrderLog(orderTradeNo, string.Format("业务系统--->{0}", memo));
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }
                await Notify(order);  // 根据订单状态判断是否通知开发
                //订单节点任务
                await orderNodeTaskService.AddOrderNodeTask(order);
            }
        }

        /// <summary>
        /// 已废弃
        /// 专门做定制核销 add by wulefu-2018-02-25
        /// 标准核销包括商场补贴、积分、权益、停车券，这四项配置是在后台中配置，所以为标准核销
        /// 定制核销是由商场自定义需求决定，比如第三方优惠和其他优惠情况，很难在标准回滚中添加，原先已经实现了第三方优惠
        /// 所以该函数中只实现新的定制需求
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> CustomParkDedu(ParkFeeOrder order)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            try
            {
                #region 成都万象城10502
                //成都万象城需要对非会员进行优惠，扫码优惠，消费满100元可抵1小时，加总取整，付款结束以后需要对这些小票数据核销
                //小票数据存在第三方优惠字段中
                if (order.MallID == 10502)
                {
                    if (string.IsNullOrWhiteSpace(order.ThirdPrivilegeID) && !string.IsNullOrWhiteSpace(order.ThirdPrivileges))
                    {
                        try
                        {
                            //ThirdPrivileges存的是小票记录的ID集合，以逗号隔开
                            await ticketService.CheckAndUnCheckTicket(order.ThirdPrivileges, VerifyStatus.VerifySuccess);
                        }
                        catch
                        {

                        }
                    }

                    if (!string.IsNullOrWhiteSpace(order.ThirdPrivilegeID) && (order.ThirdPrivilegeAmountOffset > 0 || order.ThirdPrivilegeTimeOffset > 0))
                    {
                        string err = "";
                        //await parkDeduThirdService.UseThirdParkDedu(order.MallID, "1-CMLTMC", out err, Newtonsoft.Json.JsonConvert.SerializeObject(para));
                        //parkDeduThirdService.UseThirdParkDedu(order.MallID, order.MemberInfo.CardID, order.PlateNo, order.ParkingMinutes, order.EntryTime, order.PayTime.Value.ToString("yyyy-MM-dd"), order.Bonus, 0, 0, order.ThirdPrivilegeID, order.PayType.GetValue().ToString(), order.OrderPrice, out err)
                        var para = new
                        {
                            serialNo = order.OrderTradeNo,
                            parkingFee = order.ParkingFee
                        };
                        try
                        {
                            parkDeduThirdService.UseThirdParkDedu(10502, order, out err, Newtonsoft.Json.JsonConvert.SerializeObject(para));
                        }
                        catch { }
                    }

                    //存储优惠时间
                    //第三方优惠，权益，积分的优惠时间存入表中
                    double totalMinutes = 0;
                    totalMinutes = order.MemberRightTimeOffset + order.MemberRightAmountOffset * 0.12 + order.BonusTimeOffset + order.BonusAmountOffset * 0.12 + order.ThirdPrivilegeAmountOffset * 0.12 + order.ThirdPrivilegeTimeOffset;//1分钱=0.12分钟


                    ParkDiscount model = new ParkDiscount();
                    model.MallID = order.MallID;
                    model.PID = order.ParkID;
                    model.UID = order.UID;
                    model.Mobile = "";
                    model.DiscountMinutes = (decimal)totalMinutes;
                    model.DiscountAmount = 0;
                    model.CreateTime = DateTime.Now;
                    await parkDiscountRepo.InsertAsync(model);
                }
                #endregion

                #region 龙湖大兴天街10548
                if (order.MallID == 10548)
                {
                    if (order.ThirdPrivilegeAmountOffset > 0 && !string.IsNullOrWhiteSpace(order.ThirdPrivileges))
                    {
                        MallCardGetResponse mallCard = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = order.MallID, UserID = order.UID, ISRealBonus = false });
                        if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == Mc.ClientUser.Enum.SyncState.Success)
                        {
                            //核销龙湖CRM的停车券
                            string[] codelist = order.ThirdPrivileges.Split(',');
                            foreach (var item in codelist)
                            {
                                if (string.IsNullOrWhiteSpace(item)) { continue; }
                                try
                                {
                                    char[] Pattern = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
                                    string randomNum = "";//生成随机数
                                    int n = Pattern.Length;
                                    System.Random random = new Random(~unchecked((int)DateTime.Now.Ticks));
                                    for (int i = 0; i < 6; i++)
                                    {
                                        int rnd = random.Next(0, n);
                                        randomNum += Pattern[rnd];
                                    }

                                    string transID = DateTime.Now.ToString("yyyyMMddHHmmss") + randomNum;
                                    var argss = new
                                    {
                                        CheckMemberType = 1,
                                        CheckMemberKey = mallCard.Data.RefID,
                                        ClientSystemTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                        ParkingTime = order.ParkingMinutes,
                                        ParkingAmt = order.ParkingTotalFee.ToString("##0.##"),
                                        StoreID = 132,
                                        TerminalID = "0",
                                        ClientTransID = transID,
                                        MeidaType = 1,
                                        CouponCode = item
                                    };
                                    AnyParam para = new AnyParam()
                                    {
                                        Method = "CarParkCheckOut",
                                        //一会儿再修改字段值来获取
                                        Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(argss) },
                                        MallID = order.MallID
                                    };
                                    var parkCouponList = MallCardOutSideHelper.AnyMallCard(para);
                                    if (parkCouponList.Code == 1)
                                    {
                                        string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券成功,券码为{1}", order.OrderTradeNo, item);
                                        ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                                        await parkFeeOrderLogRepo.InsertAsync(log);
                                    }
                                    else
                                    {
                                        string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},失败原因：{2}", order.OrderTradeNo, item, parkCouponList.Message);
                                        ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                                        await parkFeeOrderLogRepo.InsertAsync(log);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},失败原因：{2}", order.OrderTradeNo, item, ex.Message);
                                    ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                                    await parkFeeOrderLogRepo.InsertAsync(log);
                                }
                            }
                        }
                    }
                }
                #endregion

                #region 广州国金IFC（2.0mallid=10164 2.0测试mallid=10165）
                if (order.MallID == 10164 || order.MallID == 10165)
                {
                    if (order.ThirdPrivilegeAmountOffset > 0 && !string.IsNullOrWhiteSpace(order.ThirdPrivileges))
                    {
                        MallCardGetResponse mallCard = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = order.MallID, UserID = order.UID, ISRealBonus = false });
                        if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == Mc.ClientUser.Enum.SyncState.Success)
                        {
                            //核销广州国金IFC的停车券
                            string[] codelist = order.ThirdPrivileges.Split(',');
                            for (int i = 0; i < codelist.Length; i = i + 2)
                            {
                                string item = codelist[i];
                                string itemvalue = codelist[i + 1];
                                long parkcode = 0; long parkcodevalue = 0;
                                if (!long.TryParse(item, out parkcode) || !long.TryParse(itemvalue, out parkcodevalue))
                                {
                                    string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},券码价值为{2},券码或券码价值不为整数", order.OrderTradeNo, item, itemvalue);
                                    ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                                    await parkFeeOrderLogRepo.InsertAsync(log);
                                }
                                try
                                {
                                    AnyParam para = new AnyParam()
                                    {
                                        Method = "UpdateCouponDisable",
                                        Args = new List<string>() {
                                        parkcode.ToString(),
                                        order.PlateNo,//"桂B12345",
                                        "1000353",//company
                                        order.FeeID,//"20180622141438838-1000443-A22FHB",
                                        parkcodevalue.ToString(),
                                        "1418905074084E5A95B7B080A7551696",//token
                                        ""
                                        },
                                        MallID = order.MallID
                                    };
                                    var parkCouponList = MallCardOutSideHelper.AnyMallCard(para);
                                    if (parkCouponList.Code == 1)
                                    {
                                        string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券成功,券码为{1}", order.OrderTradeNo, item);
                                        ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                                        await parkFeeOrderLogRepo.InsertAsync(log);
                                    }
                                    else
                                    {
                                        string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},失败原因：{2}", order.OrderTradeNo, item, parkCouponList.Message);
                                        ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                                        await parkFeeOrderLogRepo.InsertAsync(log);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    string desc = string.Format("业务系统--->交易号为:{0}的订单核销停车券失败,券码为{1},失败原因：{2}", order.OrderTradeNo, item, ex.Message);
                                    ParkFeeOrderLog log = new ParkFeeOrderLog(order.OrderTradeNo, desc);
                                    await parkFeeOrderLogRepo.InsertAsync(log);
                                }
                            }
                        }
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        /// <summary>
        /// 获取停车费(服务台) 已废弃
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkFeeResponse> GetParkFeeBackStage(long mallID, long parkID, string plateNo, string barcode, string cardNo, string mobile, ParkFeeOrder order = null, bool isCreateOrder = false, PayType payType = PayType.AliPay)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();

            try
            {
                MallCardCModel mallCardRes = null;
                if (!string.IsNullOrEmpty(cardNo) || !string.IsNullOrEmpty(mobile))
                {
                    //获取会员卡
                    mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, CardNO = cardNo, Mobile = mobile, IsOnlyThirdCRM = true });
                    if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                    else
                    {
                        result.Code = mallCard.Code;
                        result.Message = mallCard.Message;
                        return result;
                    }
                }
                var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                double freeAmount = 0;
                double freeMinutes = 0;

                #region 会员权益
                double rightAmount = 0;
                double rightMinutes = 0;
                string memberRightsInfo = string.Empty;
                string memeberRightID = string.Empty;
                if (mallCardRes != null)
                {
                    var memRight = await parkDeduService.GetMemberRight(mallID, mallCardRes.CardNo, mallCardRes.Mobile, mallCard, park);
                    if (memRight.Code == 1)
                    {
                        memeberRightID = memRight.Data.RightID;
                        var memberRights = park.MemberRights.Find(x => x.MemberLevel == mallCardRes.CardTitle);
                        if (memberRights != null)
                        {
                            if (memberRights.RightType == Enum.MallAllowanceType.Cash)
                            {
                                rightAmount = memberRights.MemberAmount;
                                if (rightAmount > 0)
                                    memberRightsInfo = string.Format("{1}会员<span>{0}元</span>免停车费", (rightAmount / (double)100.0), mallCardRes.CardTitle);
                            }
                            else
                            {
                                rightMinutes = memberRights.MemberTime;
                                if (rightMinutes > 0)
                                    memberRightsInfo = string.Format("{1}会员<span>{0}分钟</span>免停车费", rightMinutes, mallCardRes.CardTitle);
                            }
                        }
                    }

                    freeAmount = rightAmount;
                    freeMinutes = rightMinutes;
                }
                #endregion

                //var parkService = await ParkServiceFactory.CreateParkService(mallID);
                //var parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, mallCardRes != null ? mallCard.Data.RefID : "",
                //    mallCardRes != null ? mallCardRes.CardNo : "", mallCardRes != null ? mallCardRes.Mobile : "", (int)freeMinutes, Math.Ceiling(freeAmount), parkId: park.ParkCode);
                GetPaymentRequest request = new GetPaymentRequest();
                request.MallID = mallID;
                request.PID = parkID;
                request.PlateNo = plateNo;
                request.Barcode = barcode;
                request.CardNo = cardNo;
                request.MemberCardID = mallCardRes != null ? mallCard.Data.RefID : "";
                request.MemberCardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                request.MemberMobile = mallCardRes != null ? mallCardRes.Mobile : "";
                request.FreeMinutes = (int)freeMinutes;
                request.FreeAmount = Math.Ceiling(freeAmount);
                request.ParkCode = park.ParkCode;
                ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);

                if (parkFee.Code != 1)
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }

                #region 构建返回数据
                result.Data = GetParkFeeData(parkFee.Data);
                result.Data.PlateNo = string.IsNullOrWhiteSpace(plateNo) ? "" : plateNo;
                result.Data.Barcode = string.IsNullOrWhiteSpace(barcode) ? "" : barcode;
                result.Data.MemberRights = string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo;
                result.Data.RigsterGuide = park.RegisterGuide;
                result.Data.CardNo = mallCardRes != null ? mallCardRes.CardNo : "";
                result.Data.Mobile = mallCardRes != null ? mallCardRes.Mobile : "";
                #endregion

                #region 创建订单
                if (isCreateOrder && order != null)
                {
                    var freeMinutesCvrAmount = Math.Round(parkFee.Data.FreeAmount - freeAmount, 2, MidpointRounding.AwayFromZero);
                    var memberRightsTimeCvrAmount = freeMinutes > 0 ? Math.Round(rightMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;

                    order.MemberRightsID = memeberRightID;
                    order.MemberRights = string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo;
                    order.MemberRightTimeOffset = rightMinutes;
                    order.MemberRightAmountOffset = rightAmount + memberRightsTimeCvrAmount;
                    order.FreeMinutes = freeMinutes;
                    order.FreeMinutesValue = freeMinutesCvrAmount;
                    order.FreeAmount = parkFee.Data.FreeAmount;
                    order.PlateNo = string.IsNullOrWhiteSpace(parkFee.Data.PlateNo) ? plateNo : parkFee.Data.PlateNo;
                    order.Barcode = string.IsNullOrWhiteSpace(parkFee.Data.Barcode) ? barcode : parkFee.Data.Barcode;
                    order.EntryTime = parkFee.Data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss");
                    order.Memo = string.Format("该单会员权益抵扣{0}分钟,抵扣{1}分，共抵扣{2}分",
                        rightMinutes, rightAmount, rightAmount + memberRightsTimeCvrAmount);
                    order.Extensions = parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value;
                    order.FeeID = parkFee.Data.FeeId;
                    order.MallID = mallID;
                    order.MallName = park.MallName;
                    order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
                    order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, payType);
                    order.OrderPrice = parkFee.Data.NeedPayAmount;
                    order.ParkID = parkID;
                    order.ThirdParkID = park.ParkID;
                    order.ThirdParkCode = string.IsNullOrWhiteSpace(parkFee.Data.ParkCode) ? park.ParkCode : parkFee.Data.ParkCode;
                    order.PaidAmount = parkFee.Data.PaidAmount;
                    order.ParkingFee = parkFee.Data.ParkingFee;
                    order.ParkingTotalFee = parkFee.Data.ParkingTotalFee;
                    order.ParkingMinutes = parkFee.Data.ParkingMinutes;
                    order.PayType = payType;
                    order.OpenId = "";
                    order.ParkName = park.ParkName;
                    order.PayChannel = 1;//add by wulefu
                    order.MemberInfo = new ParkMemberInfo(
                        mallCardRes != null ? mallCardRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.RefID : "",
                        mallCardRes != null ? mallCardRes.CardNo : "",
                        mallCardRes != null ? mallCardRes.CardTitle : "",
                        mallCardRes != null ? mallCardRes.Bonus : 0
                    );
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, "", (int)order.MemberRightTimeOffset, (int)order.MemberRightAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, "", (int)order.MallTimeOffset, (int)order.MallAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, (int)order.CouponAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, (int)order.BonusAmountOffset));

                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                    ParkFeeOrderLog log = new ParkFeeOrderLog(order, "创建订单，订单状态为待支付");
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }
                #endregion
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }

        /// <summary>
        /// 支付停车费（服务台）
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkOrderResponse> PayParkFeeBackStage(long mallID, long parkID, string plateNo, string barcode, string cardNo, string mobile, PayType payType, bool isCreateOrder = true, long orderID = 0)
        {
            GetParkOrderResponse result = new GetParkOrderResponse();
            ParkFeeOrder order = new ParkFeeOrder();
            if (orderID == 0)
            {
                var parkFee = await GetParkFeeBackStage(mallID, parkID, plateNo, barcode, cardNo, mobile, order, isCreateOrder, payType);
                if (parkFee.Code != Mall.Code.CodeEnum.Success.GetValue())
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }
            }
            else
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID);
                if ((DateTime.Now - order.CreateTime).TotalMinutes > 14)
                {
                    result.Code = Code.CodeEnum.OrderOut.GetValue();
                    result.Message = Code.CodeEnum.OrderOut.GetDesc();
                    return result;
                }
            }

            result.Data = parkOrderService.GetParkFeeOrderData(order);
            return result;
        }


        /// <summary>
        /// 车场订单同步到支付宝
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<ParkFeeOrderSyncResponse> ParkFeeOrderSync(string orderNo, string userID, string payOrderID, string paymentPlatformTradeNo, DateTime payTime, ParkFeeOrder order = null)
        {
            ParkFeeOrderSyncResponse result = new ParkFeeOrderSyncResponse();
            try
            {
                if (order == null)
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == orderNo);
                    if (order == null)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message =  Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                    order.FWSIdentity = userID;
                    order.OpenId = userID;
                    order.PayOrderID = payOrderID;
                    order.PaymentPlatformTradeNo = paymentPlatformTradeNo;
                    order.PayTime = payTime;
                    order.OrderStatus = Park.Enum.PayOrderStatus.Payed;
                    order.PayType = PayType.AliNoSec;
                }

                if (!order.AliOrderSyncStatus)
                {
                    AlipayParkService alipayParkService = new AlipayParkService(order.MallID, "", "", "");
                    var orderSync = await alipayParkService.OrderSync(order: order);
                    if (orderSync.Code != 1)
                    {
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->交易号为:{0}的已支付的订单同步到支付宝失败,{1}", order.OrderTradeNo, orderSync.Message)));

                        result.Code = orderSync.Code;
                        result.Message = orderSync.Message;
                        return result;
                    }

                    order = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x
                                      .Set(u => u.AliOrderSyncStatus, true)
                                      .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->交易号为:{0}的已支付的订单同步到支付宝成功,{1}", order.OrderTradeNo, orderSync.Data)));
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            return result;
        }

        #endregion

        #region  龙湖车场重载方法 by wulefu 2018.1.8


        /// <summary>
        /// 支付停车费 (仅支持2.0)
        /// </summary>
        /// <returns></returns>
        public async Task<PayParkFeeResponse> PayParkFeeCustom(long mallID, long parkID, long uid, string openId,
            string plateNo, string barcode, string cardNo, string couponCodes, bool isUseBonus, double chooseBonus,
            bool isUseMallAllowance, bool isUseVipRights, bool isUseOtherRights, PayType payType, string returnUrl,
            string otherCouponCodes, double otherCouponValue,
            bool isCreateOrder = true, long orderID = 0)
        {
            PayOrderRequest payOrder = new PayOrderRequest();
            GetPayParkFeeResponse verifyRes = new GetPayParkFeeResponse();
            PayParkFeeResponse result = new PayParkFeeResponse();
            ParkFeeOrder order = new ParkFeeOrder();


            if (orderID == 0)
            {
                var parkFee = await parkCustomService.GetParkFeeLongfor(mallID, parkID, uid, openId, plateNo, barcode, cardNo, couponCodes
                    , isUseBonus, chooseBonus, isUseMallAllowance, isUseVipRights, isUseOtherRights
                    , false, order, isCreateOrder, payType, "", otherCouponCodes, otherCouponValue);
                if (parkFee.Code != Mall.Code.CodeEnum.Success.GetValue())
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }


                #region 核销抵扣
                verifyRes = await parkDeduService.ParkDeduVerify(order);
                #endregion
            }
            else
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID);
                if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                {
                    result.Code = Code.CodeEnum.OrderOut.GetValue();
                    result.Message = Code.CodeEnum.OrderOut.GetDesc();
                    return result;
                }
            }

            if (order.VerifyStatus != Enum.VerifyStatus.VerifySuccess)
            {
                // 创建退款单
                await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, "业务系统--->发起支付核销失败，创建回滚单", "抵扣核销失败", order);

                result.Code = verifyRes.Code;
                result.Message = verifyRes.Message;
                return result;
            }

            string payOrderId = string.Empty;
            if (order.OrderPrice == 0)
            {
                await PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.NoSelect, order);
            }
            else
            {
                #region 请求支付中心生成支付订单
                payOrder.OrderNo = order.OrderTradeNo;
                payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                payOrder.MallId = order.MallID;
                payOrder.OrderDes = string.Format("停车费用：{0}元", payOrder.Amount);
                payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                payOrder.UserId = order.UID;
                payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes; //订单过期时间
                payOrder.PayTarget = 3;
                //payOrder.ReturnUrl = string.Concat(returnUrl, order.ID, "&orid=", order.ID);
                payOrder.ReturnUrl = string.Concat(returnUrl, "?orderid=", order.ID);
                payOrder.CreateTime = DateTime.Now;
                payOrder.RouteParam = new Dictionary<string, string>();
                payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());

                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);

                    result.Code = createPayOrder.Code;
                    result.Message = createPayOrder.Message;
                    return result;
                }
                payOrderId = createPayOrder.Data.PayOrderId;
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderID, payOrderId).Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->创建支付中心支付单,更新PayOrderID为{0}", payOrderId)));
                #endregion
            }

            result.Data = new PayParkFeeModelV2() { PayOrderId = payOrderId, OrderID = order.ID };
            return result;
        }

        #endregion

        #region 成都万象城方法 add by wulefu 2018-02-25

        /// <summary>
        /// 获取停车费-----由于第三方优惠参数不同，需要定制 已废弃
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkFeeResponse> GetParkFeeHuaRun(long mallID, long parkID, long uid, string openId,
            string plateNo, string barcode, string cardNo, /*long couponID, 废用byming20161011*/ string couponCodes,
            bool isUseBonus, double chooseBonus, bool isUseMallAllowance, bool isUseVipRights = true, bool isUseOtherRights = true,
            bool isVerifyWaitPay = false, ParkFeeOrder order = null, bool isCreateOrder = false,
            PayType payType = PayType.AliPay, string couponName = ""
            , string otherCouponCodes = "", double otherCouponValue = 0)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();
            UserGetResponse user = new UserGetResponse();
            MallCardGetResponse mallCard = new MallCardGetResponse();

            try
            {
                var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                long waitPayOrderId = 0;
                UserCModel userRes = null;
                MallCardCModel mallCardRes = null;
                if (uid != 0)
                {
                    //获取用户
                    user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                    if (user.Code == 1 && user.Data != null)
                    {
                        if (isVerifyWaitPay)
                        {
                            ParkFeeOrder waitPayOrder = null;
                            if (!string.IsNullOrWhiteSpace(plateNo))
                            {
                                waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                            }
                            else
                            {
                                waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.Barcode == barcode && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                            }

                            if (waitPayOrder != null)
                            {
                                result.Code = Code.CodeEnum.WaitPayOrderExist.GetValue();
                                result.Message = Code.CodeEnum.WaitPayOrderExist.GetDesc();
                                result.Data = new ParkFeeModel() { WaitPayOrderId = waitPayOrder.ID };
                                return result;
                            }

                            waitPayOrder = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.OrderStatus == Park.Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes));
                            waitPayOrderId = waitPayOrder == null ? 0 : waitPayOrder.ID;
                        }

                        userRes = user.Data;
                        //获取会员卡
                        mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, UserID = uid, ISRealBonus = true });
                        if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) mallCardRes = mallCard.Data;
                    }
                }

                double freeAmount = 0;
                double freeMinutes = 0;

                #region 会员权益

                // 会员权益
                double rightAmount = 0;
                double rightMinutes = 0;
                string memberRightsInfo = string.Empty;
                string memeberRightID = string.Empty;
                if (mallCardRes != null)
                {
                    var rightLog = await memberRightsLogRepo.GetAsync(x => x.MallID == mallID && x.UID == uid
                        && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
                    var memRight = await parkDeduService.GetMemberRight(mallID, mallCardRes.CardNo, mallCardRes.Mobile, mallCard, park);
                    if (rightLog == null && memRight.Code == 1)
                    {
                        var memberRights = park.MemberRights.Find(x => x.MemberLevel == mallCardRes.CardTitle);
                        if (memberRights != null)
                        {
                            if (memberRights.RightType == Enum.MallAllowanceType.Cash)
                            {
                                rightAmount = memberRights.MemberAmount;
                                if (rightAmount > 0)
                                    memberRightsInfo = string.Format("{1}会员免<span>{0}元</span>停车费", (rightAmount / (double)100.0).ToString("f2"), mallCardRes.CardTitle);
                            }
                            else
                            {
                                rightMinutes = memberRights.MemberTime;
                                if (rightMinutes > 0)
                                    memberRightsInfo = string.Format("{1}会员免<span>{0}</span>停车费", rightMinutes.Revert(), mallCardRes.CardTitle);
                            }
                        }
                        if (isUseVipRights)
                        {
                            memeberRightID = memRight.Data.RightID;
                            freeAmount += rightAmount;
                            freeMinutes += rightMinutes;
                        }
                    }

                    if (rightLog != null && memRight.Code == 1)
                        memberRightsInfo = string.Format("{0}会员免<span>{1}</span>停车费", mallCardRes.CardTitle, mallCardRes.CardTitle.Equals("至尊卡") ? "全额" : "3小时");
                }
                #endregion

                #region 商场补贴
                // 商场补贴
                string allowanceID = string.Empty;
                double mallFreeAmount = 0;
                double mallFreeMinutes = 0;
                if (userRes != null && park.IsHaveMallAllowance && park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd)
                {
                    var allowance = await parkDeduService.GetMallAllowance(mallID, parkID, uid, mallCardRes != null ? mallCardRes.CardNo : "", mallCardRes != null ? mallCardRes.Mobile : "", user, mallCard);
                    if (allowance.Code == 1)
                    {
                        mallFreeMinutes = allowance.Data.AllowanceTime;
                        mallFreeAmount = allowance.Data.AllowanceAmount;

                        if (isUseMallAllowance)
                        {
                            allowanceID = allowance.Data.AllowanceID;
                            freeAmount += mallFreeAmount;
                            freeMinutes += mallFreeMinutes;
                        }
                    }
                }
                #endregion

                //定制查费接口不改造
                var parkService = await ParkServiceFactory.CreateParkService(mallID, parkID);
                var parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, mallCardRes != null ? mallCardRes.RefID : "",
                    mallCardRes != null ? mallCardRes.CardNo : "", userRes != null ? userRes.Mobile : "", (int)freeMinutes, Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero), parkId: park.ParkCode);
                if (parkFee.Code != 1)
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }

                #region 新版积分 by liukang 2017-6-12
                ParkBonusRules parkBonusRules = null;
                double needBonus = 0;
                double bonusFreeAmount = 0;
                double bonusFreeMinutes = 0;
                string bonusMsg = "";
                int newBonusConvertTimeUnit = 0;
                Dictionary<string, double> dic = new Dictionary<string, double>();
                DateTime time = DateTime.Now;
                List<double> bonusConvertTime = new List<double>();
                List<ParkBonusRules> newParkBonusRulesList = new List<ParkBonusRules>();
                int deductionType = 0;

                #region 老版本积分数据迁移
                if (park.PaymentSupportTypes.Contains(PaymentSupporType.Bonus))
                {
                    var bonusRulesID = 0;
                    var leastBonus = Math.Floor(park.BonusConvertUnit / park.BaseBonusConvertUnit * park.BonusConvertRules);//最少兑换单位：元→积分
                    bonusRulesID = park.ParkBonusRulesList.Count + 1;
                    parkBonusRules = new ParkBonusRules(bonusRulesID: bonusRulesID, bonusConvertTimeType: BonusConvertTimeType.AllTime, planEndTime: DateTime.Now, planStartTime: DateTime.Now,
                        maxBonbus: 0, leastBonus: leastBonus, newBonusConvertTime: 0, newBonusConvertRules: park.BonusConvertRules,
                        deductionType: 0, newBonusConvertUnit: park.BaseBonusConvertUnit, newIsOpenBonusUnit: park.IsOpenBonusUnit, bonusLimitType: 1, number: 0, newBonusConvertTimeUnit: 0);
                    park.ParkBonusRulesList.Add(parkBonusRules);
                    park.PaymentSupportTypes.Remove(PaymentSupporType.Bonus);
                    park.PaymentSupportTypes.Add(PaymentSupporType.NewBonus);

                    await parkRepo.UpdateOneAsync(x => x.ID == park.ID, park);
                }
                #endregion

                if (mallCardRes != null && mallCardRes.Bonus <= 0)
                    bonusMsg = "无积分可用";
                if (park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.NewBonus) && mallCardRes != null && mallCardRes.Bonus > 0)
                {
                    //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                    foreach (ParkBonusRules parkBonusRulesList in park.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                    {
                        switch (parkBonusRulesList.BonusConvertTimeType)
                        {
                            case Enum.BonusConvertTimeType.PlanTime:
                                if (time >= parkBonusRulesList.PlanStartTime && time <= parkBonusRulesList.PlanEndTime)
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.Holiday:
                                var calendarList = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);
                                if (calendarList.Contains(time.ToString("yyyy-MM-dd")))
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.Workday:
                                if (time.DayOfWeek != DayOfWeek.Saturday && time.DayOfWeek != DayOfWeek.Sunday)
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.Weekend:
                                if (time.DayOfWeek == DayOfWeek.Saturday || time.DayOfWeek == DayOfWeek.Sunday)
                                    newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            case Enum.BonusConvertTimeType.AllTime:
                                newParkBonusRulesList.Add(parkBonusRulesList);
                                break;
                            default:
                                break;
                        }
                    }
                    if (newParkBonusRulesList != null && newParkBonusRulesList.Count > 0)
                    {
                        //当前时间段对应的积分规则
                        parkBonusRules = (ParkBonusRules)newParkBonusRulesList.Find(x => x.BonusConvertTimeType == newParkBonusRulesList.Min(y => y.BonusConvertTimeType));
                        deductionType = parkBonusRules.DeductionType;
                        //积分使用次数限制
                        if (parkBonusRules.BonusLimitType == 1 || (parkBonusRules.BonusLimitType == 0 && await parkBonusLogRepo.GetBonusNumber(mallID, parkID, uid, time) < parkBonusRules.Number))
                        {
                            //积分抵扣金额
                            if (parkBonusRules.DeductionType == 0)
                            {
                                //定制
                                double bonusRules = parkBonusRules.NewBonusConvertRules;
                                if (double.TryParse(mallID.GetDefaultConfig(mallCardRes.CardTitle), out bonusRules)) parkBonusRules.NewBonusConvertRules = bonusRules;

                                if (parkBonusRules.NewBonusConvertUnit == 0) parkBonusRules.NewBonusConvertUnit = 1;
                                if (parkBonusRules.NewIsOpenBonusUnit)
                                {
                                    if (parkBonusRules.LeastBonus == 0 || ((parkBonusRules.LeastBonus % parkBonusRules.NewBonusConvertRules) != 0)) parkBonusRules.LeastBonus = 1 * parkBonusRules.NewBonusConvertRules;
                                    //最小兑换单位对应积分数
                                    var leastBonusUnit = parkBonusRules.LeastBonus;
                                    //最小兑换单位对应金额数
                                    var leastBonusMoney = Math.Floor(leastBonusUnit / parkBonusRules.NewBonusConvertRules * parkBonusRules.NewBonusConvertUnit);
                                    //车费对应最大抵扣金额（向下取整）
                                    var leastMoney = Math.Ceiling(Math.Floor(parkFee.Data.NeedPayAmount / leastBonusMoney / (double)100.0) * leastBonusMoney);
                                    //车费最大抵扣积分（向下取整）
                                    var leastBonus = Math.Ceiling(leastMoney / parkBonusRules.NewBonusConvertUnit * parkBonusRules.NewBonusConvertRules);
                                    //需要使用积分
                                    needBonus = leastBonus >= mallCardRes.Bonus ? Math.Ceiling(Math.Floor(mallCardRes.Bonus / leastBonusUnit) * leastBonusUnit) : leastBonus;
                                    //设置了用户最多可使用
                                    if (parkBonusRules.MaxBonbus > 0)
                                        needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                    if (mallCardRes.Bonus < leastBonusUnit || needBonus == 0)
                                        bonusMsg = "当前积分暂不可抵扣车费";
                                }
                                else
                                {
                                    needBonus = Math.Ceiling(parkFee.Data.NeedPayAmount * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0) >= mallCardRes.Bonus ? mallCardRes.Bonus : Math.Ceiling(parkFee.Data.NeedPayAmount * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0);
                                    //设置了用户最多可使用
                                    if (parkBonusRules.MaxBonbus > 0)
                                        needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                }

                                bonusFreeAmount = Math.Round((needBonus / (parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0)), 0, MidpointRounding.AwayFromZero);
                                if (parkFee.Data.NeedPayAmount == 0) bonusMsg = "0元无需使用积分";
                                if (needBonus > 0) bonusMsg = string.Format("可使用{0}积分抵扣{1}元", needBonus, ((decimal)bonusFreeAmount / (decimal)100.0).ToString("f2"));
                                dic.Add(needBonus.ToString("f2"), bonusFreeAmount);
                                needBonus = 0;
                            }
                            //积分抵扣时长
                            else if (parkBonusRules.DeductionType == 1)
                            {
                                bonusMsg = "请选择抵扣积分项";
                                //最多可用积分
                                var mostBonus = Math.Floor(mallCardRes.Bonus / parkBonusRules.NewBonusConvertRules);
                                bonusConvertTime.Add(mostBonus);
                                //最多可用时长
                                var mostTime = Math.Ceiling(parkFee.Data.ParkingMinutes / ((parkBonusRules.NewBonusConvertTimeUnit == 0) ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60));
                                bonusConvertTime.Add(mostTime);
                                if (parkBonusRules.MaxBonbus > 0)
                                    bonusConvertTime.Add(Math.Floor(parkBonusRules.MaxBonbus / parkBonusRules.NewBonusConvertRules));

                                for (int i = (int)bonusConvertTime.Min(); i > 0; i--)
                                {
                                    dic.Add((parkBonusRules.NewBonusConvertRules * i).ToString("f2"), parkBonusRules.NewBonusConvertTime * i);
                                }
                                newBonusConvertTimeUnit = parkBonusRules.NewBonusConvertTimeUnit;

                                if (dic.Count == 0)
                                    bonusMsg = "当前积分暂不可抵扣车费";
                            }
                        }
                        else
                        {
                            bonusMsg = "您本日可用积分抵扣的次数不足";
                        }
                    }
                }

                if (chooseBonus > 0 && dic.ContainsKey(chooseBonus.ToString("f2"))) //判断是否非法操作
                {
                    if (parkBonusRules.DeductionType == 0)
                    {
                        needBonus = chooseBonus;
                        freeAmount += bonusFreeAmount;
                    }
                    else
                    {
                        needBonus = chooseBonus;
                        bonusFreeMinutes = parkBonusRules.NewBonusConvertTimeUnit == 0 ? dic[chooseBonus.ToString("f2")] : dic[chooseBonus.ToString("f2")] * 60;
                        freeMinutes += bonusFreeMinutes;
                    }

                }
                #endregion


                #region 第三方特权
                string err = string.Empty;
                double privilegeAmount = 0;
                double privilegeMinutes = 0;
                string privilegeID = string.Empty;
                string privilegeInfo = string.Empty;
                if (park.IsHaveThirdPrivilege && mallCardRes != null)
                {
                    var para = new
                    {
                        parkingFee = parkFee.Data.ParkingFee.ToString()
                    };
                    // TODO 调用三方接口取第三方特权  
                    //var thirdParkDedu = parkDeduThirdService.GetThirdParkDedu(mallID, mallCardRes.RefID, out err, Newtonsoft.Json.JsonConvert.SerializeObject(para));//1-CMLTMC
                    var thirdParkDedu = parkDeduThirdService.GetThirdParkDedu(mallID, mallCardRes, order, out err, Newtonsoft.Json.JsonConvert.SerializeObject(para));

                    if (thirdParkDedu != null)
                    {
                        privilegeMinutes = thirdParkDedu.DeduMinutes;
                        privilegeAmount = thirdParkDedu.DeduAmount;
                        privilegeID = thirdParkDedu.DeduIds;
                        if (privilegeMinutes > 0)
                            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>停车费", privilegeMinutes.Revert()) : thirdParkDedu.DeduInfo;
                        if (privilegeAmount > 0)
                            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>元停车费", (privilegeAmount / (double)100.0).ToString("f2")) : thirdParkDedu.DeduInfo;
                    }

                    if (isUseOtherRights)
                    {
                        freeAmount += privilegeAmount;
                        freeMinutes += privilegeMinutes;
                    }
                }
                #endregion

                #region 扫码优惠
                if (string.IsNullOrWhiteSpace(privilegeID))
                {
                    privilegeInfo = otherCouponCodes;//把扫码信息写到第三方优惠中,这个是小票的ID集合，以逗号隔开
                    privilegeMinutes = otherCouponValue;//券总的抵扣了多长时间
                    freeMinutes += otherCouponValue;
                }
                #endregion

                #region 特殊处理优惠时间 如果超过4个小时则只能传4个小时
                decimal topMinutes = 4 * 60;//最高额度
                //增加特殊优惠活动时上限为12小时
                //会员优惠上限12小时  版本发布的有效时间为2019年5月10日2 AM至2019年5月13日2 AM edit by wulefu 20190507
                //bool IsInTimeRange = ((DateTime.Now >= DateTime.Parse("2019-05-10 02:00:00") && DateTime.Now <= DateTime.Parse("2019-05-13 02:00:00")) ? true : false);
                //if (IsInTimeRange)
                //{
                //    topMinutes = 12 * 60;
                //}
                //else
                //{
                //    topMinutes = 4 * 60;
                //}

                //edit by wulefu 20190604 上限改为后台配置，如果后台没有配置，则还是原先的4小时
                var cdSetting = await dzHuaRunCDSettingRepo.GetAsync(x => x.MallID == park.MallID);
                if (cdSetting != null)
                {
                    if (cdSetting.DayTopType == 1)
                    {
                        topMinutes = 9999999;//相当于没有上限
                    }
                    else if(cdSetting.DayTopType == 0)
                    {
                        topMinutes = cdSetting.DayTopMin;
                    }
                }

                //取出还剩多少额度
                double remainMinutes = double.Parse(topMinutes.ToString());
                if (mallCardRes != null)
                {
                    var pd = await parkDiscountService.GetParkDiscountRemainSum(park.MallID, park.ID, mallCardRes.UID, DateTime.Now, topMinutes);
                    if (pd.Code == 1 && pd.Data != null)
                    {
                        remainMinutes = double.Parse(pd.Data.DiscountMinutes.ToString());
                    }
                }

                //此处把金额都转成时长，查费时只传时长
                //4个小时的限制，1小时=5元,1元=12分钟，1分=0.12分钟
                double tempMin = freeAmount * 0.12;
                freeMinutes += tempMin; freeAmount = 0;
                freeMinutes = Math.Ceiling(freeMinutes);//取整
                if (freeMinutes > Math.Floor(remainMinutes))
                {
                    freeMinutes = Math.Floor(remainMinutes);
                }
                #endregion

                #region 停车券
                // 停车券
                double couponFreeAmount = 0;
                double couponFreeMinutes = 0;
                //if ((!string.IsNullOrWhiteSpace(couponCodes)) && userRes != null)
                //{
                //    var parkCouponList = await parkDeduService.GetParkCoupon(mallID, uid, parkID);
                //    if (parkCouponList.Data != null && parkCouponList.Data.Count > 0)
                //    {
                //        var coupon = parkCouponList.Data.FirstOrDefault(x => x.CouponId == couponCodes);
                //        couponFreeAmount = coupon != null ? coupon.CouponAmountOffset : 0;
                //        couponFreeMinutes = coupon != null ? coupon.CouponTimeOffset : 0;
                //    }

                //    freeAmount += couponFreeAmount;
                //    freeMinutes += couponFreeMinutes;
                //}

                //多张停车券
                if (!string.IsNullOrWhiteSpace(couponCodes) && !couponCodes.Equals("0") && userRes != null)
                {
                    //用户券集合
                    //var parkCouponList = await parkDeduService.GetParkCoupon(mallID, uid, parkID);
                    //if (parkCouponList.Data != null && parkCouponList.Data.Count > 0)
                    //{
                    //    foreach (var coupon in parkCouponList.Data)
                    //    {
                    //        foreach (var checkCouponCode in couponCodes.Split(','))
                    //        {
                    //            if (coupon.CouponId.Equals(checkCouponCode))
                    //            {
                    //                couponFreeAmount += coupon.CouponAmountOffset;
                    //                couponFreeMinutes += coupon.CouponTimeOffset;
                    //            }
                    //        }
                    //    }
                    //}

                    //由于当前成都万象城已改成选多少券的形式，所以不再判断当前的券码是否合法，只取用了多少券，直接从券列表中选择券即可
                    //而且当前也只有成都万象城用了该功能，龙湖大兴天街暂时没用该功能，所以互不影响 
                    //而且只是计算当前这几张券的价值，所以一定要成都万象城的券面值是一样的。要不然会出现价值对不上的问题。
                    //edit by wulefu 20190520
                    var parkCouponList = await parkDeduService.GetParkCoupon(mallID, uid, parkID);
                    var length = couponCodes.Split(',').Length;
                    if (parkCouponList.Data != null && parkCouponList.Data.Count > 0)
                    {
                        var index = 0;
                        foreach (var coupon in parkCouponList.Data)
                        {
                            if (index < length)
                            {
                                couponFreeAmount += coupon.CouponAmountOffset;
                                couponFreeMinutes += coupon.CouponTimeOffset;
                            }
                            else
                            {
                                if (index > length)
                                {
                                    break;
                                }
                            }
                            index++;
                        }
                    }

                    freeAmount += couponFreeAmount;
                    freeMinutes += couponFreeMinutes;
                }
                #endregion

                #region 白金卡优惠减免是每日8点到次日凌晨2点
                double bjFreeTime = 0;
                int pdUC = 0;
                if (mallCardRes != null)
                {
                    pdUC = await parkDiscountService.GetParkDiscountUsedCount(park.MallID, park.ID, mallCardRes.UID, DateTime.Now);
                }
                if (pdUC < 3 && mallCardRes != null && mallCardRes.CardTitle.IndexOf("白金") > -1)
                {
                    DateTime enterTime = parkFee.Data.EntryTime;//入场时间
                    DateTime now = DateTime.Now;//当前时间作为出场时间
                    /*
                    算法的逻辑为，把入场时间和出场时间往两边扩充到相近的凌晨2点
                    1、一天的最大优惠时间为18个小时，如果为2天，则为18*2=36个小时，设为TOTAL
                    2、入场与前一个2：00相减得到的时间差Y，同时设需要减掉的优惠时间为X，如果是Y<=6，则X=0,如果是Y>6，则X=Y-6
                    3、出场时与后一个2：00相减得到的时间差Y，同时设需要减掉的优惠时间为Z，如果Y<=18,则X=Y，如果Y>18,则X=18
                    4、最终优惠时间为TOTAL-X-Y
                    */
                    DateTime first = DateTime.Now;//前一个2：00
                    DateTime temp = new DateTime(enterTime.Year, enterTime.Month, enterTime.Day, 2, 0, 0);
                    if (temp > enterTime)
                    {
                        first = temp.AddDays(-1);
                    }
                    else
                    {
                        first = temp;
                    }

                    DateTime last = DateTime.Now;//后一个2：00
                    temp = new DateTime(now.Year, now.Month, now.Day, 2, 0, 0);
                    if (temp < last)
                    {
                        last = temp.AddDays(1);
                    }
                    else
                    {
                        last = temp;
                    }

                    double TOTAL = (last - first).TotalDays * 18 * 60;//换算成分钟
                    double X = 0; double Z = 0;
                    double timespan = (enterTime - first).TotalMinutes;
                    if (timespan <= 6 * 60)
                    {
                        X = 0;
                    }
                    else
                    {
                        X = timespan - 6 * 60;
                    }

                    timespan = (last - now).TotalMinutes;
                    if (timespan <= 18 * 60)
                    {
                        Z = timespan;
                    }
                    else
                    {
                        Z = 18 * 60;
                    }

                    bjFreeTime = TOTAL - X - Z;

                    freeMinutes += Math.Ceiling(bjFreeTime);
                }
                #endregion


                // 此处与其他查费函数不同，在这个地方重新再获取一次费用数据
                //因为接口中会返回真正可以优惠的时长和需要付的费用
                //定制查费接口不改造
                parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, mallCardRes != null ? mallCardRes.RefID : "",
                mallCardRes != null ? mallCardRes.CardNo : "", userRes != null ? userRes.Mobile : "", (int)freeMinutes, Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero), parkId: park.ParkCode);
                if (parkFee.Code != 1)
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }

                #region 构建返回数据
                result.Data = GetParkFeeData(parkFee.Data);
                //result.Data.DeductionType = parkBonusRules.DeductionType;
                result.Data.DeductionType = deductionType;
                result.Data.NewBonusConvertTimeUnit = newBonusConvertTimeUnit;
                result.Data.DicBonusConvertTime = dic;
                result.Data.IsSupportBonus = ((mallCardRes != null) && park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.NewBonus));
                result.Data.IsSupportCoupons = ((mallCardRes != null) && park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.Coupon));
                result.Data.BonusMsg = bonusMsg;
                result.Data.BonusTip = isUseBonus && (!string.IsNullOrWhiteSpace(mallCard.Message)) ? mallCard.Message : "";
                result.Data.PlateNo = string.IsNullOrWhiteSpace(plateNo) ? "" : string.IsNullOrEmpty(parkFee.Data.PlateNo) ? plateNo : parkFee.Data.PlateNo;
                result.Data.Barcode = string.IsNullOrWhiteSpace(barcode) ? "" : string.IsNullOrEmpty(parkFee.Data.Barcode) ? barcode : parkFee.Data.Barcode;
                result.Data.MallAllowanceAmount = mallFreeAmount;
                result.Data.MallAllowanceTime = mallFreeMinutes;
                result.Data.Bonus = needBonus;
                result.Data.BonusOffsetAmount = bonusFreeAmount;
                result.Data.BonusOffsetTime = bonusFreeMinutes;
                result.Data.MemberRightAmount = rightAmount;
                result.Data.MemberRightTime = rightMinutes;
                result.Data.MemberRights = string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo;
                result.Data.ThirdPrivilegesAmount = privilegeAmount;
                result.Data.ThirdPrivilegesTime = privilegeMinutes;
                //result.Data.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                result.Data.ThirdPrivileges = string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo;
                result.Data.IsAccessPC = park.IsAccessPC;
                //result.Data.RigsterGuide = park.RegisterGuide;
                result.Data.RigsterGuide = parkFee.Data.OfflineDeduction;//借字段临时存优惠信息
                result.Data.WaitPayOrderId = waitPayOrderId;

                result.Data.MallName = park.MallName;
                result.Data.ParkName = park.ParkName;
                result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
                result.Data.DelayTime = park.DelayTime;

                //DelayTime临时作为存储剩下的优惠时间
                result.Data.DelayTime = remainMinutes;

                //白金卡优惠
                result.Data.TimeDiscount = bjFreeTime;

                //优惠总金额（总金额的值）
                result.Data.ThirdPrivilegeDescribe = parkFee.Data.FreeAmount.ToString();
                #endregion

                #region 创建订单
                if (isCreateOrder && order != null)
                {
                    // 与车场结算时金额为0元不创建订单，给予用户提示
                    if (!ConfigUtil.IsNotifyPark.Contains(mallID.ToString()) && parkFee.Data.ParkingFee == 0)
                    {
                        result.Code = Mall.Code.CodeEnum.Error.GetValue();
                        result.Message = "未进入计费时间范畴，请您尽快离场";
                        return result;
                    }

                    var freeMinutesCvrAmount = Math.Round(parkFee.Data.FreeAmount - freeAmount, 2, MidpointRounding.AwayFromZero);
                    freeMinutesCvrAmount = freeMinutesCvrAmount < 0 ? 0 : freeMinutesCvrAmount;
                    //var memberRightsTimeCvrAmount = freeMinutes > 0 ? Math.Round(rightMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var privilegeTimeCvrAmount = freeMinutes > 0 ? Math.Round(privilegeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var mallFreeMinutesCvrAmount = freeMinutes > 0 ? Math.Round(mallFreeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var couponFreeMinutesCvrAmount = freeMinutes > 0 ? Math.Round(couponFreeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //var bonusFreeMinutesCvrAmount = freeMinutes > 0 ? Math.Round(bonusFreeMinutes * freeMinutesCvrAmount / freeMinutes, 0, MidpointRounding.AwayFromZero) : 0;
                    //这里不计算平摊后的费用,只记录原本的数据
                    var memberRightsTimeCvrAmount = 0;
                    var privilegeTimeCvrAmount = 0;
                    var mallFreeMinutesCvrAmount = 0;
                    var couponFreeMinutesCvrAmount = 0;
                    var bonusFreeMinutesCvrAmount = 0;

                    order.MemberRightsID = memeberRightID;
                    order.MemberRights = isUseVipRights ? (string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo) : "无";
                    order.MemberRightTimeOffset = isUseVipRights ? rightMinutes : 0;
                    order.MemberRightAmountOffset = isUseVipRights ? rightAmount + memberRightsTimeCvrAmount : 0;
                    order.ThirdPrivilegeID = privilegeID;
                    order.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                    order.ThirdPrivileges = isUseOtherRights ? (string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo) : "无";
                    order.ThirdPrivilegeTimeOffset = isUseOtherRights ? privilegeMinutes : 0;
                    order.ThirdPrivilegeAmountOffset = isUseOtherRights ? privilegeAmount + privilegeTimeCvrAmount : 0;
                    if (string.IsNullOrWhiteSpace(privilegeID) && !string.IsNullOrWhiteSpace(privilegeInfo))
                    {
                        order.ThirdPrivileges = privilegeInfo;
                        order.ThirdPrivilegeTimeOffset = privilegeMinutes;
                    }
                    order.MallAllowanceID = allowanceID;
                    order.MallTimeOffset = isUseMallAllowance ? mallFreeMinutes : 0;
                    order.MallAmountOffset = isUseMallAllowance ? mallFreeAmount + mallFreeMinutesCvrAmount : 0;
                    order.Bonus = isUseBonus ? needBonus : 0;
                    order.BonusAmountOffset = isUseBonus ? bonusFreeAmount + bonusFreeMinutesCvrAmount : 0;
                    order.BonusTimeOffset = isUseBonus ? bonusFreeMinutes : 0;
                    //add by wulefu 2018-01-22
                    //强制修改这两个字段
                    if (order.Bonus == 0)
                    {
                        order.BonusAmountOffset = 0;
                        order.BonusTimeOffset = 0;
                    }
                    order.CouponCodes = couponCodes;
                    order.CouponAmountOffset = couponFreeAmount + couponFreeMinutesCvrAmount;
                    order.CouponTimeOffset = couponFreeMinutes;
                    order.FreeMinutes = freeMinutes;
                    order.FreeMinutesValue = freeMinutesCvrAmount;//< 0 ? 0 : freeMinutesCvrAmount;
                    order.FreeAmount = parkFee.Data.FreeAmount;
                    order.PlateNo = string.IsNullOrWhiteSpace(parkFee.Data.PlateNo) ? plateNo : parkFee.Data.PlateNo;
                    order.Barcode = string.IsNullOrWhiteSpace(parkFee.Data.Barcode) ? barcode : parkFee.Data.Barcode;
                    order.EntryTime = parkFee.Data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss");
                    order.Memo = string.Format("该单会员权益抵扣{0}分钟,抵扣{1}分，共抵扣{2}分，商场补贴抵扣{3}分钟，抵扣{4}分，共抵扣{5}分，停车券{6}抵扣{7}分钟，抵扣{8}分，共抵扣{9}分，积分{10}抵扣{11}分钟,抵扣{12}分,共抵扣{13}分,{14}抵扣{15}分钟,抵扣{16}分,共抵扣{17}分",
                        order.MemberRightTimeOffset, order.MemberRightAmountOffset, order.MemberRightAmountOffset, order.MallTimeOffset, order.MallAmountOffset, order.MallAmountOffset, couponCodes, couponFreeMinutes, couponFreeAmount, order.CouponAmountOffset, order.Bonus, order.BonusTimeOffset, order.BonusAmountOffset, order.BonusAmountOffset,
                        order.ThirdPrivilegeDescribe, order.ThirdPrivilegeTimeOffset, privilegeAmount, order.ThirdPrivilegeAmountOffset);
                    order.Extensions = parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value;
                    order.FeeID = parkFee.Data.FeeId;
                    order.MallID = mallID;
                    order.MallName = park.MallName;
                    order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(mallID);
                    order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(mallID, payType);
                    order.OrderPrice = parkFee.Data.NeedPayAmount;
                    order.ParkID = parkID;
                    order.ThirdParkID = park.ParkID;
                    order.ThirdParkCode = string.IsNullOrWhiteSpace(parkFee.Data.ParkCode) ? park.ParkCode : parkFee.Data.ParkCode;
                    order.ThirdPayParkID = park.ThirdPayParkID;
                    order.PaidAmount = parkFee.Data.PaidAmount;
                    order.ParkingFee = parkFee.Data.ParkingFee;
                    order.ParkingTotalFee = parkFee.Data.ParkingTotalFee;
                    order.ParkingMinutes = parkFee.Data.ParkingMinutes;
                    order.PayType = payType;
                    order.UID = uid;
                    order.OpenId = openId;
                    order.ParkName = park.ParkName;
                    order.MemberInfo = new ParkMemberInfo(
                        userRes != null ? userRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.Mobile : "",
                        mallCardRes != null ? mallCardRes.RefID : "",
                        mallCardRes != null ? mallCardRes.CardNo : "",
                        mallCardRes != null ? mallCardRes.CardTitle : "",
                        mallCardRes != null ? mallCardRes.Bonus : 0
                    );
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Right, order.MemberRightsID, (int)order.MemberRightTimeOffset, (int)order.MemberRightAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.ThirdPrivilege, order.ThirdPrivilegeID, (int)order.ThirdPrivilegeTimeOffset, (int)order.ThirdPrivilegeAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, allowanceID, (int)order.MallTimeOffset, (int)order.MallAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, (int)order.CouponAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, (int)order.BonusAmountOffset));

                    await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                    ParkFeeOrderLog log = new ParkFeeOrderLog(order, "业务系统--->创建订单，订单状态为待支付");
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }
                #endregion
            }
            catch (CustomException ex)
            {
                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }


        /// <summary>
        /// 支付停车费 (仅支持2.0)
        /// </summary>
        /// <returns></returns>
        public async Task<PayParkFeeResponse> PayParkFeeHuaRun(long mallID, long parkID, long uid, string openId,
            string plateNo, string barcode, string cardNo, string couponCodes, bool isUseBonus, double chooseBonus,
            bool isUseMallAllowance, bool isUseVipRights, bool isUseOtherRights, PayType payType, string returnUrl,
            bool isCreateOrder = true, long orderID = 0
            , string otherCouponCodes = "", double otherCouponValue = 0)
        {
            PayOrderRequest payOrder = new PayOrderRequest();
            GetPayParkFeeResponse verifyRes = new GetPayParkFeeResponse();
            PayParkFeeResponse result = new PayParkFeeResponse();
            ParkFeeOrder order = new ParkFeeOrder();

            if (orderID == 0)
            {
                var parkFee = await GetParkFeeHuaRun(mallID, parkID, uid, openId, plateNo, barcode, cardNo, couponCodes, isUseBonus, chooseBonus, isUseMallAllowance, isUseVipRights, isUseOtherRights, false, order, isCreateOrder, payType, otherCouponCodes: otherCouponCodes, otherCouponValue: otherCouponValue);
                if (parkFee.Code != Mall.Code.CodeEnum.Success.GetValue())
                {
                    result.Code = parkFee.Code;
                    result.Message = parkFee.Message;
                    return result;
                }

                #region 核销抵扣
                verifyRes = await parkDeduService.ParkDeduVerify(order);
                #endregion
            }
            else
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID);
                if ((DateTime.Now - order.CreateTime).TotalMinutes > Mc.Park.Service.ConfigUtil.ExpireMinutes)
                {
                    result.Code = Code.CodeEnum.OrderOut.GetValue();
                    result.Message = Code.CodeEnum.OrderOut.GetDesc();
                    return result;
                }
            }

            if (order.VerifyStatus != Enum.VerifyStatus.VerifySuccess)
            {
                // 创建退款单
                await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, "业务系统--->发起支付核销失败，创建回滚单", "抵扣核销失败", order);

                result.Code = verifyRes.Code;
                result.Message = verifyRes.Message;
                return result;
            }

            string payOrderId = string.Empty;
            if (order.OrderPrice == 0)
            {
                await PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.MemberPoint, order);
            }
            else
            {
                #region 请求支付中心生成支付订单
                payOrder.OrderNo = order.OrderTradeNo;
                payOrder.Amount = (decimal)order.OrderPrice / (decimal)100.0;
                payOrder.MallId = order.MallID;
                payOrder.OrderDes = string.Format("停车费用：{0}元", payOrder.Amount);
                payOrder.ExtendStr = "{\"车牌号\":\"" + order.PlateNo + "\",\"时长\":\"" + order.ParkingMinutes + "分钟\",\"费用\":\"" + payOrder.Amount + "元\"}";//详细
                payOrder.UserId = order.UID;
                payOrder.ExpireMintues = Mc.Park.Service.ConfigUtil.ExpireMinutes; //订单过期时间
                payOrder.PayTarget = 3;
                payOrder.ReturnUrl = returnUrl;//string.Concat(returnUrl, order.ID, "&orid=", order.ID);
                payOrder.CreateTime = DateTime.Now;
                payOrder.RouteParam = new Dictionary<string, string>();
                payOrder.RouteParam.Add("ParkID", order.ParkID.ToString());
                payOrder.RouteParam.Add("parkingid", order.ParkID.ToString());

                var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
                if (createPayOrder.Code != 1)
                {
                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(order.OrderTradeNo, 0, string.Format("业务系统--->创建支付中心支付单失败，原因：{0}，创建回滚单", createPayOrder.Message), "发起支付失败", order);

                    result.Code = createPayOrder.Code;
                    result.Message = createPayOrder.Message;
                    return result;
                }
                payOrderId = createPayOrder.Data.PayOrderId;
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.PayOrderID, payOrderId).Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("业务系统--->创建支付中心支付单,更新PayOrderID为{0}", payOrderId)));
                #endregion
            }

            result.Data = new PayParkFeeModelV2() { PayOrderId = payOrderId, OrderID = order.ID };
            return result;
        }
        #endregion

        #region DTO对象转换

        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private ParkFeeModel GetParkFeeData(ParkingFeeInfo data)
        {
            return new ParkFeeModel()
            {
                EntryTime = data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"),
                ParkingMinutes = data.ParkingMinutes,
                ParkingTotalFee = data.ParkingTotalFee,
                ParkingFee = data.ParkingFee,
                NeedPayAmount = data.NeedPayAmount,
                PaidAmount = data.PaidAmount,
                OfflineDedection = data.OfflineDeduction,
                //MemberRights = data.CurrFavMoney > 0 ? string.Format("会员权益抵扣{0}元", data.CurrFavMoney) : "无",
            };
        }
        #endregion

        #region 异常通知处理
        /// <summary>
        /// 异常短信通知
        /// </summary>
        /// <param name="order"></param>
        private async Task Notify(ParkFeeOrder order)
        {
            try
            {
                if (order != null)
                {
                    switch (order.VerifyStatus)
                    {
                        case Enum.VerifyStatus.BounsVerifyFail:
                            //edit by wulefu 20190610
                            //await NotifyVerify(order.MallID, string.Format("{0}_bonus", order.MallID), string.Format("[预警][{0}(mid:{1})]停车场积分核销异常，为保证积分功能正常运行，请调查核销失败原因。", order.ParkName, order.MallID));
                            break;
                        case Enum.VerifyStatus.CouponVerifyFail:
                            //edit by wulefu 20190610
                            //await NotifyVerify(order.MallID, string.Format("{0}_coupons", order.MallID), string.Format("[预警][{0}(mid:{1})]停车场停车券核销异常，为保证停车券功能正常运行，请调查核销失败原因。", order.ParkName, order.MallID));
                            break;
                        default:
                            break;
                    }

                    if (order.ExternCallStatus == Enum.ExternCallStatus.Fail)
                    {
                        //edit by wulefu 20190610
                        //await NotifyVerify(order.MallID, string.Format("{0}_parkextern", order.MallID), string.Format("[预警][{0}(mid:{1})]停车场通知车场接口异常，为保证停车场支付功能正常运行，请调查异常原因。", order.ParkName, order.MallID));
                    }
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 通知确认
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="msg"></param>
        private async Task NotifyVerify(long mallID, string key, string msg)
        {
            //var obj = (CacheObj)CacheHelper.GetCache(key);
            var obj = ParkWarningCache.Instance.Get(key);
            if (obj == null) obj = new ParkWarning_CE(mallID, key, 86400);
            if (obj.Count < 5)
            {
                obj.Count++;
                ParkWarningCache.Instance.Set(obj);
            }
            else
            {
                if ((!obj.NotifyTime.HasValue) || (obj.NotifyTime.HasValue && (DateTime.Now - obj.NotifyTime.Value).TotalMinutes > 30))
                {
                    obj.Count = 0;
                    obj.NotifyTime = DateTime.Now;
                    ParkWarningCache.Instance.Set(obj);

                    var fuseLog = new InterfaceFuseLog(mallID, "", 0, "", "", "", obj.StartTime);
                    fuseLog.NotifyPersons = CommonHelper.GetNotifyPersons(null);
                    fuseLog.NotifyMsg = msg;
                    fuseLog.FuseType = 1;
                    fuseLog.IsOnlyDeveloper = false;
                    await interfaceFuseLogRepo.InsertAsync(fuseLog);
                    //CommonHelper.SmsNotify(mallID, null, msg);
                }
            }
        }
        #endregion

        #region 支付中心查询，支付信息补齐
        public async Task<OrderTradeNoResponse> HandlePayOrder(string orderTradeNo)
        {
            OrderTradeNoResponse result = new OrderTradeNoResponse();

            var order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == orderTradeNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            try
            {
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    return result;
                }
                PayCenter.Protocol.Std.OrderQueryRequest oqRequest = new PayCenter.Protocol.Std.OrderQueryRequest()
                {
                    OrderNo = orderTradeNo
                };
                var temp = await PayService.Instance.OrderStateQueryAsync(oqRequest);
                if (temp.Code == 1 && temp.Data != null)
                {
                    var notify = temp.Data;
                    if (notify.PayOrderState == Mc.PayCenter.Enum.Std.PayState.Success)
                    {
                        await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == orderTradeNo,
                              x => x.Set(u => u.PayTime, notify.PaymentTime)
                              .Set(u => u.PayType, (PayType)notify.Channel)
                              .Set(u => u.PaymentPlatformTradeNo, notify.TransactionId)
                              .Set(u => u.PayCenterAppID, notify.AppId)
                              .Set(u => u.UpdateTime, DateTime.Now)
                              );
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                return result;
            }
        }

        #endregion

        #region 通过商场ID和车牌号进行费用查询


        // 直接进行循环查费返回
        public async Task<GetParkFeeResponse> GetParkFeeV2(long mallID, string plateNo, string barcode)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            try
            {
                var parkList = await parkRepo.getParkList(mallID);
                if (parkList.Count == 0)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                List<Task<GetParkFeeResponse>> parkfeeList = new List<Task<GetParkFeeResponse>>();
                TaskFactory taskFactory = new TaskFactory();
                for (int j = 0; j < parkList.Count; j++)
                {
                    var park = parkList[j];
                    string tracingid = string.Empty;
                    HttpRequest requestW = null;
                    HttpResponse responseW = null;
                    try
                    {
                        tracingid = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
                        requestW = _httpContextAccessor.HttpContext?.Request;
                        responseW = _httpContextAccessor.HttpContext?.Response;
                    }
                    catch (Exception)
                    {
                    }

                    GetPaymentRequest request = new GetPaymentRequest();
                    request.MallID = mallID;
                    request.PID = park.ID;
                    request.PlateNo = plateNo;
                    request.Barcode = barcode;
                    request.CardNo = "";
                    request.MemberCardID = "";
                    request.MemberCardNo = "";
                    request.MemberMobile = "";
                    request.FreeMinutes = 0;
                    request.FreeAmount = 0;
                    request.ParkCode = park.ParkCode;
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(tracingid))
                        {
                            if (_httpContextAccessor.HttpContext != null)
                            {
                                _httpContextAccessor.HttpContext?.Items.Add("TraceID", tracingid);
                            }

                        }
                    }
                    catch (Exception)
                    {

                    }
                    ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request); 
                    if (parkFee.Code == 1)
                    {
                        var data = parkFee.Data;
                        return new GetParkFeeResponse()
                        {
                            Code = parkFee.Code,
                            Message = parkFee.Message,
                            Data = new ParkFeeModel()
                            {
                                ID = park.ID,
                                EntryTime = data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                ParkingMinutes = data.ParkingMinutes,
                                ParkingTotalFee = data.ParkingTotalFee,
                                ParkingFee = data.ParkingFee,
                                NeedPayAmount = data.NeedPayAmount,
                                PaidAmount = data.PaidAmount,
                                OfflineDedection = data.OfflineDeduction
                            }
                        };
                    }
                    // 都没成功，以最后一次查询结果返回
                    if (j == parkList.Count - 1)
                    {
                        return new GetParkFeeResponse()
                        {
                            Code = parkFee.Code,
                            Message = parkFee.Message,
                            Data = null
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }
        #endregion

        #region 停车减免，0元通知
        /// <summary>
        /// 停车减免，0元通知
        /// </summary>
        /// <param name="paymentPlatformTradeNo"></param>
        /// <param name="orderPrice"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayNotifyBySR(string orderTradeNo, double orderPrice, string paymentPlatformTradeNo
            , DateTime payTime, PayType payType, ParkFeeOrder order = null, string user_id = "", string payOrderId = "")
        {
            string desc = string.Empty;
            ParkFeeOrderLog log = null;
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            result.Code = 1;

            string memo = "订单找不到，无法获取订单备注";
            if (order == null)
                order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == orderTradeNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            try
            {
                if (order == null)
                {
                    desc = string.Format("业务系统--->交易号为:{0}的订单找不到", orderTradeNo);
                    log = new ParkFeeOrderLog(orderTradeNo, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = desc;
                    return result;
                }

                var isCalling = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.NotCall
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.Calling)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                if (isCalling == null)
                {
                    if (!(order.ExternCallStatus == ExternCallStatus.Fail || order.ExternCallStatus == ExternCallStatus.Success))
                    {
                        desc = $"业务系统--->通知正在处理中";
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = Code.CodeEnum.NotifyCalling.GetValue();
                        result.Message = Code.CodeEnum.NotifyCalling.GetDesc();
                        return result;
                    }
                }

                memo = order.Memo;
                order.PayTime = payTime;
                order.PayType = payType;
                order.OrderStatus = Park.Enum.PayOrderStatus.Payed;
                if (order.OrderPrice > 0)
                {
                    order.PayStatus = Park.Enum.PayOrderStatus.Payed;
                }
                
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID,
                    x => x.Set(u => u.PayTime, payTime)
                    .Set(u => u.PayType, payType)
                    .Set(u => u.OrderStatus, Park.Enum.PayOrderStatus.Payed)
                    .Set(u => u.PayStatus, order.PayStatus)
                );

                desc = $"业务系统--->收到通知";
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                if (order.OrderPrice != orderPrice)
                {
                    desc = string.Format("业务系统--->交易号为:{0}的已支付的订单价格不等于{1}", orderTradeNo, orderPrice);
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.NotCall)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);

                    result.Code = Code.CodeEnum.OrderPriceError.GetValue();
                    result.Message = desc;
                    return result;
                }

                //如果是失败订单怎直接返回
                var isFailOrder = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success || x.ParkOrderStatus == Enum.ParkOrderStatus.Payed)
               , x => x.Set(u => u.UpdateTime, DateTime.Now));
                if (isFailOrder != null)
                {
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.NotCall)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);

                    result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                    result.Message = desc;
                    return result;
                }

                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && (x.ParkOrderStatus == Enum.ParkOrderStatus.WaitPay)
               , x => x.Set(u => u.UpdateTime, DateTime.Now).Set(u => u.ParkOrderStatus, Enum.ParkOrderStatus.Payed));

                //新版缴费接口
                GetPayParkingFeeRequest request = new GetPayParkingFeeRequest()
                {
                    MallID = order.MallID,
                    PID = order.ParkID,
                    PlateNo = order.PlateNo,
                    orderDetails = Newtonsoft.Json.JsonConvert.SerializeObject(order)
                };
                var parkFee = await parkThirdService.PayParkingFee(request);


                if (parkFee.Code != 1 || !parkFee.Data)
                {
                    desc = $"通知车场结果：失败，车场接口返回内容：{((parkFee.Extension != null && parkFee.Extension.Count > 0) ? parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value : "")}";
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    order.ExternCallStatus = Enum.ExternCallStatus.Fail;
                    order.ParkOrderStatus = ParkOrderStatus.Fail;//add by wulefu 2018-04-20
                    await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);

                    desc = $"线上停车场订单完结，更新订单状态为：交易失败，原因:{parkFee.Message}";
                    log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);

                    result.Code = parkFee.Code;
                    result.Message = desc;
                    return result;
                }

                desc = $"通知车场结果：成功，车场接口返回内容：{((parkFee.Extension != null && parkFee.Extension.Count > 0) ? parkFee.Extension.First(o => o.Key.Equals("ThirdPartyResponse")).Value : "")}";
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                order.ParkOrderStatus = ParkOrderStatus.Success;//add by wulefu 2018-04-20
                order.ExternCallStatus = Enum.ExternCallStatus.Success;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order);

                desc = $"线上停车场订单完结，更新订单状态为：交易成功";
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                //使用日志
                await parkDeduService.AddUseLog(order);

                //订阅入队
                try
                {
                    PayParkFeeNotifyPubMsgModel enterOrExitNotifyPubMsgModel = new PayParkFeeNotifyPubMsgModel
                    {
                        MallID = order.MallID,
                        ParkName = order.ParkName,
                        PlateNo = order.PlateNo,
                        Time = DateTime.Now,
                        UID = order.UID,
                        OrderPrice = order.OrderPrice / 100.0,
                        FreeAmount = order.FreeAmount / 100.0,
                        Action = (order.PayChannel == 0 ? 1 : 2),
                        OrderTradeNo = order.OrderTradeNo,
                        ParkingMinutes = order.ParkingMinutes,
                        InTime = order.EntryTime,
                        Barcode = order.Barcode,
                        CarType = CommonUtil.GetCarType(order.PlateNo).GetValue(),
                        ParkOrderStatus = order.ParkOrderStatus.GetValue(),
                        PayStatus = order.PayStatus.GetValue()
                    };
                    var publishResult = RabbitMqHelper.RabbitClient.Publish(enterOrExitNotifyPubMsgModel, ConfigUtil.RabbitMq_PayParkFee_RouteKey, ConfigUtil.RabbitMq_PayParkFee);
                }
                catch { }
                #region 添加优惠信息,转到订单节点任务中处理优惠
                //try
                //{
                //    if (order.FreeAmount > 0)
                //    {
                //        #region 对目前20个（20190814）保留字段进行循环操作
                //        StringBuilder sb_id = new StringBuilder();
                //        StringBuilder sb_name = new StringBuilder();
                //        StringBuilder sb_amount = new StringBuilder();
                //        StringBuilder sb_time = new StringBuilder();
                //        List<DeductionLog> dList = new List<DeductionLog>();
                //        DeductionLog deductionLog = null;
                //        for (int i = 1; i < 21; i++)
                //        {
                //            sb_id.Clear();
                //            sb_name.Clear();
                //            sb_amount.Clear();
                //            sb_time.Clear();
                //            if (i <= 10)
                //            {
                //                sb_id.Append(CommonUtil.GetModelValue($"StandardFeeIDs{i}", order));
                //                sb_name.Append(CommonUtil.GetModelValue($"StandardFeeName{i}", order));
                //                sb_amount.Append(CommonUtil.GetModelValue($"StandardFeeAmountOffest{i}", order));
                //                sb_time.Append(CommonUtil.GetModelValue($"StandardFeeTimeOffset{i}", order));
                //            }
                //            else
                //            {
                //                sb_id.Append(CommonUtil.GetModelValue($"CustomFeeIDs{i}", order));
                //                sb_name.Append(CommonUtil.GetModelValue($"CustomFeeName{i}", order));
                //                sb_amount.Append(CommonUtil.GetModelValue($"CustomFeeAmountOffest{i}", order));
                //                sb_time.Append(CommonUtil.GetModelValue($"CustomFeeTimeOffset{i}", order));
                //            }
                //            if (!string.IsNullOrWhiteSpace(sb_amount.ToString()) || !string.IsNullOrWhiteSpace(sb_time.ToString()))
                //            {
                //                int amount = 0;
                //                int.TryParse(sb_amount.ToString(), out amount);
                //                int time = 0;
                //                int.TryParse(sb_time.ToString(), out time);
                //                if (amount > 0 || time > 0)
                //                {
                //                    deductionLog = new DeductionLog()
                //                    {
                //                        Identify = sb_id.ToString(),
                //                        Name = sb_name.ToString(),
                //                        Amount = sb_amount.ToString(),
                //                        Time = sb_time.ToString(),
                //                        CreateTime = DateTime.Now,
                //                        UID = order.UID,
                //                        PlateNo = order.PlateNo,
                //                        PayType = order.PayType,
                //                        PayChannel = order.PayChannel,
                //                        OrderCreateTime = order.CreateTime,
                //                        MallID = order.MallID,
                //                        OrderID = order.ID
                //                    };
                //                    dList.Add(deductionLog);
                //                }
                //                //await deductionLogRepo.InsertAsync(deductionLog);
                //            }
                //        }
                //        await deductionLogRepo.InsertBatchAsync(dList);

                //        #endregion
                //    }
                //}
                //catch { }
                #endregion
                return result;
            }
            catch (CustomException ex)
            {
                desc = string.Format("业务系统--->交易号为:{0}的待支付的订单处理时出现异常，异常信息：{1}", orderTradeNo, string.Concat(ex.Message, ex.StackTrace));
                log = new ParkFeeOrderLog(orderTradeNo, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                result.Code = ex.ErrorCode;
                result.Message = ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                desc = string.Format("业务系统--->交易号为:{0}的待支付的订单处理时出现异常，异常信息：{1}", orderTradeNo, string.Concat(ex.Message, ex.StackTrace));
                log = new ParkFeeOrderLog(orderTradeNo, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);

                result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            finally
            {
                if (!order.NewVersion.HasValue)
                {
                    log = new ParkFeeOrderLog(orderTradeNo, string.Format("业务系统--->{0}", memo));
                    await parkFeeOrderLogRepo.InsertAsync(log);
                }
                
                //订单节点任务
                await orderNodeTaskService.AddOrderNodeTask(order);
            }
        }

        #endregion

        #region 获取登录token

        public async Task<Entity.dingzhi.HjToken> GetLoginForToken(long mallID)
        {
            Entity.dingzhi.HjToken res = new Entity.dingzhi.HjToken();
            try
            {
                string cacheKey = string.Format("{0}_{1}", mallID, "JsToken");
                var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(cacheKey);
                if (cacheObj != null)
                {
                    res.message = "登录成功";
                    res.resultCode = 0;
                    res.token = cacheObj.Token;
                    return res;
                }
                else
                {
                    await GetParkFeeToOpen(mallID, "京T11111", "");
                    cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(cacheKey);
                    if (cacheObj != null)
                    {
                        res.message = "登录成功";
                        res.resultCode = 0;
                        res.token = cacheObj.Token;
                        return res;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            res.message = "登录失败";
            res.resultCode = 1;
            res.token = "";
            return res;
        }

        #region 缴费查询

        /// <summary>
        /// 查费
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public async Task<GetParkFeeOpenResponse> GetParkFeeToOpen(long mallID, string plateNo, string barcode, string mobile = "")
        {
            GetParkFeeOpenResponse result = new GetParkFeeOpenResponse();
            var parklist = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Status.Normal);
            foreach (var park in parklist)
            {
                GetPaymentRequest request = new GetPaymentRequest();
                request.MallID = mallID;
                request.PID = park.ID;
                request.PlateNo = plateNo;
                request.Barcode = barcode;
                request.CardNo = "";
                request.MemberCardID = "";
                request.MemberCardNo = "";
                request.MemberMobile = "";
                request.FreeMinutes = 0;
                request.FreeAmount = 0;
                request.ParkCode = park.ParkCode;
                ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);
                if (parkFee.Code != 1)
                {
                    continue;
                }

                result.Data = new ParkFeeOpenModel()
                {
                    ParkID = park.ID,
                    ParkName = park.ParkName,
                    PayType = park.PaymentSearchType,
                    PlateNo = plateNo,
                    Barcode = barcode,
                    EntryTime = parkFee.Data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ParkingMinutes = parkFee.Data.ParkingMinutes,
                    ParkingTotalFee = parkFee.Data.ParkingTotalFee,
                    ParkingFee = parkFee.Data.ParkingFee,
                    PaidAmount = parkFee.Data.PaidAmount,
                };
            }

            return result;
        }

        #endregion

        #endregion

        #region 通过用户UID、车牌号进行费用查询


        // 直接进行循环查费返回
        public async Task<GetParkFeeResponse> GetParkFeeInfo(long mallID, long uid, string plateNo, string barcode)
        {
            GetParkFeeResponse result = new GetParkFeeResponse();

            try
            {
                var parkList = await parkRepo.getParkList(mallID);
                if (parkList.Count == 0)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                if (string.IsNullOrWhiteSpace(plateNo))
                {
                    // 车牌没有，获取绑定车牌
                    var bindInfo = await bindCarInfoRepo.GetAsync(x => x.UID == uid && x.Status == 1 && !x.IsDel, sortExp: x => x.ID, sortType: SortType.Descending);
                    if (bindInfo == null)
                    {
                        result.Code = Code.CodeEnum.BindCarExist.GetValue();
                        result.Message = "用户无绑定信息";
                        return result;
                    }
                    plateNo = bindInfo.PlateNo;
                }

                List<Task<GetParkFeeResponse>> parkfeeList = new List<Task<GetParkFeeResponse>>();
                TaskFactory taskFactory = new TaskFactory();
                for (int j = 0; j < parkList.Count; j++)
                {
                    var park = parkList[j];
                    string tracingid = string.Empty;
                    HttpRequest requestW = null;
                    HttpResponse responseW = null;
                    try
                    {
                        tracingid = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
                        requestW = _httpContextAccessor.HttpContext?.Request;
                        responseW = _httpContextAccessor.HttpContext?.Response;
                    }
                    catch (Exception)
                    {
                    }

                    GetPaymentRequest request = new GetPaymentRequest();
                    request.MallID = mallID;
                    request.PID = park.ID;
                    request.PlateNo = plateNo;
                    request.Barcode = barcode;
                    request.CardNo = "";
                    request.MemberCardID = "";
                    request.MemberCardNo = "";
                    request.MemberMobile = "";
                    request.FreeMinutes = 0;
                    request.FreeAmount = 0;
                    request.ParkCode = park.ParkCode;
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(tracingid))
                        {
                            if (_httpContextAccessor.HttpContext != null)
                            {
                                _httpContextAccessor.HttpContext?.Items.Add("TraceID", tracingid);
                            }

                        }
                    }
                    catch (Exception)
                    {

                    }
                    ThirdParty.ResponseModel<ParkingFeeInfo> parkFee = await parkThirdService.GetParkingPaymentInfo(request);
                    if (parkFee.Code == 1)
                    {
                        var data = parkFee.Data;
                        return new GetParkFeeResponse()
                        {
                            Code = parkFee.Code,
                            Message = parkFee.Message,
                            Data = new ParkFeeModel()
                            {
                                ID = park.ID,
                                EntryTime = data.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                ParkingMinutes = data.ParkingMinutes,
                                ParkingTotalFee = data.ParkingTotalFee,
                                ParkingFee = data.ParkingFee,
                                NeedPayAmount = data.NeedPayAmount,
                                PaidAmount = data.PaidAmount,
                                OfflineDedection = data.OfflineDeduction,
                                PlateNo = plateNo
                            }
                        };
                    }
                    // 都没成功，以最后一次查询结果返回
                    if (j == parkList.Count - 1)
                    {
                        return new GetParkFeeResponse()
                        {
                            Code = parkFee.Code,
                            Message = parkFee.Message,
                            Data = null
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }

            return result;
        }
        #endregion
    }
}

