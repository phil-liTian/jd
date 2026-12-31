using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Discount.Service;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Park.Entity.DZCommonRightSet;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 卓越 积分 HasFirstDis（对比ZYBonusDiscountService添加楼层判断）
    /// </summary>
    [ParameterCheck]
    public class ZYBonus2DiscountService : BaseDiscountService, IDiscountService
    {
        public ZYBonus2DiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 1;

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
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

            if (request.Bonus == -1)
            {
                result.Data.ShowType = 1;
                result.Data.IsShow = true;//展示
                result.Data.Status = false;
                result.Data.ListTips = $"积分系统异常暂无法为您提供优惠";
                return result;
            }

            if (request.Bonus == -2)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"您的会员卡已冻结";
                return result;
            }

            var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
            if (rightsSet == null || rightsSet.ZYBonusSet == null)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "未配置优惠规则";
                return result;
            }
            var bonusRulesListT = rightsSet.ZYBonusSet.BonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList();
            if (bonusRulesListT == null || bonusRulesListT?.Count == 0)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }

            var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
            bool HasFirstDis = false;
            var floor = "";
            try
            {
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
            catch { }

            // 定制，判断与线下优惠是否同时使用
            if (!rightsSet.ZYBonusSet.CanUseWithOffline && HasFirstDis)
            {
                result.Code = 0;
                result.Message = "与线下优惠不能同时使用";
                return result;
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
            //0|积分抵扣金额  1|积分抵扣时长
            int deductionType = 0;
            //需要的积分
            double needBonus = 0;
            //key:积分 value:金额/时长
            Dictionary<string, double> dic = new Dictionary<string, double>();
            BonusRules bonusRules = null;
            int usedNumberDaily = 0;//每日积分使用次数

            if ((!string.IsNullOrEmpty(request.RefID) || !string.IsNullOrEmpty(request.CardNo)) && request.Bonus > 0 && request.NeedPayAmount > 0)
            {
                var zyBonusSet = rightsSet.ZYBonusSet;
                double needPayAmount = request.NeedPayAmount;
                double parkingMinutes = request.ParkingMinutes;

                DateTime now = DateTime.Now;
                //当前积分规则列表
                List<BonusRules> bonusRulesList = new List<BonusRules>();
                List<double> bonusConvertTime = new List<double>();

                //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                foreach (var item in zyBonusSet.BonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                {
                    switch (item.BonusConvertTimeType)
                    {
                        case Enum.BonusConvertTimeType.PlanTime:
                            if (now >= item.PlanStartTime && now <= item.PlanEndTime)
                                bonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Holiday:
                            var calendarList = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);// HolidayList;
                            if (calendarList.Contains(now.ToString("yyyy-MM-dd")))
                                bonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Workday:
                            if (now.DayOfWeek != DayOfWeek.Saturday && now.DayOfWeek != DayOfWeek.Sunday)
                                bonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Weekend:
                            if (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday)
                                bonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.AllTime:
                            bonusRulesList.Add(item);
                            break;
                    }
                }
                if (bonusRulesList.Count > 0)
                {
                    //当前时间段对应的积分规则
                    bonusRules = bonusRulesList.Find(x => x.BonusConvertTimeType == bonusRulesList.Min(y => y.BonusConvertTimeType));
                    deductionType = bonusRules.DeductionType;

                    if (bonusRules.BonusLimitType == 0)
                    {
                        usedNumberDaily = await parkBonusLogRepo.GetBonusNumber(request.MallID, request.ParkID, request.UID, now);
                    }
                    //积分使用次数限制
                    if (bonusRules.BonusLimitType == 1
                         || (bonusRules.BonusLimitType == 0 && usedNumberDaily < bonusRules.Number))
                    {
                        //积分抵扣金额
                        if (deductionType == 0)
                        {
                            double min = 0;
                            double max = 0;
                            bool? isEqual = null;//需支付金额对应的最小兑换单位所在层级是否需要提高一档

                            if (bonusRules.NewBonusConvertUnit == 0)
                                bonusRules.NewBonusConvertUnit = 1;

                            if (bonusRules.NewIsOpenBonusUnit)
                            {
                                if (bonusRules.LeastBonus == 0 || ((bonusRules.LeastBonus % bonusRules.NewBonusConvertRules) != 0))
                                    bonusRules.LeastBonus = 1 * bonusRules.NewBonusConvertRules;

                                //最小兑换单位对应积分数(跨度)
                                var leastBonusUnit = bonusRules.LeastBonus; min = leastBonusUnit;
                                //最小兑换单位对应金额数
                                var leastBonusMoney = Math.Floor(leastBonusUnit / bonusRules.NewBonusConvertRules * bonusRules.NewBonusConvertUnit);
                                //车费对应最大抵扣金额（向下取整）
                                isEqual = (needPayAmount / 100) % leastBonusMoney == 0;
                                var leastMoney = Math.Ceiling(Math.Floor(needPayAmount / leastBonusMoney / (double)100.0) * leastBonusMoney);
                                //车费最大抵扣积分（向下取整）
                                var leastBonus = Math.Ceiling(leastMoney / bonusRules.NewBonusConvertUnit * bonusRules.NewBonusConvertRules);
                                //需要使用积分
                                needBonus = leastBonus >= request.Bonus ? Math.Ceiling(Math.Floor(request.Bonus / leastBonusUnit) * leastBonusUnit) : leastBonus;
                                //设置了用户最多可使用
                                if (bonusRules.MaxBonbus > 0)
                                    needBonus = (needBonus >= bonusRules.MaxBonbus ? bonusRules.MaxBonbus : needBonus);
                                max = needBonus;
                            }
                            else
                            {
                                //最小兑换单位对应积分数(跨度)
                                var leastBonusUnit = bonusRules.NewBonusConvertRules;

                                min = bonusRules.NewBonusConvertRules / bonusRules.NewBonusConvertUnit;
                                needBonus = Math.Ceiling(needPayAmount * bonusRules.NewBonusConvertRules / bonusRules.NewBonusConvertUnit / (double)100.0) >= request.Bonus ? Math.Ceiling(Math.Floor(request.Bonus / leastBonusUnit) * leastBonusUnit) : Math.Ceiling(needPayAmount * bonusRules.NewBonusConvertRules / bonusRules.NewBonusConvertUnit / (double)100.0);
                                //设置了用户最多可使用
                                if (bonusRules.MaxBonbus > 0)
                                    needBonus = (needBonus >= bonusRules.MaxBonbus ? bonusRules.MaxBonbus : needBonus);
                                max = needBonus;
                                isEqual = max >= min;
                            }

                            if (!(isEqual.HasValue && isEqual.Value) && bonusRules.MaxBonbus > 0 && (max + min) <= bonusRules.MaxBonbus && (max + min) <= request.Bonus)
                            {
                                max = max + min;
                            }
                            for (var i = max; i >= min; i -= min)
                            {
                                dic.Add(i.ToString("0.##"), Math.Round((i / (bonusRules.NewBonusConvertRules / bonusRules.NewBonusConvertUnit / (double)100.0)), 0, MidpointRounding.AwayFromZero));
                            }
                            needBonus = 0;
                        }
                        //积分抵扣时长
                        else if (deductionType == 1)
                        {
                            //最多可用积分
                            var mostBonus = Math.Floor(request.Bonus / bonusRules.NewBonusConvertRules);
                            bonusConvertTime.Add(mostBonus);
                            //最多可用时长
                            var mostTime = Math.Ceiling(parkingMinutes / (bonusRules.NewBonusConvertTimeUnit == 0 ? bonusRules.NewBonusConvertTime : bonusRules.NewBonusConvertTime * 60));
                            bonusConvertTime.Add(mostTime);
                            if (bonusRules.MaxBonbus > 0)
                                bonusConvertTime.Add(Math.Floor(bonusRules.MaxBonbus / bonusRules.NewBonusConvertRules));

                            for (int i = (int)bonusConvertTime.Min(); i > 0; i--)
                            {
                                dic.Add((bonusRules.NewBonusConvertRules * i).ToString("0.##"), ((bonusRules.NewBonusConvertTimeUnit == 0) ? bonusRules.NewBonusConvertTime * i : bonusRules.NewBonusConvertTime * 60 * i));
                            }
                        }
                    }
                }
            }

            result.Data.ShowType = 1;
            result.Data.IsShow = true;//展示
            if (bonusRules != null && bonusRules.BonusLimitType == 0)
            {
                result.Data.PanelTips = $"每日可用积分抵扣{bonusRules.Number}次";
            }
            if (bonusRules != null && bonusRules.MaxBonbus > 0)
            {
                result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}每次最多可使用{bonusRules.MaxBonbus}积分抵扣";
            }
            result.Data.IsIntellegent = rightsSet.BonusIsIntellegent;
            result.Data.IntellegentType = 2;
            result.Data.IsZeroLimit = rightsSet.BonusZeroLimit;


            foreach (KeyValuePair<string, double> item in dic)
            {
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = item.Key;
                m.Amount = deductionType == 0 ? (int)item.Value : 0;
                m.Minutes = deductionType == 1 ? (int)item.Value : 0;
                m.RightsType = deductionType;
                if (m.RightsType == 0)
                {
                    m.RightsName = string.Format("{0}积分抵扣{1}元", item.Key, (m.Amount / (double)100.0).ToString("0.##"));
                }
                else if (m.RightsType == 1)
                {
                    m.RightsName = string.Format("{0}积分抵扣{1}", item.Key, Revert(m.Minutes));
                }
                if (result.Data.RightsList.Count == 0)
                {
                    result.Data.ListTips = $"{item.Key}积分可用";
                }
                result.Data.RightsList.Add(m);
            }
            if (result.Data.RightsList.Count > 0)
            {
                result.Data.Status = true;
            }
            else
            {
                result.Data.Status = false;
                result.Data.ListTips = usedNumberDaily >= bonusRules?.Number ? "您已经享受过优惠了" : "您的积分不足";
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

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var rightsSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID);
                    if (rightsSet == null || rightsSet.ZYBonusSet == null)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "未配置优惠规则";
                        return result;
                    }

                    if (order.PayType == Park.Enum.PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        #region 检查积分对应的优惠信息是否有误

                        var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
                        if (park == null)
                        {
                            result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                            result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                            return result;
                        }

                        //当前积分规则列表
                        List<BonusRules> bonusRulesList = new List<BonusRules>();
                        List<double> bonusConvertTime = new List<double>();
                        DateTime now = DateTime.Now.AddMinutes(-7);
                        BonusRules parkBonusRules = null;

                        //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                        foreach (var item in rightsSet.ZYBonusSet.BonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                        {
                            switch (item.BonusConvertTimeType)
                            {
                                case Enum.BonusConvertTimeType.PlanTime:
                                    if (now >= item.PlanStartTime && now <= item.PlanEndTime)
                                        bonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Holiday:
                                    var calendarList = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);// HolidayList;
                                    if (calendarList.Contains(now.ToString("yyyy-MM-dd")))
                                        bonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Workday:
                                    if (now.DayOfWeek != DayOfWeek.Saturday && now.DayOfWeek != DayOfWeek.Sunday)
                                        bonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Weekend:
                                    if (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday)
                                        bonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.AllTime:
                                    bonusRulesList.Add(item);
                                    break;
                            }
                        }
                        if (bonusRulesList.Count > 0)
                        {
                            //当前时间段对应的积分规则
                            parkBonusRules = bonusRulesList.Find(x => x.BonusConvertTimeType == bonusRulesList.Min(y => y.BonusConvertTimeType));

                            if (parkBonusRules.BonusLimitType == 0)
                            {
                                var usedNumberDaily = await parkBonusLogRepo.GetBonusNumber(request.MallID, request.ParkID, request.UID, now);
                                if (usedNumberDaily > parkBonusRules.Number)
                                {
                                    result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                                    result.Message = Code.CodeEnum.NotEnoughUse.GetDesc();
                                    return result;
                                }
                            }

                            //积分抵扣金额
                            if (parkBonusRules.DeductionType == 0)
                            {
                                if (amount == 0 || minutes > 0)
                                {
                                    result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                    result.Message = Code.CodeEnum.NotHasedItem.GetDesc();
                                    return result;
                                }

                                if (parkBonusRules.NewBonusConvertUnit == 0)
                                    parkBonusRules.NewBonusConvertUnit = 1;

                                if (parkBonusRules.NewIsOpenBonusUnit)
                                {
                                    if (parkBonusRules.LeastBonus == 0 || ((parkBonusRules.LeastBonus % parkBonusRules.NewBonusConvertRules) != 0))
                                        parkBonusRules.LeastBonus = 1 * parkBonusRules.NewBonusConvertRules;

                                    //最小兑换单位对应积分数(跨度)
                                    var leastBonusUnit = parkBonusRules.LeastBonus;
                                    //最小兑换单位对应金额数
                                    var leastBonusMoney = Math.Floor(leastBonusUnit / parkBonusRules.NewBonusConvertRules * parkBonusRules.NewBonusConvertUnit);
                                    if (leastBonusMoney * 100 > amount)
                                    {
                                        result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                        result.Message = Code.CodeEnum.NotHasedItem.GetDesc();
                                        return result;
                                    }
                                    //优惠最大抵扣积分（向下取整）
                                    var leastBonus = Math.Ceiling(amount / (double)100.0 / parkBonusRules.NewBonusConvertUnit * parkBonusRules.NewBonusConvertRules);
                                    //需要使用积分
                                    if ((parkBonusRules.MaxBonbus > 0 && leastBonus > parkBonusRules.MaxBonbus) || leastBonus % parkBonusRules.LeastBonus != 0 || leastBonus > double.Parse(rightID))
                                    {
                                        result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                        result.Message = Code.CodeEnum.NotHasedItem.GetDesc();
                                        return result;
                                    }
                                }
                                else
                                {
                                    var needBonus = Math.Ceiling(amount * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0);
                                    //需要使用积分
                                    if ((parkBonusRules.MaxBonbus > 0 && needBonus > parkBonusRules.MaxBonbus)
                                        || (needBonus % 100 != 0 && (needBonus * 100 * parkBonusRules.NewBonusConvertUnit % parkBonusRules.NewBonusConvertRules) != 0)
                                        || (needBonus % 100 == 0 && (needBonus * parkBonusRules.NewBonusConvertUnit % parkBonusRules.NewBonusConvertRules) != 0)
                                        || needBonus > double.Parse(rightID))
                                    {
                                        result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                        result.Message = Code.CodeEnum.NotHasedItem.GetDesc();
                                        return result;
                                    }
                                }
                            }
                            //积分抵扣时长
                            else if (parkBonusRules.DeductionType == 1)
                            {
                                if (minutes == 0 || amount > 0)
                                {
                                    result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                    result.Message = Code.CodeEnum.NotHasedItem.GetDesc();
                                    return result;
                                }

                                //时长对应金额
                                var bonusTemp = Math.Ceiling((minutes / (parkBonusRules.NewBonusConvertTimeUnit == 0 ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60)) * parkBonusRules.NewBonusConvertRules);
                                var bonusNeed = minutes % (parkBonusRules.NewBonusConvertTimeUnit == 0 ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60);

                                if ((parkBonusRules.MaxBonbus > 0 && bonusTemp > parkBonusRules.MaxBonbus) || bonusNeed != 0 || bonusTemp > double.Parse(rightID))
                                {
                                    result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                                    result.Message = Code.CodeEnum.NotHasedItem.GetDesc();
                                    return result;
                                }
                            }
                        }
                        else
                        {
                            result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                            result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                            return result;
                        }

                        #endregion
                        // 核销积分
                        var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                        {
                            MallID = order.MallID,
                            UserID = order.UID,
                            //Bonus = -order.Bonus,
                            Bonus = -double.Parse(rightID),
                            BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                            BonusTime = DateTime.Now,
                            Reason = "停车费扣减",
                            RefID = order.OrderTradeNo,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            result.Code = 2;//Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }

                        var dzDiscountUseInfo = new DZDiscountUseInfo(order.MallID, order.ParkID, order.ID, order.UID, order.MemberInfo.Mobile, "", 0, order.ID + request.OrderRecord, minutes, (int)amount);
                        await dzDiscountUseInfoRepo.InsertAsync(dzDiscountUseInfo, MongoDB.Driver.WriteConcern.Acknowledged);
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
                //if (request.DeductStates == 2 || request.DeductStates == 0)
                //{
                //    result.Message = "积分核销状态不支持回滚";
                //    return result;
                //}

                order = await parkFeeOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                //if (order.NewVersion.HasValue && order.NewVersion.Value == 2)
                //{
                //    if (request.DeductStates == 2 || request.DeductStates == 0)
                //    {
                //        result.Message = "积分核销状态不支持回滚";
                //        return result;
                //    }
                //}

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        Bonus = double.Parse(rightModel.RightsID),
                        BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                        Reason = "积分退还",
                        RefID = order.OrderTradeNo,
                        RollBackRefID = string.Concat("rf_", request.OrderId),
                    });
                    if (bonusRes.Code == 1)
                    {
                        await dzDiscountUseInfoRepo.DeleteOneAsync(x => x.MallID == order.MallID && x.Identify == request.RightsID);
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


