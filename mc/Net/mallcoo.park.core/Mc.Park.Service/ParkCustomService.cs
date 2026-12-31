using Mc.CacheEntity;
using Mc.Park.Cache;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Service.Repository;
using Mc.Park.Service.ContractModel;
using Mc.Park.Code;
using Mc.Park.Entity;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol.Std.Responses;
using Mc.PayCenter.Enum;
using System.Text.RegularExpressions;
using MongoDB.Bson;
using Mc.MVip.Contract.Param;
using Mc.MallCardHelper;
using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Protocol.Std;
using Mallcoo.XmlConfigHelper;

namespace Mc.Park.Service
{
    public class ParkCustomService: BasicParkService
    {
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkOrderService parkOrderService = new ParkOrderService();
        protected static ParkDeduThirdService parkDeduThirdService = new ParkDeduThirdService();
        protected static TicketService ticketService = new TicketService();
        protected static ParkDiscountService parkDiscountService = new ParkDiscountService();
        protected static ParkFeeService parkFeeService = new ParkFeeService();

        #region 北京龙湖天街查费

        /// <summary>
        /// 获取停车费
        /// 不同的地方是商场补贴直接写在程序中，因为是分时间段补贴，当前后台不支持，所以后台的设置不起作用
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkFeeResponse> GetParkFeeLongfor(long mallID, long parkID, long uid, string openId, string plateNo, string barcode, 
            string cardNo, /*long couponID, 废用byming20161011*/ string couponCodes, bool isUseBonus, 
            double chooseBonus, bool isUseMallAllowance, bool isUseVipRights = true, bool isUseOtherRights = true,
            bool isVerifyWaitPay = false, ParkFeeOrder order = null, bool isCreateOrder = false, PayType payType = PayType.AliPay, 
            string couponName = ""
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
                if (mallCardRes != null/* && IsUseRights*/)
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
                if (otherCouponValue > 0)
                {
                    isUseOtherRights = true;
                    privilegeAmount = otherCouponValue;
                    privilegeID = otherCouponCodes;

                    freeAmount += privilegeAmount;//目前停车券只支付金额优惠
                    freeMinutes += 0;
                }
                //if (park.IsHaveThirdPrivilege && mallCardRes != null/* && IsUseRights*/)
                //{
                //    // TODO 调用三方接口取第三方特权  
                //    var thirdParkDedu = parkDeduThirdService.GetThirdParkDedu(mallID, mallCardRes.RefID, out err);
                //    if (thirdParkDedu != null)
                //    {
                //        privilegeMinutes = thirdParkDedu.DeduMinutes;
                //        privilegeAmount = thirdParkDedu.DeduAmount;
                //        privilegeID = thirdParkDedu.DeduIds;
                //        if (privilegeMinutes > 0)
                //            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>停车费", privilegeMinutes.Revert()) : thirdParkDedu.DeduInfo;
                //        if (privilegeAmount > 0)
                //            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>元停车费", (privilegeAmount / (double)100.0).ToString("f2")) : thirdParkDedu.DeduInfo;
                //    }

                //    if (isUseOtherRights)
                //    {
                //        freeAmount += privilegeAmount;
                //        freeMinutes += privilegeMinutes;
                //    }
                //}
                #endregion

                #region 商场补贴
                // 商场补贴
                string allowanceID = string.Empty;
                double mallFreeAmount = 0;
                double mallFreeMinutes = 0;
                if (userRes != null && park.IsHaveMallAllowance && park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd/* && IsUseRights*/)
                {
                    var allowance = await parkDeduService.GetMallAllowance(mallID, parkID, uid, mallCardRes != null ? mallCardRes.CardNo : "", mallCardRes != null ? mallCardRes.Mobile : "", user, mallCard);
                    if (allowance.Code == 1)
                    {
                        //mallFreeMinutes = allowance.Data.AllowanceTime;
                        //mallFreeAmount = allowance.Data.AllowanceAmount;
                        //此处定制处理，早上7点到晚上9点4块  晚上9点到早上7点是10块
                        DateTime startTime = DateTime.Now.Date.AddHours(7);
                        DateTime endTime = DateTime.Now.Date.AddHours(21);
                        DateTime now = DateTime.Now;
                        if (now >= startTime && now <= endTime)
                        {
                            mallFreeMinutes = 0;
                            mallFreeAmount = 400;
                        }
                        else
                        {
                            mallFreeMinutes = 0;
                            mallFreeAmount = 1000;
                        }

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
                if (!string.IsNullOrWhiteSpace(couponCodes) && !couponCodes.Equals("0") && userRes != null/* && IsUseRights*/)
                {
                    //用户券集合
                    var parkCouponList = await parkDeduService.GetParkCoupon(mallID, uid, parkID);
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
                if (park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.NewBonus) && mallCardRes != null && mallCardRes.Bonus > 0/* && IsUseRights*/)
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
                    //定制查费接口不改造
                    parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, mallCardRes != null ? mallCardRes.RefID : "",
                    mallCardRes != null ? mallCardRes.CardNo : "", userRes != null ? userRes.Mobile : "", (int)freeMinutes, Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero), parkId: park.ParkCode);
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
                result.Data.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                result.Data.ThirdPrivileges = privilegeID;//string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo;
                result.Data.IsAccessPC = park.IsAccessPC;
                result.Data.RigsterGuide = park.RegisterGuide;
                result.Data.WaitPayOrderId = waitPayOrderId;

                result.Data.MallName = park.MallName;
                result.Data.ParkName = park.ParkName;
                result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
                result.Data.DelayTime = park.DelayTime;
                //result.Data.IsUseRights = IsUseRights;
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
                    var memberRightsTimeCvrAmount = 0;
                    var privilegeTimeCvrAmount = 0;
                    var mallFreeMinutesCvrAmount = 0;
                    var couponFreeMinutesCvrAmount = 0;
                    var bonusFreeMinutesCvrAmount = 0;

                    order.MemberRightsID = memeberRightID;
                    order.MemberRights = isUseVipRights ? (string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo) : "无";
                    order.MemberRightTimeOffset = isUseVipRights ? rightMinutes : 0;
                    order.MemberRightAmountOffset = isUseVipRights ? rightAmount + memberRightsTimeCvrAmount : 0;
                    order.ThirdPrivilegeID = "";// privilegeID;
                    order.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                    order.ThirdPrivileges = privilegeID;// isUseOtherRights ? (string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo) : "无";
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
                        order.ThirdPrivilegeDescribe, order.ThirdPrivilegeTimeOffset, privilegeAmount, order.ThirdPrivilegeAmountOffset);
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
                    //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.ThirdPrivilege, order.ThirdPrivilegeID, (int)order.ThirdPrivilegeTimeOffset, order.ThirdPrivilegeAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, allowanceID, (int)order.MallTimeOffset, (int)order.MallAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, (int)order.CouponAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, (int)order.BonusAmountOffset));
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;// add by wulefu 2018-04-20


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

