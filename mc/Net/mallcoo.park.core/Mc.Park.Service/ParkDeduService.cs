using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;

using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Entity;
using Mc.PayCenter.Client;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Park.Enum;
using Mc.CouponCenter.Enum;
using MallCoo.Framework.MongoDB;
using Mallcoo.XmlConfigHelper;
using Mc.Park.ThirdParty.Util;

namespace Mc.Park.Service
{
    public class ParkDeduService : BasicParkService
    {
        CalculateDiscountService discountService = new CalculateDiscountService();

        #region 获取积分
        public async Task<ParkBonusResponse> GetBonus(long mallID, long parkID, long uid, int parkingMinutes, double orderPrice, MallCardCModel mallCardRes, Entity.Park park = null)
        {
            ParkBonusResponse result = new ParkBonusResponse();
            ParkBonusRules parkBonusRules = null;
            double needBonus = 0;
            double bonusFreeAmount = 0;
            string bonusMsg = "";
            int newBonusConvertTimeUnit = 0;
            Dictionary<string, double> dic = new Dictionary<string, double>();
            DateTime time = DateTime.Now;
            List<double> bonusConvertTime = new List<double>();
            List<ParkBonusRules> newParkBonusRulesList = new List<ParkBonusRules>();
            int deductionType = 0;

            #region 合法性验证
            if (park == null)
            {
                park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                }
            }
            #endregion

            #region 老版本积分数据迁移
            if (park.PaymentSupportTypes.Contains(PaymentSupporType.Bonus))
            {
                var bonusRulesID = 0;
                var leastBonus = Math.Floor(park.BonusConvertUnit / park.BaseBonusConvertUnit * park.BonusConvertRules);//最少兑换单位：元→积分
                bonusRulesID = park.ParkBonusRulesList.Count + 1;
                parkBonusRules = new ParkBonusRules(bonusRulesID: bonusRulesID, bonusConvertTimeType: BonusConvertTimeType.AllTime, planEndTime: DateTime.Now, planStartTime: DateTime.Now,
                    maxBonbus: 0, leastBonus: leastBonus, newBonusConvertTime: 0, newBonusConvertRules: park.BonusConvertRules, deductionType: 0, newBonusConvertUnit: park.BaseBonusConvertUnit, newIsOpenBonusUnit: park.IsOpenBonusUnit, bonusLimitType: 1, number: 0, newBonusConvertTimeUnit: 0);
                park.ParkBonusRulesList.Add(parkBonusRules);
                park.PaymentSupportTypes.Remove(PaymentSupporType.Bonus);
                park.PaymentSupportTypes.Add(PaymentSupporType.NewBonus);

                await parkRepo.UpdateOneAsync(x => x.ID == park.ID, park);
                return result;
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
                                var leastMoney = Math.Ceiling(Math.Floor(orderPrice / leastBonusMoney / (double)100.0) * leastBonusMoney);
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
                                needBonus = Math.Ceiling(orderPrice * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0) >= mallCardRes.Bonus ? mallCardRes.Bonus : Math.Ceiling(orderPrice * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0);
                                //设置了用户最多可使用
                                if (parkBonusRules.MaxBonbus > 0)
                                    needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                            }

                            bonusFreeAmount = Math.Round((needBonus / (parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0)), 0, MidpointRounding.AwayFromZero);
                            if (orderPrice == 0) bonusMsg = "0元无需使用积分";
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
                            var mostTime = Math.Ceiling(orderPrice / ((parkBonusRules.NewBonusConvertTimeUnit == 0) ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60));
                            bonusConvertTime.Add(mostTime);
                            if (parkBonusRules.MaxBonbus > 0)
                                bonusConvertTime.Add(Math.Floor(parkBonusRules.MaxBonbus / parkBonusRules.NewBonusConvertRules));

                            for (int i = 1; i < bonusConvertTime.Min() + 1; i++)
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
            result.Data.Message = bonusMsg;
            result.Data.DeductionType = deductionType;
            result.Data.BonusDic = dic;
            result.Data.BonusConvertTimeUnit = newBonusConvertTimeUnit;
            return result;
        }
        #endregion

