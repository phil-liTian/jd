using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.MallCardHelper;
using Mc.MVip.Contract.Param;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 武商定制积分规则
    /// </summary>
    public class WSBounusDiscountService : BaseDiscountService, IDiscountService
    {
        public WSBounusDiscountService(long mallID)
        {
            MallID = mallID;
        }

        /// <summary>
        /// 使用标识字符串
        /// </summary>
        private string IdentifyStr = "wx_bonus";
        /// <summary>
        /// 积分接口调用添加后缀
        /// </summary>
        private string Suffix = "_wx_bonus";

        public long MallID { get; set; }
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    if (string.IsNullOrEmpty(PlateNo))
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                }
                catch (Exception ex) { }
            }
            var config = await xtdParkBonusSettingRepo.GetAsync(x => x.ParkID == request.ParkID && x.MallID == request.MallID);
            if (config == null || config.ParkBonusRulesList == null || config.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList().Count == 0)
            {
                result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                return result;
            }

            //0|积分抵扣金额  1|积分抵扣时长
            int deductionType = 0;
            //需要的积分
            double needBonus = 0;
            //key:积分 value:金额/时长
            Dictionary<string, double> dic = new Dictionary<string, double>();
            ParkBonusRules parkBonusRules = null;
            long usedNumberDaily = 0;//每日积分使用次数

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

            if (string.IsNullOrWhiteSpace(PlateNo))
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"车牌号必传";
                return result;
            }

            if ((!string.IsNullOrEmpty(request.RefID) || !string.IsNullOrEmpty(request.CardNo)) && request.Bonus > 0 && request.NeedPayAmount > 0)
            {

                #region 检查车牌是否可享优惠

                var canUsePlateNo = false;

                #region 武商会员查询接口

                var cardNo = request.CardNo;
                var mobile = request.Mobile;
                var mallID = request.MallID;
                //mallID = 10135;
                var resCheck = await CanUsePlateNo(PlateNo, mallID, request.RefID, mobile);

                canUsePlateNo = resCheck.Item1;
                
                #endregion

                if (!canUsePlateNo)
                {
                    if(resCheck.Item2.Data != null && !resCheck.Item2.Data.IsShow)
                    {
                        return resCheck.Item2;
                    }
                    result.Data.ShowType = 1;
                    result.Data.IsShow = true;//展示
                    result.Data.Status = false;
                    result.Data.ListTips = $"缴费车牌非绑定车牌";
                    return result;
                }

                #endregion

                double needPayAmount = request.NeedPayAmount;
                double parkingMinutes = request.ParkingMinutes;

                DateTime now = DateTime.Now;
                //当前积分规则列表
                List<ParkBonusRules> parkBonusRulesList = new List<ParkBonusRules>();
                List<double> bonusConvertTime = new List<double>();

                //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                foreach (ParkBonusRules item in config.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                {
                    switch (item.BonusConvertTimeType)
                    {
                        case Enum.BonusConvertTimeType.PlanTime:
                            if (now >= item.PlanStartTime && now <= item.PlanEndTime)
                                parkBonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Holiday:
                            var calendarList = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);
                            if (calendarList.Contains(now.ToString("yyyy-MM-dd")))
                                parkBonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Workday:
                            if (now.DayOfWeek != DayOfWeek.Saturday && now.DayOfWeek != DayOfWeek.Sunday)
                                parkBonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Weekend:
                            if (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday)
                                parkBonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.AllTime:
                            parkBonusRulesList.Add(item);
                            break;
                    }
                }
                if (parkBonusRulesList.Count > 0)
                {
                    //当前时间段对应的积分规则
                    parkBonusRules = parkBonusRulesList.Find(x => x.BonusConvertTimeType == parkBonusRulesList.Min(y => y.BonusConvertTimeType));
                    deductionType = parkBonusRules.DeductionType;

                    if (parkBonusRules.BonusLimitType == 0 || config.LimitRightsNum > 0)
                    {
                        usedNumberDaily = await dzDiscountUseInfoRepo.XtdUsedCount(request.MallID, request.ParkID, PlateNo, now);
                    }
                    //积分使用次数限制
                    if ((parkBonusRules.BonusLimitType == 1
                         || (parkBonusRules.BonusLimitType == 0 && usedNumberDaily < parkBonusRules.Number)))
                    {
                        //积分抵扣金额
                        if (deductionType == 0)
                        {
                            double min = 0;
                            double max = 0;
                            bool? isEqual = null;//需支付金额对应的最小兑换单位所在层级是否需要提高一档

                            if (parkBonusRules.NewBonusConvertUnit == 0)
                                parkBonusRules.NewBonusConvertUnit = 1;

                            if (parkBonusRules.NewIsOpenBonusUnit)
                            {
                                if (parkBonusRules.LeastBonus == 0 || ((parkBonusRules.LeastBonus % parkBonusRules.NewBonusConvertRules) != 0))
                                    parkBonusRules.LeastBonus = 1 * parkBonusRules.NewBonusConvertRules;

                                //最小兑换单位对应积分数(跨度)
                                var leastBonusUnit = parkBonusRules.LeastBonus; min = leastBonusUnit;
                                //最小兑换单位对应金额数
                                var leastBonusMoney = Math.Floor(leastBonusUnit / parkBonusRules.NewBonusConvertRules * parkBonusRules.NewBonusConvertUnit);
                                //车费对应最大抵扣金额（向下取整）
                                isEqual = (needPayAmount / 100) % leastBonusMoney == 0;
                                var leastMoney = Math.Ceiling(Math.Floor(needPayAmount / leastBonusMoney / (double)100.0) * leastBonusMoney);
                                //车费最大抵扣积分（向下取整）
                                var leastBonus = Math.Ceiling(leastMoney / parkBonusRules.NewBonusConvertUnit * parkBonusRules.NewBonusConvertRules);
                                //需要使用积分
                                needBonus = leastBonus >= request.Bonus ? Math.Ceiling(Math.Floor(request.Bonus / leastBonusUnit) * leastBonusUnit) : leastBonus;
                                //设置了用户最多可使用
                                if (parkBonusRules.MaxBonbus > 0)
                                    needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                max = needBonus;
                            }
                            else
                            {
                                //最小兑换单位对应积分数(跨度)
                                var leastBonusUnit = parkBonusRules.NewBonusConvertRules;

                                min = parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit;
                                needBonus = Math.Ceiling(needPayAmount * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0) >= request.Bonus ? Math.Ceiling(Math.Floor(request.Bonus / leastBonusUnit) * leastBonusUnit) : Math.Ceiling(needPayAmount * parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0);
                                //设置了用户最多可使用
                                if (parkBonusRules.MaxBonbus > 0)
                                    needBonus = (needBonus >= parkBonusRules.MaxBonbus ? parkBonusRules.MaxBonbus : needBonus);
                                max = needBonus;
                                isEqual = max >= min;
                            }

                            if (!(isEqual.HasValue && isEqual.Value) && parkBonusRules.MaxBonbus > 0 && (max + min) <= parkBonusRules.MaxBonbus && (max + min) <= request.Bonus)
                            {
                                max = max + min;
                            }
                            for (var i = max; i >= min; i -= min)
                            {
                                dic.Add(i.ToString("0.##"), Math.Round((i / (parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0)), 0, MidpointRounding.AwayFromZero));
                            }
                            needBonus = 0;
                        }
                        //积分抵扣时长
                        else if (deductionType == 1)
                        {
                            //最多可用积分
                            var mostBonus = Math.Floor(request.Bonus / parkBonusRules.NewBonusConvertRules);
                            bonusConvertTime.Add(mostBonus);
                            //最多可用时长
                            var mostTime = Math.Ceiling(parkingMinutes / (parkBonusRules.NewBonusConvertTimeUnit == 0 ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60));
                            bonusConvertTime.Add(mostTime);
                            if (parkBonusRules.MaxBonbus > 0)
                                bonusConvertTime.Add(Math.Floor(parkBonusRules.MaxBonbus / parkBonusRules.NewBonusConvertRules));

                            for (int i = (int)bonusConvertTime.Min(); i > 0; i--)
                            {
                                dic.Add((parkBonusRules.NewBonusConvertRules * i).ToString("0.##"), ((parkBonusRules.NewBonusConvertTimeUnit == 0) ? parkBonusRules.NewBonusConvertTime * i : parkBonusRules.NewBonusConvertTime * 60 * i));
                            }
                        }
                    }
                }
            }
            result.Data.ShowType = 1;
            result.Data.IsShow = true;//展示
            if (parkBonusRules != null && parkBonusRules.BonusLimitType == 0)
            {
                result.Data.PanelTips = $"每日可用积分抵扣{parkBonusRules.Number}次";
            }
            if (parkBonusRules != null && parkBonusRules.MaxBonbus > 0)
            {
                result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}每次最多可使用{parkBonusRules.MaxBonbus}积分抵扣";
            }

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
                    result.Data.ListTips = $"请选择，{item.Key}积分可用";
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
                result.Data.ListTips = usedNumberDaily >= parkBonusRules?.Number ? "享受停车权益已达每日上限" : "您的积分不足";
            }
            //支持0元限制
            result.Data.IsZeroLimit = config.BonusZeroLimit;
            result.Data.IsIntellegent = config.IsIntellegent;
            // 积分已排序，所以这里设置1，选择第一个
            result.Data.IntellegentType = 2;
            return result;
        }

        /// <summary>
        /// 核销积分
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
                    #region 检查车牌是否可享优惠

                    var canUsePlateNo = false;

                    #region 武商会员查询接口
                    
                    if (order.MemberInfo != null)
                    {
                        var resCheck = await CanUsePlateNo(order.PlateNo, order.MallID, order.MemberInfo.CardID, order.MemberInfo.Mobile);
                        canUsePlateNo = resCheck.Item1;
                    }

                    #endregion

                    if (!canUsePlateNo)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = $"车牌不可享优惠,{(order.MemberInfo == null ? "会员无信息": Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo))}";
                        return result;
                    }

                    #endregion

                    if (order.PayType == PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        #region 检查积分对应的优惠信息是否有误

                        var config = await xtdParkBonusSettingRepo.GetAsync(x => x.ParkID == request.ParkID && x.MallID == request.MallID);
                        if (config == null || config.ParkBonusRulesList == null)
                        {
                            result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                            result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                            return result;
                        }

                        //当前积分规则列表
                        List<ParkBonusRules> parkBonusRulesList = new List<ParkBonusRules>();
                        List<double> bonusConvertTime = new List<double>();
                        DateTime now = DateTime.Now.AddMinutes(-7);
                        ParkBonusRules parkBonusRules = null;
                        //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                        foreach (ParkBonusRules item in config.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                        {
                            switch (item.BonusConvertTimeType)
                            {
                                case Enum.BonusConvertTimeType.PlanTime:
                                    if (now >= item.PlanStartTime && now <= item.PlanEndTime)
                                        parkBonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Holiday:
                                    var calendarList = await calendarRepo.CalendarList(Enum.BonusConvertTimeType.Holiday);// HolidayList;
                                    if (calendarList.Contains(now.ToString("yyyy-MM-dd")))
                                        parkBonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Workday:
                                    if (now.DayOfWeek != DayOfWeek.Saturday && now.DayOfWeek != DayOfWeek.Sunday)
                                        parkBonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Weekend:
                                    if (now.DayOfWeek == DayOfWeek.Saturday || now.DayOfWeek == DayOfWeek.Sunday)
                                        parkBonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.AllTime:
                                    parkBonusRulesList.Add(item);
                                    break;
                            }
                        }
                        if (parkBonusRulesList.Count > 0)
                        {
                            //当前时间段对应的积分规则
                            parkBonusRules = parkBonusRulesList.Find(x => x.BonusConvertTimeType == parkBonusRulesList.Min(y => y.BonusConvertTimeType));

                            if (parkBonusRules.BonusLimitType == 0 || config.LimitRightsNum > 0)
                            {
                                var dZDiscountUseInfos = await dzDiscountUseInfoRepo.XtdUsedRecord(request.MallID, request.ParkID, order.PlateNo ?? order.Barcode, now);
                                var usedNumberDaily = dZDiscountUseInfos.Where(n => n.OrderID != request.OrderId).GroupBy(m => m.OrderID).Count();
                                if (parkBonusRules.BonusLimitType == 0 && usedNumberDaily > parkBonusRules.Number || config.LimitRightsNum > 0 && usedNumberDaily > config.LimitRightsNum)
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
                            result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                            result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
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
                            RefID = order.OrderTradeNo + Suffix,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }
                        await dzDiscountUseInfoRepo.InsertAsync(new DZDiscountUseInfo()
                        {
                            MallID = request.MallID,
                            ParkID = request.ParkID,
                            OrderID = request.OrderId,
                            UID = request.UID,
                            Mobile = request.Mobile,
                            PlateNo = order.PlateNo ?? order.Barcode,
                            Type = 2,
                            Identify = IdentifyStr,
                            Minutes = minutes, // 记录时转为分钟
                            Amount = (int)amount,
                            RightsName = rightID,// 积分
                            OrderRecord = request.OrderRecord,
                            CreateTime = DateTime.Now,
                            CreateDate = DateTime.Now.Date.ToString("yyyy-MM-dd")
                        });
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
                //await WriteLog(result, order);
            }
            return result;
        }

        /// <summary>
        /// 回滚积分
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
                        RefID = order.OrderTradeNo + Suffix,
                        RollBackRefID = string.Concat("rf_", request.OrderId) + Suffix,
                    });
                    if (bonusRes.Code == 1)
                    {
                        await dzDiscountUseInfoRepo.DeleteManyAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.ParkID == request.ParkID &&
                                                                        x.OrderRecord == request.OrderRecord && x.OrderID == request.OrderId &&
                                                                        x.RightsName == rightModel.RightsID && x.Identify == IdentifyStr);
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
                //await WriteLog(result, order);
            }
            return result;
        }

        /// <summary>
        /// 武商会员查询接口
        /// </summary>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, GetStandardRightsResponse>> CanUsePlateNo(string plateNo, long mallID, string refID, string mobile)
        {
            bool resB = false;
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.IsShow = true;  //默认true

            #region 武商会员查询接口

            try
            {
                var queryType = !string.IsNullOrWhiteSpace(refID) ? MVip.Code.Enum.QueryType.CardNo : MVip.Code.Enum.QueryType.Mobile;
                var getMemberInfoRes = MallCardOutSideHelper.QueryUser(new QueryMemberParam()
                {
                    QueryType = queryType,
                    QueryMode = new QueryMode()
                    {
                        Mobile = mobile,
                        CardNo = refID
                    },
                    MallID = mallID
                });
                if (getMemberInfoRes.Code == 1)
                {
                    var dataRes = getMemberInfoRes.Data;
                    var carno = dataRes.CarNo;
                    resB = carno == plateNo;
                }
                else
                {
                    result.Message = !string.IsNullOrWhiteSpace(getMemberInfoRes.Message) ? getMemberInfoRes.Message : "未发现会员车牌";
                }
            }
            catch (Exception ex)
            {
                resB = false;
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"{ex.Message}";
            }

            #endregion

            return new Tuple<bool, GetStandardRightsResponse>(resB, result);
        }
    }
}