        #endregion



        #region 越秀国金中心查费

        /// <summary>
        /// 获取停车费
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkFeeResponse> GetParkFeeIFC(long mallID, long parkID, long uid, string openId, 
            string plateNo, string barcode, string cardNo, /*long couponID, 废用byming20161011*/ 
            string couponCodes, bool isUseBonus, double chooseBonus, bool isUseMallAllowance,
            bool isUseVipRights = true, bool isUseOtherRights = true, bool isVerifyWaitPay = false, 
            ParkFeeOrder order = null, bool isCreateOrder = false, PayType payType = PayType.AliPay, 
            string couponName = ""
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
                if (mallCardRes != null/* && IsUseRights*/)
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
                if (otherCouponValue > 0)
                {
                    isUseOtherRights = true;
                    privilegeAmount = otherCouponValue;
                    privilegeID = otherCouponCodes;

                    freeAmount += privilegeAmount;//目前停车券只支付金额优惠
                    freeMinutes += 0;
                }
                //if (park.IsHaveThirdPrivilege && mallCardRes != null/* && IsUseRights*/)
                //{
                //    // TODO 调用三方接口取第三方特权  
                //    var thirdParkDedu = parkDeduThirdService.GetThirdParkDedu(mallID, mallCardRes.RefID, out err);
                //    if (thirdParkDedu != null)
                //    {
                //        privilegeMinutes = thirdParkDedu.DeduMinutes;
                //        privilegeAmount = thirdParkDedu.DeduAmount;
                //        privilegeID = thirdParkDedu.DeduIds;
                //        if (privilegeMinutes > 0)
                //            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>停车费", privilegeMinutes.Revert()) : thirdParkDedu.DeduInfo;
                //        if (privilegeAmount > 0)
                //            privilegeInfo = string.IsNullOrWhiteSpace(thirdParkDedu.DeduInfo) ? string.Format("免<span>{0}</span>元停车费", (privilegeAmount / (double)100.0).ToString("f2")) : thirdParkDedu.DeduInfo;
                //    }

                //    if (isUseOtherRights)
                //    {
                //        freeAmount += privilegeAmount;
                //        freeMinutes += privilegeMinutes;
                //    }
                //}
                #endregion

                #region 商场补贴
                // 商场补贴
                string allowanceID = string.Empty;
                double mallFreeAmount = 0;
                double mallFreeMinutes = 0;
                if (userRes != null && park.IsHaveMallAllowance && park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd/* && IsUseRights*/)
                {
                    var allowance = await parkDeduService.GetMallAllowance(mallID, parkID, uid, mallCardRes != null ? mallCardRes.CardNo : "", mallCardRes != null ? mallCardRes.Mobile : "", user, mallCard);
                    if (allowance.Code == 1)
                    {
                        //mallFreeMinutes = allowance.Data.AllowanceTime;
                        //mallFreeAmount = allowance.Data.AllowanceAmount;
                        //此处定制处理，早上7点到晚上9点4块  晚上9点到早上7点是10块
                        DateTime startTime = DateTime.Now.Date.AddHours(7);
                        DateTime endTime = DateTime.Now.Date.AddHours(21);
                        DateTime now = DateTime.Now;
                        if (now >= startTime && now <= endTime)
                        {
                            mallFreeMinutes = 0;
                            mallFreeAmount = 400;
                        }
                        else
                        {
                            mallFreeMinutes = 0;
                            mallFreeAmount = 1000;
                        }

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
                if (!string.IsNullOrWhiteSpace(couponCodes) && !couponCodes.Equals("0") && userRes != null/* && IsUseRights*/)
                {
                    //用户券集合
                    var parkCouponList = await parkDeduService.GetParkCoupon(mallID, uid, parkID,2000);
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
                if (park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.NewBonus) && mallCardRes != null && mallCardRes.Bonus > 0/* && IsUseRights*/)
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
                    //定制查费接口不改造
                    parkFee = await parkService.GetParkingPaymentInfo(plateNo, barcode, cardNo, mallCardRes != null ? mallCardRes.RefID : "",
                    mallCardRes != null ? mallCardRes.CardNo : "", userRes != null ? userRes.Mobile : "", (int)freeMinutes, Math.Round(freeAmount, 0, MidpointRounding.AwayFromZero), parkId: park.ParkCode);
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
                result.Data.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                result.Data.ThirdPrivileges = privilegeID;//string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo;
                result.Data.IsAccessPC = park.IsAccessPC;
                result.Data.RigsterGuide = park.RegisterGuide;
                result.Data.WaitPayOrderId = waitPayOrderId;

                result.Data.MallName = park.MallName;
                result.Data.ParkName = park.ParkName;
                result.Data.ParkTel = string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
                result.Data.DelayTime = park.DelayTime;
                //result.Data.IsUseRights = IsUseRights;

                result.Data.CouponAmountOffset = couponFreeAmount;
                result.Data.CouponTimeOffset = couponFreeMinutes;

                result.Data.ParkTel = parkFee.Data.FeeId;//临时存feeid
                result.Data.parkCode = park.ParkCode;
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
                    var memberRightsTimeCvrAmount =0;
                    var privilegeTimeCvrAmount =  0;
                    var mallFreeMinutesCvrAmount = 0;
                    var couponFreeMinutesCvrAmount =  0;
                    var bonusFreeMinutesCvrAmount = 0;

                    order.MemberRightsID = memeberRightID;
                    order.MemberRights = isUseVipRights ? (string.IsNullOrWhiteSpace(memberRightsInfo) ? "无" : memberRightsInfo) : "无";
                    order.MemberRightTimeOffset = isUseVipRights ? rightMinutes : 0;
                    order.MemberRightAmountOffset = isUseVipRights ? rightAmount + memberRightsTimeCvrAmount : 0;
                    order.ThirdPrivilegeID = "";// privilegeID;
                    order.ThirdPrivilegeDescribe = string.IsNullOrWhiteSpace(park.ThirdPrivilegeDescribe) ? "其他优惠" : park.ThirdPrivilegeDescribe;
                    order.ThirdPrivileges = privilegeID;// isUseOtherRights ? (string.IsNullOrWhiteSpace(privilegeInfo) ? "无" : privilegeInfo) : "无";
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
                        order.ThirdPrivilegeDescribe, order.ThirdPrivilegeTimeOffset, privilegeAmount, order.ThirdPrivilegeAmountOffset);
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
                    //order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.ThirdPrivilege, order.ThirdPrivilegeID, (int)order.ThirdPrivilegeTimeOffset, order.ThirdPrivilegeAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Allowance, allowanceID, (int)order.MallTimeOffset, (int)order.MallAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Coupon, order.CouponCodes, (int)order.CouponTimeOffset, (int)order.CouponAmountOffset));
                    order.DeductionDetails.Add(new DeductionDetail(Enum.DeductionType.Bonus, order.Bonus.ToString(), (int)order.BonusTimeOffset, (int)order.BonusAmountOffset));
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;// add by wulefu 2018-04-20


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

        #endregion


        #region  越秀国金中心缴费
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
                var parkFee = await GetParkFeeIFC(mallID, parkID, uid, openId, plateNo, barcode, cardNo, couponCodes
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
                await parkFeeService.PayParkFeeNotifyV2(order.OrderTradeNo, order.OrderPrice, "", DateTime.Now, PayType.MemberPoint, order);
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
    }
}