        #region 车场抵扣服务
        /// <summary>
        /// 获取用户权益
        /// </summary>                                                                                      ``
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetMemberRightResponse> GetMemberRight(long mallID, string cardNo, string mobile, MallCardGetResponse mallCard = null, Entity.Park park = null)
        {
            GetMemberRightResponse result = new GetMemberRightResponse();
            if (string.IsNullOrWhiteSpace(cardNo) && string.IsNullOrWhiteSpace(mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var memberRight = !string.IsNullOrWhiteSpace(cardNo)
                ? await parkMemberRightsRepo.GetAsync(x => x.MallID == mallID && x.CardNo == cardNo && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date), readPreference: ReadPreference.PrimaryPreferred)
                : await parkMemberRightsRepo.GetAsync(x => x.MallID == mallID && x.Mobile == mobile && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date), readPreference: ReadPreference.PrimaryPreferred);
            if (memberRight == null)
            {
                if (mallCard == null)
                    mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, CardNO = cardNo, Mobile = mobile, IsOnlyThirdCRM = true });
                if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success)
                {
                    memberRight = new Entity.ParkMemberRight(mallID, mallCard.Data.UID, mallCard.Data.Mobile, mallCard.Data.RefID, mallCard.Data.CardNo);
                    memberRight.Right.MemberLevel = mallCard.Data.CardTitle;
                    await parkMemberRightsRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    result.Code = mallCard.Code;
                    result.Message = mallCard.Message;
                    return result;
                }
            }
            if (memberRight.Status != Status.Normal)
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                return result;
            }
            else
            {
                if (park == null)
                    park = await parkRepo.GetAsync(x => x.MallID == mallID && x.Status == Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var memberLevel = (mallCard != null && mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success) ? mallCard.Data.CardTitle : memberRight.Right.MemberLevel;
                var memberRightConfig = park.MemberRights.Find(x => x.MemberLevel == memberLevel);
                if (memberRightConfig == null)
                {
                    result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                    return result;
                }
                if ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.MemberAmount == 0)
                    || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.MemberTime == 0))
                {
                    result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                    return result;
                }
                memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.MemberAmount;
                memberRightConfig.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.MemberTime;

                if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode())
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.UpdateTime, DateTime.Now));
                memberRight.Right = memberRightConfig;
            }

            result.Data = GetMemberRightData(memberRight);
            return result;
        }

        /// <summary>
        /// 核销会员权益
        /// </summary>
        /// <param name="rightID"></param>
        /// <returns></returns>
        public async Task<UseMemberRightResponse> UseMemberRight(long mallID, string cardNo, string mobile, string rightID, Park.Enum.Status desStatus = Park.Enum.Status.Freezed)
        {
            UseMemberRightResponse result = new UseMemberRightResponse();
            if (string.IsNullOrWhiteSpace(cardNo) && string.IsNullOrWhiteSpace(mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var memberRight = await parkMemberRightsRepo.GetAsync(x => x.MallID == mallID && (x.CardNo == cardNo || x.Mobile == mobile) && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
            if (memberRight == null)
            {
                result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                return result;
            }
            if (memberRight.CreateTime < DateTime.Now.Date || memberRight.CreateTime >= DateTime.Now.AddDays(1).Date)
            {
                result.Code = Code.CodeEnum.RightHasExpired.GetValue();
                result.Message = Code.CodeEnum.RightHasExpired.GetDesc();
                return result;
            }
            if ((memberRight.Status != Park.Enum.Status.Normal) && (desStatus == Park.Enum.Status.Freezed))
            {
                result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                return result;
            }

            await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, desStatus).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 获取商场补贴
        /// </summary>                                                                                      ``
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<GetMallAllowanceResponse> GetMallAllowance(long mallID, long parkID, long uid, string cardNo, string mobile, UserGetResponse user = null, MallCardGetResponse mallCard = null, Entity.Park park = null)
        {

            GetMallAllowanceResponse result = new GetMallAllowanceResponse();
            if ((uid == 0) && (string.IsNullOrWhiteSpace(cardNo) && string.IsNullOrWhiteSpace(mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 验证车场
            if (park == null)
            {
                park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
            }

            try
            {
                if (park.IsHaveMallAllowance && park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd)
                {

                    var startTime = park.MallAllowanceFrequency == 0 ? park.MallAllowanceStart.Value : DateTime.Now.Date;
                    var endTime = park.MallAllowanceFrequency == 0 ? park.MallAllowanceEnd.Value : DateTime.Now.AddDays(1).Date;

                    //edit by wulefu 2018-05-03
                    //var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && (x.CreateTime >= startTime && x.CreateTime < endTime), readPreference: ReadPreference.PrimaryPreferred);
                    //if ((mallAllowance != null) && (mallAllowance.Status != Park.Enum.Status.Normal))
                    //{
                    //    result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                    //    result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                    //    return result;
                    //}
                    //修改后的逻辑为先查找是否使用过优惠，如果使用过则返回错误
                    //如果未使用优惠,则取当前1小时之内有效的商场补贴的数据，有可能之前没有生成
                    var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && (x.CreateTime >= startTime && x.CreateTime < endTime) && x.Status == Park.Enum.Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallAllowance != null)
                    {
                        result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                        return result;
                    }
                    mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && (x.CreateTime >= startTime && x.CreateTime < endTime) && (x.CreateTime > DateTime.Now.AddHours(-1)) && x.Status == Park.Enum.Status.Normal && x.ExpireTime > DateTime.Now, readPreference: ReadPreference.PrimaryPreferred);

                    if (!(string.IsNullOrWhiteSpace(cardNo) && string.IsNullOrWhiteSpace(mobile)))
                    {
                        if (mallCard == null)
                            mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = mallID, CardNO = cardNo, Mobile = mobile, IsOnlyThirdCRM = true });
                        if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success)
                        {
                            var allowance = park.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Member);
                            if (allowance == null)
                                allowance = park.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Register);
                            if (allowance == null)
                            {
                                result.Code = Code.CodeEnum.AllowanceConfigNotExsit.GetValue();
                                result.Message = Code.CodeEnum.AllowanceConfigNotExsit.GetDesc();
                                return result;
                            }

                            if ((allowance.MallAllowanceType == Enum.MallAllowanceType.Cash && allowance.MallAllowanceAmount == 0)
                                || (allowance.MallAllowanceType == Enum.MallAllowanceType.Time && allowance.MallAllowanceTime == 0))
                            {
                                result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                                result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                                return result;
                            }
                            allowance.MallAllowanceAmount = allowance.MallAllowanceType == Enum.MallAllowanceType.Time ? 0 : allowance.MallAllowanceAmount;
                            allowance.MallAllowanceTime = allowance.MallAllowanceType == Enum.MallAllowanceType.Cash ? 0 : allowance.MallAllowanceTime;

                            if (mallAllowance == null)
                            {
                                mallAllowance = new Entity.ParkMallAllowance(mallID, mallCard.Data.UID, mallCard.Data.Mobile, mallCard.Data.RefID, mallCard.Data.CardNo, allowance, endTime);
                                await parkMallAllowanceRepo.InsertAsync(mallAllowance, MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else
                            {
                                int oldHashCode = mallAllowance.GetHashCode();
                                mallAllowance.Mobile = mallCard.Data.Mobile;
                                mallAllowance.CardID = mallCard.Data.RefID;
                                mallAllowance.CardNo = cardNo;
                                mallAllowance.Allowance = allowance;
                                if ((oldHashCode != mallAllowance.GetHashCode()) || (mallAllowance.Allowance.GetHashCode() != allowance.GetHashCode()))
                                    await parkMallAllowanceRepo.FindOneAndUpdateAsync(x => x.ID == mallAllowance.ID, x => x.Set(u => u.Mobile, mallCard.Data.Mobile).Set(u => u.CardID, mallCard.Data.RefID).Set(u => u.CardNo, mallCard.Data.CardNo).Set(u => u.Allowance, allowance).Set(u => u.UpdateTime, DateTime.Now));
                            }
                        }
                    }
                    else
                    {
                        //获取用户
                        if (user == null)
                            user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                        if (user.Code == 1 && user.Data != null)
                        {
                            var allowance = park.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Register);
                            if (allowance == null)
                            {
                                result.Code = Code.CodeEnum.AllowanceConfigNotExsit.GetValue();
                                result.Message = Code.CodeEnum.AllowanceConfigNotExsit.GetDesc();
                                return result;
                            }

                            if ((allowance.MallAllowanceType == Enum.MallAllowanceType.Cash && allowance.MallAllowanceAmount == 0)
                                || (allowance.MallAllowanceType == Enum.MallAllowanceType.Time && allowance.MallAllowanceTime == 0))
                            {
                                result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                                result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                                return result;
                            }
                            allowance.MallAllowanceAmount = allowance.MallAllowanceType == Enum.MallAllowanceType.Time ? 0 : allowance.MallAllowanceAmount;
                            allowance.MallAllowanceTime = allowance.MallAllowanceType == Enum.MallAllowanceType.Cash ? 0 : allowance.MallAllowanceTime;


                            if (mallAllowance == null)
                            {
                                mallAllowance = new Entity.ParkMallAllowance(mallID, uid, "", "", "", allowance, endTime);
                                await parkMallAllowanceRepo.InsertAsync(mallAllowance, MongoDB.Driver.WriteConcern.Acknowledged);
                            }
                            else
                            {
                                int oldHashCode = mallAllowance.GetHashCode();
                                mallAllowance.Mobile = "";
                                mallAllowance.CardID = "";
                                mallAllowance.CardNo = "";
                                mallAllowance.Allowance = allowance;
                                if ((oldHashCode != mallAllowance.GetHashCode()) || (mallAllowance.Allowance.GetHashCode() != allowance.GetHashCode()))
                                    await parkMallAllowanceRepo.FindOneAndUpdateAsync(x => x.ID == mallAllowance.ID, x => x.Set(u => u.Mobile, "").Set(u => u.CardID, "").Set(u => u.CardNo, "").Set(u => u.Allowance, allowance).Set(u => u.UpdateTime, DateTime.Now));

                            }
                        }
                    }

                    #region modify by ming 20170411
                    //if (mallAllowance.Status != Park.Enum.Status.Normal)
                    //{
                    //    result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                    //    result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                    //    return result;
                    //}
                    //else
                    //{
                    //var allowanceConfig = park.MallAllowances.Find(x => x.MallAllowanceTarget == mallAllowance.Allowance.MallAllowanceTarget);
                    //if (allowanceConfig == null)
                    //{
                    //    result.Code = Code.CodeEnum.AllowanceConfigNotExsit.GetValue();
                    //    result.Message = Code.CodeEnum.AllowanceConfigNotExsit.GetDesc();
                    //    return result;
                    //}

                    //if ((allowanceConfig.MallAllowanceType == Enum.MallAllowanceType.Cash && allowanceConfig.MallAllowanceAmount == 0)
                    //    || (allowanceConfig.MallAllowanceType == Enum.MallAllowanceType.Time && allowanceConfig.MallAllowanceTime == 0))
                    //{
                    //    result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                    //    result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                    //    return result;
                    //}
                    //allowanceConfig.MallAllowanceAmount = allowanceConfig.MallAllowanceType == Enum.MallAllowanceType.Time ? 0 : allowanceConfig.MallAllowanceAmount;
                    //allowanceConfig.MallAllowanceTime = allowanceConfig.MallAllowanceType == Enum.MallAllowanceType.Cash ? 0 : allowanceConfig.MallAllowanceTime;

                    //if (mallAllowance.Allowance.GetHashCode() != allowanceConfig.GetHashCode())
                    //    await parkMallAllowanceRepo.FindOneAndUpdateAsync(x => x.ID == mallAllowance.ID, x => x.Set(u => u.Allowance, allowanceConfig).Set(u => u.UpdateTime, DateTime.Now));
                    //mallAllowance.Allowance = allowanceConfig;
                    //} 
                    #endregion

                    result.Data = GetMallAllowanceData(mallAllowance);
                }
                else
                {
                    result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                    result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();// ex.ToString();

                return result;
            }

            return result;
        }

        /// <summary>
        /// 核销商场补贴
        /// </summary>
        /// <param name="rightID"></param>
        /// <returns></returns>
        public async Task<UseMallAllowanceResponse> UseMallAllowance(long mallID, long uid, string cardNo, string mobile, string allowanceID, Park.Enum.Status desStatus = Park.Enum.Status.Freezed)
        {
            UseMallAllowanceResponse result = new UseMallAllowanceResponse();
            if ((uid == 0) && (string.IsNullOrWhiteSpace(cardNo) && string.IsNullOrWhiteSpace(mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == mallID && (x.CardNo == cardNo || x.Mobile == mobile || x.UID == uid) && x.ID == allowanceID, readPreference: ReadPreference.PrimaryPreferred);
            if (mallAllowance == null)
            {
                result.Code = Code.CodeEnum.AllowanceRecordNotExist.GetValue();
                result.Message = Code.CodeEnum.AllowanceRecordNotExist.GetDesc();
                return result;
            }
            if (mallAllowance.ExpireTime < DateTime.Now.Date)
            {
                result.Code = Code.CodeEnum.AllowanceHasExpired.GetValue();
                result.Message = Code.CodeEnum.AllowanceHasExpired.GetDesc();
                return result;
            }
            if ((mallAllowance.Status != Park.Enum.Status.Normal) && (desStatus == Park.Enum.Status.Freezed))
            {
                result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                return result;
            }

            await parkMallAllowanceRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == allowanceID, updateExp: u => u.Set(x => x.Status, desStatus).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

            result.Code = 1;
            return result;
        }

        /// <summary>
        /// 获取停车券使用信息
        /// </summary>
        /// <returns></returns>
        public async Task<GetCouponUseInfoResponse> GetCouponUseInfo(long mallID, long uid, long parkID)
        {
            GetCouponUseInfoResponse result = new GetCouponUseInfoResponse();
            var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            var useCouponList = await parkCouponLogRepo.GetUseCouponList(mallID, parkID, uid, DateTime.Now);
            result.Data = new CouponUseInfoModel()
            {
                CouponLimitType = park.CouponLimitType,
                CouponNumber = park.CouponUseNumber,
                UseCouponNumber = useCouponList != null ? useCouponList.Count() : 0,
                UseCouponAmountOffset = useCouponList != null ? useCouponList.Sum(x => x.CouponFreeAmount) : 0,
                UseCouponTimeOffset = useCouponList != null ? useCouponList.Sum(x => x.CouponFreeMinutes) : 0
            };

            return result;
        }

        /// <summary>
        /// 获取停车券
        /// </summary>
        /// <returns></returns>
        public async Task<GetParkCouponResponse> GetParkCoupon(long mallID, long uid, long parkID, int pageSize = 200)
        {
            GetParkCouponResponse result = new GetParkCouponResponse();

            var park = await parkRepo.GetAsync(x => x.ID == parkID && x.MallID == mallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            if (!park.PaymentSupportTypes.Contains(Enum.PaymentSupporType.Coupon))
            {
                result.Code = Code.CodeEnum.NotSupportParkCoupon.GetValue();
                result.Message = Code.CodeEnum.NotSupportParkCoupon.GetDesc();
                return result;
            }
            var couponUseNumber = await parkCouponLogRepo.GetCouponUseNumber(mallID, parkID, uid, DateTime.Now);
            if (park.CouponLimitType == 1 && couponUseNumber >= park.CouponUseNumber)
            {
                result.Code = Code.CodeEnum.NotUseParkCoupon.GetValue();
                result.Message = Code.CodeEnum.NotUseParkCoupon.GetDesc();
                return result;
            }


            if (Mc.Util.Version.IsSPMall(mallID))
            {
                if (uid > 0)
                {
                    // TODO:标准版停车券接入
                    var couponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
                    {
                        MallID = mallID,
                        UserID = uid,
                        CouponTypeList = new List<CardVoucherType>() { CardVoucherType.ParkingTicket },
                        UseState = UseCouponState.Normal,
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

                    result.Data = GetApiCouponListData(couponList.Data);
                }
                else
                {
                    result.Data = new List<ParkCouponModel>();
                }
            }
            else
            {
                if (uid > 0)
                {
                    var couponList = await McApi.GetInstance.GetApiParkCoupon(new GetParkCouponRequest() { MallID = mallID, UID = uid });
                    if (couponList.Code == Mall.Code.CodeEnum.Fail.GetValue())
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = Mall.Code.CodeEnum.Fail.GetDesc();
                        return result;
                    }

                    result.Data = GetApiCouponListData(couponList.Data);
                }
                else
                {
                    result.Data = new List<ParkCouponModel>();
                }
            }

            return result;
        }


        /// <summary>
        /// 使用停车券
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="CouponCodes"></param>
        /// <param name="desStatus"></param>
        /// <returns></returns>
        public async Task<UseParkCouponResponse> UseParkCoupon(long mallID, long uid, string CouponCodes, Park.Enum.Status desStatus = Park.Enum.Status.Freezed, string mallName = "")
        {
            UseParkCouponResponse result = new UseParkCouponResponse();
            if (Mc.Util.Version.IsSPMall(mallID))
            {
                if (desStatus == Park.Enum.Status.Freezed)
                {
                    var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                    CouponCodes.Split(',').ToList().ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));

                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                    {
                        MallID = mallID,
                        MallName = mallName,
                        ChangeChannel = CouponChangeChannelV2.Parking,
                        ChangePlatform = CouponChangePlatformV2.Web,
                        IsAllSuccess = true,
                        OperatorID = uid,
                        OperatorName = "车场-商场",//核销商场名称
                        UseInfoList = useInfoList,
                    });

                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;
                }
                else
                {
                    var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                    CouponCodes.Split(',').ToList().ForEach(x => couponInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam() { MallID = mallID, UserID = uid, VCode = x, CancelDesc = "业务流程失败撤销" }));
                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelVerifiParam()
                    {
                        ChangeChannel = CouponChangeChannelV2.Parking,
                        ChangePlatform = CouponChangePlatformV2.Web,
                        ChangePeopleID = uid,
                        ChangePeople = "车场系统",
                        CouponInfoList = couponInfoList,
                    });

                    result.Code = (int)couponPostResponse.Code;
                    result.Message = couponPostResponse.Message;
                }
            }
            else
            {
                // 核销券
                var couponPostResponse = await McApi.GetInstance.VerifyParkCoupon(new VerifyCouponRequest()
                {
                    cidStr = EncryptHelper.WyDesEncrypt(CouponCodes, "maoku!@#"),
                    desStatus = desStatus == Park.Enum.Status.Freezed ? "Used" : "Normal"
                });

                result.Code = couponPostResponse.Code;
                result.Message = couponPostResponse.Message1;
            }

            return result;
        }
        #endregion

        #region 停车抵扣核销
        /// <summary>
        /// 停车抵扣的核销
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task<GetPayParkFeeResponse> ParkDeduVerify(ParkFeeOrder order)
        {
            string desc = string.Empty;
            ParkFeeOrderLog log = null;
            GetPayParkFeeResponse result = new GetPayParkFeeResponse();

            try
            {
                #region 会员权益核销
                if (!string.IsNullOrWhiteSpace(order.MemberRightsID) && (order.MemberRightAmountOffset > 0 || order.MemberRightTimeOffset > 0))
                {
                    var memberRight = await this.UseMemberRight(order.MallID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, order.MemberRightsID);
                    if (memberRight.Code != 1)
                    {
                        order.VerifyStatus = Enum.VerifyStatus.RightVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单会员权益核销失败", order.OrderTradeNo);
                        log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, memberRight.Message));
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = memberRight.Code;
                        result.Message = desc;
                        return result;
                    }
                }
                #endregion

                #region 商场补贴 add by ming 20170329
                if (!string.IsNullOrWhiteSpace(order.MallAllowanceID))
                {
                    var allowance = await this.UseMallAllowance(order.MallID, order.UID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, order.MallAllowanceID);
                    if (allowance.Code != 1)
                    {
                        order.VerifyStatus = Enum.VerifyStatus.AllowanceVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单商场补贴核销失败", order.OrderTradeNo);
                        log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, allowance.Message));
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = allowance.Code;
                        result.Message = desc;
                        return result;
                    }
                }
                #endregion

                #region 停车券核销
                if (!string.IsNullOrWhiteSpace(order.CouponCodes) && !order.CouponCodes.Equals("0"))
                {
                    var parkCoupon = await this.UseParkCoupon(order.MallID, order.UID, order.CouponCodes, mallName: order.MallName);
                    if (parkCoupon.Code != 1)
                    {
                        order.VerifyStatus = Enum.VerifyStatus.CouponVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);
                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单券（ID:{1}）核销失败,原因：{2}", order.OrderTradeNo, order.CouponCodes, parkCoupon.Message);
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = desc;
                        return result;
                    }
                }
                #endregion

                #region 积分核销
                if (order.Bonus > 0)
                {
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
                            Bonus = -order.Bonus,
                            BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                            BonusTime = DateTime.Now,
                            Reason = "停车费扣减",
                            RefID = order.OrderTradeNo,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            order.VerifyStatus = Enum.VerifyStatus.BounsVerifyFail;
                            await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分扣减失败", order.OrderTradeNo);
                            log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, bonusPostResponse.Message));
                            await parkFeeOrderLogRepo.InsertAsync(log);

                            result.Code = bonusPostResponse.Code;
                            result.Message = desc;
                            return result;
                        }
                    }
                }
                #endregion

                order.VerifyStatus = Enum.VerifyStatus.VerifySuccess;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分券核销成功", order.OrderTradeNo);
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);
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

        #region 停车抵扣回滚

        /// <summary>
        /// 停车抵扣回滚 优惠核心2.0
        /// </summary>
        /// <param name="refundId"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> ParkDeduPreRollBackV3(long refundId, ParkFeeRefundOrder refundOrder = null)
        {
            string desc = string.Empty;
            ContractModel.ResponseModel result = new ContractModel.ResponseModel();
            PayCenter.Protocol.Std.RefundRequest refunRequest = new PayCenter.Protocol.Std.RefundRequest();
            refundOrder = refundOrder == null ? await parkFeeRefundOrderRepo.GetAsync(refundId) : refundOrder;
            if (refundOrder == null)
            {
                result.Code = Code.CodeEnum.RefundOrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.RefundOrderNotExsit.GetDesc();
                return result;
            }

            var order = await parkFeeOrderRepo.GetAsync(refundOrder.OrderID);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }

            #region 记录状态
            if (order.ParkRefundStatus == ParkRefundStatus.None)
            {
                ParkRefundStatus refundstatus = ParkRefundStatus.None;
                ParkDiscountStatus discount = ParkDiscountStatus.None;
                if (refundOrder.RefundPrice > 0)
                {
                    refundstatus = ParkRefundStatus.MoneyRefunding;
                }
                if (refundOrder.DeductionDetails != null && refundOrder.DeductionDetails.Count > 0 && refundOrder.DeductionDetails.Count(x => x.Amount > 0 || x.Minutes > 0) > 0)
                {
                    discount = ParkDiscountStatus.MoneyRefunding;
                }
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.OrderID, x => x.Set(u => u.ParkRefundStatus, refundstatus).Set(u => u.ParkDiscountStatus, discount));//edit by wulefu 2018-05-09
            }
            #endregion

            if (refundOrder.RefundPrice - refundOrder.RefundApplyPrice != 0)
            {
                //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "退款服务--->正在准备向支付中心发起退款请求"));
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.MoneyRefunding).Set(u => u.UpdateTime, DateTime.Now));
                //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->正在准备向支付中心发起退款请求"));

                refundOrder.RefundApplyPrice = (double)((decimal)refundOrder.RefundPrice - (decimal)refundOrder.RefundedPrice);
                #region 退钱 add by liukang 2017-4-11
                refunRequest.RefundNo = refundOrder.RefundOrderTradeNo;
                refunRequest.OrderNo = order.OrderTradeNo;
                refunRequest.Amount = ((decimal)refundOrder.RefundPrice - (decimal)refundOrder.RefundedPrice) / (decimal)100.0;
                refunRequest.OperatorUserId = 0;//退款审核人的用户ID
                refunRequest.OperatorName = "业务系统";//退款审核人姓名
                refunRequest.RefundDes = refundOrder.RefundApplyMemo;
                var refundResult = await PayService.Instance.RefundAsync(refunRequest);
                if (refundResult.Code != 1)
                {
                    // 退款接口失败，需要进行重试 1s/2s/5s/15s/30s/60s/60s/120s
                    if (refundOrder.RefundTryTimes < 8)
                    {
                        await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"向支付中心申请创建退款单失败，尝试次数：{refundOrder.RefundTryTimes + 1}次，退款单号：{refundOrder.RefundOrderNo}"));
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"向支付中心申请创建退款单失败，尝试次数：{refundOrder.RefundTryTimes + 1}次，退款单号：{refundOrder.RefundOrderNo}"));
                        result.Code = 3; // 退款失败重试
                        return result;
                    }
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.RefundOrderID, (refundResult.Data != null ? refundResult.Data.RefundId : ("Code:" + refundResult.Code)))
                    .Set(u => u.UpdateTime, DateTime.Now).Set(u => u.ParkRefundStatus, ParkRefundStatus.RefundFail));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->向支付中心申请退款失败,原因:" + refundResult.Message + ""));
                    result.Code = 3; // 退款失败重试
                    return result;
                }
                else
                {
                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundApplyPrice, (double)((decimal)refundOrder.RefundPrice - (decimal)refundOrder.RefundedPrice)).Set(u => u.UpdateTime, DateTime.Now));
                    //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->向支付中心发起退款请求成功,请求退款金额为：{0} 元", refunRequest.Amount)));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"向支付中心申请创建退款单成功，尝试次数：{refundOrder.RefundTryTimes}次，退款单号：{refundOrder.RefundOrderNo}"));
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.RefundOrderID, refundResult.Data.RefundId).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.ParkRefundStatus, ParkRefundStatus.RefundApplied));
                    //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("退款服务--->创建支付中心退款单单,RefundOrderID{0}", refundResult.Data.RefundId)));
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"向支付中心申请创建退款单成功，尝试次数：{refundOrder.RefundTryTimes}次，退款单号：{refundOrder.RefundOrderNo}"));

                    refundOrder.RefundedPrice = refundOrder.RefundPrice;
                    var refundDedu = await ParkDeduPreRollBackV3(refundOrder.ID, refundOrder);
                    if (refundDedu.Code != 1)
                    {
                        await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.NeedRefundRetry).Set(u => u.UpdateTime, DateTime.Now));
                    }
                }
                #endregion

                result.Code = 2; // 退款Code
                return result;
            }
            else
            {
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "退款服务--->正在准备回滚抵扣"));
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.DeduRefunding).Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->正在准备回滚抵扣"));

                //if (refundOrder.RefundOrderRecordList?.Count > 0)
                if (order.NewVersion.HasValue)
                {
                    if (order.NewVersion == 2)
                    {
                        result = await discountService.ParkRightsRollBackV31(order, refundOrder);
                    }
                    else
                    {
                        result = await discountService.ParkRightsRollBack(order, refundOrder);
                    }
                }
                else
                {
                    result = await ParkDeduRollBack(order, refundOrder);
                }

                if (result.Code != 1)
                {
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("退款服务--->回滚抵扣异常,原因：{0},等待重试", result.Message)));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->回滚抵扣异常,原因：{0},等待重试", result.Message)));
                    //回滚权益失败，修改退款单状态，重置重试次数
                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.ReTryTime, DateTime.Now).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.RefundTryTimes, 0), writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    ParkDiscountStatus discount = ParkDiscountStatus.None;
                    if (refundOrder.DeductionDetails != null && refundOrder.DeductionDetails.Count > 0 && refundOrder.DeductionDetails.Count(x => x.Amount > 0 || x.Minutes > 0) > 0)
                    {
                        discount = ParkDiscountStatus.RefundSuccess;
                    }
                    else
                    {
                        discount = ParkDiscountStatus.None;
                    }

                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.OrderID, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.RefundSuccess).Set(u => u.ParkDiscountStatus, discount).Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail));//edit by wulefu 2018-04-20
                    await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->退款成功，抵扣回滚成功"));

                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.RefundSuccess).Set(u => u.UpdateTime, DateTime.Now));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->退款成功，将退款单状态改为退款成功(退款情况以支付中心为准)， 目前尝试次数为{0}次", refundOrder.RefundTryTimes + 1)));
                }
            }
            return result;
        }

        /// <summary>
        /// 停车抵扣回滚 优惠核心1.0
        /// </summary>
        /// <param name="refundId"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> ParkDeduPreRollBack(long refundId, ParkFeeRefundOrder refundOrder = null)
        {
            string desc = string.Empty;
            ContractModel.ResponseModel result = new ContractModel.ResponseModel();
            PayCenter.Protocol.Std.RefundRequest refunRequest = new PayCenter.Protocol.Std.RefundRequest();
            refundOrder = refundOrder == null ? await parkFeeRefundOrderRepo.GetAsync(refundId) : refundOrder;
            if (refundOrder == null)
            {
                result.Code = Code.CodeEnum.RefundOrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.RefundOrderNotExsit.GetDesc();
                return result;
            }

            var order = await parkFeeOrderRepo.GetAsync(refundOrder.OrderID);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }

            #region 记录状态
            if (order.ParkRefundStatus == ParkRefundStatus.None)
            {
                ParkRefundStatus refundstatus = ParkRefundStatus.None;
                ParkDiscountStatus discount = ParkDiscountStatus.None;
                if (refundOrder.RefundPrice > 0)
                {
                    refundstatus = ParkRefundStatus.MoneyRefunding;
                }
                if (refundOrder.DeductionDetails != null && refundOrder.DeductionDetails.Count > 0 && refundOrder.DeductionDetails.Count(x => x.Amount > 0 || x.Minutes > 0) > 0)
                {
                    discount = ParkDiscountStatus.MoneyRefunding;
                }
                await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.OrderID, x => x.Set(u => u.ParkRefundStatus, refundstatus).Set(u => u.ParkDiscountStatus, discount));//edit by wulefu 2018-05-09
            }
            #endregion

            if (refundOrder.RefundPrice - refundOrder.RefundApplyPrice != 0)
            {
                //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "退款服务--->正在准备向支付中心发起退款请求"));
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.MoneyRefunding).Set(u => u.UpdateTime, DateTime.Now));
                //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->正在准备向支付中心发起退款请求"));

                refundOrder.RefundApplyPrice = (double)((decimal)refundOrder.RefundPrice - (decimal)refundOrder.RefundedPrice);
                #region 退钱 add by liukang 2017-4-11
                refunRequest.RefundNo = refundOrder.RefundOrderTradeNo;
                refunRequest.OrderNo = order.OrderTradeNo;
                refunRequest.Amount = ((decimal)refundOrder.RefundPrice - (decimal)refundOrder.RefundedPrice) / (decimal)100.0;
                refunRequest.OperatorUserId = 0;//退款审核人的用户ID
                refunRequest.OperatorName = "业务系统";//退款审核人姓名
                refunRequest.RefundDes = refundOrder.RefundApplyMemo;
                var refundResult = await PayService.Instance.RefundAsync(refunRequest);
                if (refundResult.Code != 1)
                {
                    // 退款接口失败，需要进行重试 1s/2s/5s/15s/30s/60s/60s/120s
                    if (refundOrder.RefundTryTimes < 8)
                    {
                        await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"向支付中心申请创建退款单失败，尝试次数：{refundOrder.RefundTryTimes + 1}次，退款单号：{refundOrder.RefundOrderNo}"));
                        await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"向支付中心申请创建退款单失败，尝试次数：{refundOrder.RefundTryTimes + 1}次，退款单号：{refundOrder.RefundOrderNo}"));
                        result.Code = 3; // 退款失败重试
                        return result;
                    }
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.RefundOrderID, (refundResult.Data != null ? refundResult.Data.RefundId : ("Code:" + refundResult.Code)))
                    .Set(u => u.UpdateTime, DateTime.Now).Set(u => u.ParkRefundStatus, ParkRefundStatus.RefundFail));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->向支付中心申请退款失败,原因:" + refundResult.Message + ""));
                    result.Code = 3; // 退款失败重试
                    return result;
                }
                else
                {
                    //修改回滚金额，同时重置重试次数重置用于权益
                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundApplyPrice, (double)((decimal)refundOrder.RefundPrice - (decimal)refundOrder.RefundedPrice)).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.RefundTryTimes, 0).Set(u => u.ReTryTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                    //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->向支付中心发起退款请求成功,请求退款金额为：{0} 元", refunRequest.Amount)));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, $"向支付中心申请创建退款单成功，尝试次数：{refundOrder.RefundTryTimes + 1}次，退款单号：{refundOrder.RefundOrderNo}"));
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.RefundOrderID, refundResult.Data.RefundId).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.ParkRefundStatus, ParkRefundStatus.RefundApplied), writeConcern: WriteConcern.Acknowledged);
                    //await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("退款服务--->创建支付中心退款单单,RefundOrderID{0}", refundResult.Data.RefundId)));
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, $"向支付中心申请创建退款单成功，尝试次数：{refundOrder.RefundTryTimes}次，退款单号：{refundOrder.RefundOrderNo}"));

                    refundOrder.RefundedPrice = refundOrder.RefundPrice;
                    var refundDedu = await ParkDeduPreRollBack(refundOrder.ID, refundOrder);
                    if (refundDedu.Code != 1)
                    {
                        await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.NeedRefundRetry).Set(u => u.UpdateTime, DateTime.Now).Set(u=>u.Executed,false));
                    }
                }
                #endregion

                result.Code = 2; // 退款Code
                return result;
            }
            else
            {
                await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, "退款服务--->正在准备回滚抵扣"));
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.DeduRefunding).Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->正在准备回滚抵扣"));

                //if (refundOrder.RefundOrderRecordList?.Count > 0)
                if (order.NewVersion.HasValue)
                {
                    if(order.NewVersion == 2)
                    {
                        result = await discountService.ParkRightsRollBackV31(order, refundOrder);
                    }
                    else
                    {
                        result = await discountService.ParkRightsRollBack(order, refundOrder);
                    }
                }
                else
                {
                    result = await ParkDeduRollBack(order, refundOrder);
                }

                if (result.Code != 1)
                {
                    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, string.Format("退款服务--->回滚抵扣异常,原因：{0},等待重试", result.Message)));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->回滚抵扣异常,原因：{0},等待重试", result.Message)));

                    result.Code = 3;
                    return result;
                }
                else
                {
                    ParkDiscountStatus discount = ParkDiscountStatus.None;
                    if (refundOrder.DeductionDetails != null && refundOrder.DeductionDetails.Count > 0 && refundOrder.DeductionDetails.Count(x => x.Amount > 0 || x.Minutes > 0) > 0)
                    {
                        discount = ParkDiscountStatus.RefundSuccess;
                    }
                    else
                    {
                        discount = ParkDiscountStatus.None;
                    }

                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.OrderID, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.RefundSuccess).Set(u => u.ParkDiscountStatus, discount).Set(u => u.ParkOrderStatus, ParkOrderStatus.Fail));//edit by wulefu 2018-04-20
                    await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->退款成功，抵扣回滚成功"));

                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.RefundSuccess).Set(u => u.UpdateTime, DateTime.Now));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->退款成功，将退款单状态改为退款成功(退款情况以支付中心为准)， 目前尝试次数为{0}次", refundOrder.RefundTryTimes + 1)));
                }
            }
            return result;
        }

        /// <summary>
        /// 停车抵扣回滚 已废弃
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> ParkDeduRollBack(ParkFeeOrder order, ParkFeeRefundOrder refundOrder)
        {
            string desc = string.Empty;
            int code = 1;
            List<string> logList = new List<string>();
            ContractModel.ResponseModel result = new ContractModel.ResponseModel();

            // 停车抵扣回滚
            foreach (var flag in refundOrder.RefundFlag.Where(x => !refundOrder.RefundedFlag.Contains(x)))
            {
                switch (flag)
                {
                    case (int)Enum.DeductionType.Right:
                        var right = await this.UseMemberRight(order.MallID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, order.MemberRightsID, Park.Enum.Status.Normal);
                        if (right.Code == 1)
                        {
                            refundOrder.RefundedFlag.Add(Enum.DeductionType.Right.GetValue());
                            await AddRefundLog(order, refundOrder, "退款服务--->会员权益回滚成功");
                        }
                        else
                        {
                            code = 0;
                            logList.Add(string.Format("会员权益回滚失败，原因：{0}", right.Message));
                            await AddRefundLog(order, refundOrder, string.Format("退款服务--->会员权益回滚失败，原因：{0}", right.Message));
                        }
                        break;
                    case (int)Enum.DeductionType.Allowance:
                        var allowance = await this.UseMallAllowance(order.MallID, order.UID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, order.MallAllowanceID, Park.Enum.Status.Normal);
                        if (allowance.Code == 1)
                        {
                            refundOrder.RefundedFlag.Add(Enum.DeductionType.Allowance.GetValue());
                            await AddRefundLog(order, refundOrder, "退款服务--->商场补贴回滚成功");
                        }
                        else
                        {
                            code = 0;
                            logList.Add(string.Format("商场补贴回滚失败，原因：{0}", allowance.Message));
                            await AddRefundLog(order, refundOrder, string.Format("退款服务--->商场补贴回滚失败，原因：{0}", allowance.Message));
                        }
                        break;
                    case (int)Enum.DeductionType.Coupon:
                        var coupon = await this.UseParkCoupon(order.MallID, order.UID, order.CouponCodes, Park.Enum.Status.Normal);
                        if (coupon.Code == 1)
                        {
                            refundOrder.RefundedFlag.Add(Enum.DeductionType.Coupon.GetValue());
                            await AddRefundLog(order, refundOrder, "退款服务--->停车券回滚成功");
                        }
                        else
                        {
                            code = 0;
                            logList.Add(string.Format("停车券回滚失败，原因：{0}", coupon.Message));
                            await AddRefundLog(order, refundOrder, string.Format("退款服务--->停车券回滚失败，原因：{0}", coupon.Message));
                        }
                        break;
                    case (int)Enum.DeductionType.Bonus:
                        if (order.PayChannel == 2 && order.PayChannel == 1)//edit by wulefu 2018-04-20
                        {//免密支付回滚积分，也就是现在的万科和环球港积分回滚接口
                            var bonusRollback = await ClientUser.Service.StandardClient.APIClient.GetInstance.BonusRollbackAsync(new BonusRollbackRequest()
                            {
                                MallID = order.MallID,
                                UID = order.UID,
                                BonusAction = ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu_Return,
                                TradeSerialNo = order.OrderTradeNo,
                            });
                            if (bonusRollback.Code == 1)
                            {
                                refundOrder.RefundedFlag.Add(Enum.DeductionType.Bonus.GetValue());
                                await AddRefundLog(order, refundOrder, "退款服务--->会员积分回滚成功");
                            }
                            else
                            {
                                code = 0;
                                logList.Add(string.Format("会员积分回滚失败，原因：{0}", bonusRollback.Message));
                                await AddRefundLog(order, refundOrder, string.Format("退款服务--->会员积分回滚失败，原因：{0}", bonusRollback.Message));
                            }
                        }
                        else
                        {
                            var bonus = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                            {
                                MallID = order.MallID,
                                UserID = order.UID,
                                Bonus = order.Bonus,
                                BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu_Return,
                                BonusTime = DateTime.Now,
                                Reason = "积分退还",
                                RefID = string.Concat("rf_", order.OrderTradeNo),
                                IsAsynchronous = true,
                            });
                            if (bonus.Code == 1)
                            {
                                refundOrder.RefundedFlag.Add(Enum.DeductionType.Bonus.GetValue());
                                await AddRefundLog(order, refundOrder, "退款服务--->会员积分回滚成功");
                            }
                            else
                            {
                                code = 0;
                                logList.Add(string.Format("会员积分回滚失败，原因：{0}", bonus.Message));
                                await AddRefundLog(order, refundOrder, string.Format("退款服务--->会员积分回滚失败，原因：{0}", bonus.Message));
                            }
                        }
                        break;
                    case (int)Enum.DeductionType.ThirdPrivilege:
                        break;
                    default:
                        break;
                }
            }

            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Inc(u => u.RefundTryTimes, 1).Set(u => u.RefundedFlag, refundOrder.RefundedFlag).Set(u => u.UpdateTime, DateTime.Now));

            result.Code = code;
            result.Message = string.Join(",", logList);
            return result;
        }

        /// <summary>
        /// 积分券使用日志添加
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task AddUseLog(ParkFeeOrder order)
        {
            if (order.UID > 0 || !string.IsNullOrWhiteSpace(order.OpenId))
            {
                //记录积分使用情况
                if (order.Bonus > 0)
                    await parkBonusLogRepo.InsertAsync(new ParkBonusLog(order.MallID, order.ParkID, order.UID, order.OpenId, order.Bonus));
                //记录券使用情况
                if (!string.IsNullOrWhiteSpace(order.CouponCodes) && !order.CouponCodes.Equals("0"))
                    order.CouponCodes.Split(',').ToList().ForEach(x => parkCouponLogRepo.InsertAsync(new ParkCouponLog(mallID: order.MallID, parkId: order.ParkID, uid: order.UID, openId: order.OpenId, couponCode: x)));
            }
        }

        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrder"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task AddRefundLog(ParkFeeOrder order, ParkFeeRefundOrder refundOrder, string desc)
        {
            await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, desc));
            await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, desc));
        }
        #endregion

        #region DTO对象转换
        /// <summary>
        /// DTO转换
        /// </summary>
        /// <param name="right"></param>
        /// <returns></returns>
        private MemberRightModel GetMemberRightData(Entity.ParkMemberRight right)
        {
            return new MemberRightModel()
            {
                MemberGrade = right.Right.MemberLevel,
                RightID = right.ID,
                RightType = right.Right.RightType.GetValue(),
                RightTime = right.Right.MemberTime,
                RightAmount = right.Right.MemberAmount,
            };
        }

        /// <summary>
        /// DTO转换
        /// </summary>
        /// <param name="right"></param>
        /// <returns></returns>
        private MallAllowanceModel GetMallAllowanceData(Entity.ParkMallAllowance allowance)
        {
            return new MallAllowanceModel()
            {
                AllowanceID = allowance.ID,
                AllowanceTarget = allowance.Allowance.MallAllowanceTarget.GetValue(),
                AllowanceType = allowance.Allowance.MallAllowanceType.GetValue(),
                AllowanceTime = allowance.Allowance.MallAllowanceTime,
                AllowanceAmount = allowance.Allowance.MallAllowanceAmount
            };
        }

        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private List<ParkCouponModel> GetApiCouponListData(List<ApiParkCouponModel> data)
        {
            List<ParkCouponModel> couponList = new List<ParkCouponModel>();
            if (data != null && data.Count > 0)
            {
                foreach (var item in data.OrderByDescending(x => x.amount).ThenByDescending(x => x.time).ThenBy(x => x.et))
                {
                    couponList.Add(new ParkCouponModel()
                    {
                        CouponId = item.cid.ToString(),
                        CouponName = item.n,
                        ExpireTime = item.et,
                        CouponAmountOffset = Math.Round(item.amount * (double)100.0, 0, MidpointRounding.AwayFromZero),
                        CouponTimeOffset = item.time
                    });
                }
            }
            return couponList;
        }

        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private List<ParkCouponModel> GetApiCouponListData(List<GetMyCouponListModel> data)
        {
            List<ParkCouponModel> couponList = new List<ParkCouponModel>();
            if (data != null && data.Count > 0)
            {
                foreach (var item in data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                {
                    couponList.Add(new ParkCouponModel()
                    {
                        CouponId = item.VCode,
                        CouponName = item.Name,
                        ExpireTime = item.OverdueTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        CouponAmountOffset = Math.Round(item.InsteadMoney * (double)100.0, 0, MidpointRounding.AwayFromZero),
                        CouponTimeOffset = item.InsteadTime
                    });
                }
            }
            return couponList;
        }

        ///// <summary>
        ///// 转换DTO对象
        ///// </summary>
        ///// <param name="data"></param>
        ///// <returns></returns>
        //private List<ParkCouponModel> GetApiCouponListData(QueryCurrentCouponModel data)
        //{
        //    List<ParkCouponModel> couponList = new List<ParkCouponModel>();
        //    if (data != null && data.CouponList != null)
        //    {
        //        foreach (var item in data.CouponList.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
        //        {
        //            couponList.Add(new ParkCouponModel()
        //            {
        //                CouponId = item.VCode,
        //                CouponName = item.Name,
        //                ExpireTime = item.OverdueTime.ToString("yyyy-MM-dd HH:mm:ss"),
        //                CouponAmountOffset = Math.Round(item.InsteadMoney * (double)100.0, 0, MidpointRounding.AwayFromZero),
        //                CouponTimeOffset = item.InsteadTime
        //            });
        //        }
        //    }

        //    return couponList;
        //}

        #endregion

        #region 退款单创建
        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="orderPrice"></param>
        /// <param name="desc"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<ParkFeeRefundOrder> CreateRefundOrder(string orderTradeNo, double orderPrice, string desc, string memo, ParkFeeOrder order = null)
        {
            order = order == null ? await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == orderTradeNo) : order;
            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.Refunding));
            await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(order, desc));

            var refundOrder = await parkFeeRefundOrderRepo.GetAsync(x => x.MallID == order.MallID && x.OrderTradeNo == orderTradeNo);
            if (refundOrder != null)
            {
                if (refundOrder.RefundPrice + orderPrice <= refundOrder.OrderPrice)
                {
                    //await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Inc(u => u.RefundPrice, orderPrice).Set(u => u.RefundStatus, Enum.RefundStatus.NeedRefundRetry).Set(u => u.Executed, false).Set(u => u.UpdateTime, DateTime.Now));
                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Inc(u => u.RefundPrice, orderPrice).Set(u => u.RefundStatus, Enum.RefundStatus.WaitRefundAuto).Set(u => u.Executed, false).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.RefundTryTimes, 0));
                }
                else
                {
                    //await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.NeedRefundRetry).Set(u => u.Executed, false).Set(u => u.UpdateTime, DateTime.Now));
                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.WaitRefundAuto).Set(u => u.Executed, false).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.RefundTryTimes, 0));
                }
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, desc));
            }
            else
            {
                refundOrder = new Mc.Park.Entity.ParkFeeRefundOrder(order, memo: memo);
                refundOrder.RefundPrice = orderPrice;
                refundOrder.RefundOrderNo = await Mc.Park.Service.IncrementedService.GetInstance.GetRefundOrderNo(order.MallID);
                refundOrder.RefundOrderTradeNo = await Mc.Park.Service.IncrementedService.GetInstance.GetRefundOrderTradeNo(order.MallID, order.PayType);

                await parkFeeRefundOrderRepo.InsertAsync(refundOrder);
                await parkFeeRefundOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeRefundOrderLog(refundOrder, desc));
            }

            return refundOrder;
        }


        /// <summary>
        /// 创建退款单，只包含付款金额，不包含权益
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="orderPrice"></param>
        /// <param name="desc"></param>
        /// <param name="memo"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<ParkFeeRefundOrder> CreateRefundOrderWithOut(string orderTradeNo, double orderPrice, string desc, string memo, ParkFeeOrder order = null)
        {
            order = order == null ? await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == orderTradeNo) : order;
            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.Refunding));
            await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(order, desc));

            var refundOrder = await parkFeeRefundOrderRepo.GetAsync(x => x.MallID == order.MallID && x.OrderTradeNo == orderTradeNo);
            if (refundOrder != null)
            {
                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Inc(u => u.RefundPrice, orderPrice)
                .Set(u => u.RefundStatus, Enum.RefundStatus.NeedRefundRetry)
                .Set(u => u.RefundFlag, new List<int>())
                .Set(u => u.DeductionDetails, new List<DeductionDetail>())
                .Set(u => u.RefundOrderRecordList, new List<string>())
                .Set(u => u.UpdateTime, DateTime.Now));
                await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, desc));
            }
            else
            {
                refundOrder = new Mc.Park.Entity.ParkFeeRefundOrder(order, memo: memo);
                refundOrder.RefundFlag = new List<int>();
                refundOrder.DeductionDetails = new List<DeductionDetail>();
                refundOrder.RefundOrderRecordList = new List<string>();
                refundOrder.RefundPrice = orderPrice;
                refundOrder.RefundOrderNo = await Mc.Park.Service.IncrementedService.GetInstance.GetRefundOrderNo(order.MallID);
                refundOrder.RefundOrderTradeNo = await Mc.Park.Service.IncrementedService.GetInstance.GetRefundOrderTradeNo(order.MallID, order.PayType);

                await parkFeeRefundOrderRepo.InsertAsync(refundOrder);
                await parkFeeRefundOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeRefundOrderLog(refundOrder, desc));
            }

            return refundOrder;
        }

        #endregion

        #region 修改订单ParkOrderStatus状态
        /// <summary>
        /// 修改订单ParkOrderStatus状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="parkOrderStatus"></param>
        /// <returns></returns>
        public async Task ChangeParkFeeOrder(ParkFeeOrder order, ParkOrderStatus parkOrderStatus)
        {
            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.ParkOrderStatus, parkOrderStatus).Set(u => u.UpdateTime, DateTime.Now));
        }

        #endregion


        #region 停车抵扣核销-----成万定制核销 add by wulefu 2018-02-25
        /// <summary>
        /// 停车抵扣的核销
        /// </summary>
        /// <param name="order"></param>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task<GetPayParkFeeResponse> ParkDeduVerifyHuaRun(ParkFeeOrder order)
        {
            string desc = string.Empty;
            ParkFeeOrderLog log = null;
            GetPayParkFeeResponse result = new GetPayParkFeeResponse();

            try
            {
                #region 会员权益核销
                if (!string.IsNullOrWhiteSpace(order.MemberRightsID) && (order.MemberRightAmountOffset > 0 || order.MemberRightTimeOffset > 0))
                {
                    var memberRight = await this.UseMemberRight(order.MallID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, order.MemberRightsID);
                    if (memberRight.Code != 1)
                    {
                        order.VerifyStatus = Enum.VerifyStatus.RightVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单会员权益核销失败", order.OrderTradeNo);
                        log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, memberRight.Message));
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = memberRight.Code;
                        result.Message = desc;
                        return result;
                    }
                }
                #endregion

                #region 商场补贴 add by ming 20170329
                if (!string.IsNullOrWhiteSpace(order.MallAllowanceID))
                {
                    var allowance = await this.UseMallAllowance(order.MallID, order.UID, order.MemberInfo.CardNo, order.MemberInfo.Mobile, order.MallAllowanceID);
                    if (allowance.Code != 1)
                    {
                        order.VerifyStatus = Enum.VerifyStatus.AllowanceVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单商场补贴核销失败", order.OrderTradeNo);
                        log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, allowance.Message));
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = allowance.Code;
                        result.Message = desc;
                        return result;
                    }
                }
                #endregion

                #region 停车券核销
                if (!string.IsNullOrWhiteSpace(order.CouponCodes) && !order.CouponCodes.Equals("0"))
                {
                    var parkCoupon = await this.UseParkCoupon(order.MallID, order.UID, order.CouponCodes, mallName: order.MallName);
                    if (parkCoupon.Code != 1)
                    {
                        order.VerifyStatus = Enum.VerifyStatus.CouponVerifyFail;
                        await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);
                        desc = string.Format("业务系统--->交易号为:{0}的已支付的订单券（ID:{1}）核销失败,原因：{2}", order.OrderTradeNo, order.CouponCodes, parkCoupon.Message);
                        log = new ParkFeeOrderLog(order, desc);
                        await parkFeeOrderLogRepo.InsertAsync(log);

                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = desc;
                        return result;
                    }
                }
                #endregion

                #region 积分核销
                if (order.Bonus > 0)
                {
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
                            Bonus = -order.Bonus,
                            BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                            BonusTime = DateTime.Now,
                            Reason = "停车费扣减",
                            RefID = order.OrderTradeNo,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            order.VerifyStatus = Enum.VerifyStatus.BounsVerifyFail;
                            await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                            desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分扣减失败", order.OrderTradeNo);
                            log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, bonusPostResponse.Message));
                            await parkFeeOrderLogRepo.InsertAsync(log);

                            result.Code = bonusPostResponse.Code;
                            result.Message = desc;
                            return result;
                        }
                    }
                }
                #endregion

                order.VerifyStatus = Enum.VerifyStatus.VerifySuccess;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                desc = string.Format("业务系统--->交易号为:{0}的已支付的订单积分券核销成功", order.OrderTradeNo);
                log = new ParkFeeOrderLog(order, desc);
                await parkFeeOrderLogRepo.InsertAsync(log);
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
