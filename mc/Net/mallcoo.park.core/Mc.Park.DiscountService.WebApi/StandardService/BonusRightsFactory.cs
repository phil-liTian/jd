using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Discount.Service;
using Mc.Park.Discount.Service.Util;

namespace Mc.Park.DiscountService.WebApi.StandardService
{
    [ParameterCheck]
    public class BonusRightsFactory : BasicParkService, IFactoryService
    {
        /// <summary>
        /// 积分订单后缀
        /// </summary>
        private string suffix = "1";

        public async Task<GetStandardRightsResponse> GetMemberBonusRights(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
          
            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID && x.MallID == request.MallID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            if (park.IsBonusBindNeed)
            {
                string PlateNo = string.Empty;
                if (!string.IsNullOrEmpty(request.ExtendFields))
                {
                    var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                    try
                    {
                        PlateNo = (string)extend["PlateNo"];
                    }
                    catch (Exception ex) { }
                }

                if (!(await CanUseBindCar(park.IsBonusBindNeed, request.MallID, request.UID, PlateNo)))
                {
                    result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                    result.Data.ListTips = !string.IsNullOrWhiteSpace(park.BonusBindNeedDesc) ? park.BonusBindNeedDesc : "绑定车牌才能享受优惠";
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
            }
            //0|积分抵扣金额  1|积分抵扣时长
            int deductionType = 0;
            //需要的积分
            double needBonus = 0;
            //key:积分 value:金额/时长
            Dictionary<string, double> dic = new Dictionary<string, double>();
            ParkBonusRules parkBonusRules = null;
            int usedNumberDaily = 0;//每日积分使用次数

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

            if ((!string.IsNullOrEmpty(request.RefID) || !string.IsNullOrEmpty(request.CardNo)) && request.Bonus > 0 && request.NeedPayAmount > 0)
            {
                double needPayAmount = request.NeedPayAmount;
                double parkingMinutes = request.ParkingMinutes;

                DateTime now = DateTime.Now;
                //当前积分规则列表
                List<ParkBonusRules> parkBonusRulesList = new List<ParkBonusRules>();
                List<double> bonusConvertTime = new List<double>();

                // 获取当前时间是否节假日
                bool isHoliday = false;
                if (park.ParkBonusRulesList.Exists(x => x.BonusRulesStatus == Status.Normal && (x.BonusConvertTimeType == Enum.BonusConvertTimeType.Holiday || x.BonusConvertTimeType == Enum.BonusConvertTimeType.Workday)))
                {
                    ValidateDateRange validateDateRange = new ValidateDateRange();
                    isHoliday = await validateDateRange.IsHolidayByCommon();
                }

                //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                foreach (ParkBonusRules item in park.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                {
                    switch (item.BonusConvertTimeType)
                    {
                        case Enum.BonusConvertTimeType.PlanTime:
                            if (now >= item.PlanStartTime && now <= item.PlanEndTime)
                                parkBonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Holiday:
                            if (isHoliday)
                                parkBonusRulesList.Add(item);
                            break;
                        case Enum.BonusConvertTimeType.Workday:
                            if (!isHoliday)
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

                    if (parkBonusRules.BonusLimitType == 0)
                    {
                        usedNumberDaily = await parkBonusLogRepo.GetBonusNumber(request.MallID, request.ParkID, request.UID, now);
                    }
                    //积分使用次数限制
                    if (parkBonusRules.BonusLimitType == 1
                         || (parkBonusRules.BonusLimitType == 0 && usedNumberDaily < parkBonusRules.Number))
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
                else
                {
                    result.Data.IsShow = false;//不展示
                    result.Data.Status = false;
                    result.Data.ListTips = $"未配置有效积分规则";
                    return result;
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
                result.Data.ListTips = usedNumberDaily >= parkBonusRules?.Number ? "您已经享受过优惠了" : "您的积分不足";
            }
            //支持0元限制
            result.Data.IsZeroLimit = park.BonusZeroLimit;
            result.Data.IsIntellegent = park.BonusIsIntellegent;
            // 积分已排序，所以这里设置1，选择第一个
            result.Data.IntellegentType = 2;
            return result;
        }

        /// <summary>
        /// 核销积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> DeductBonusRights(DeductStandardRightsRequest request)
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
                string rightName = request.RightsName;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                    rightName = rightModel.RightsName;
                }
                // 检查优惠名称,名称不对，返回核销失败
                // 检测丽宝的标准优惠规则的积分名称
                if (request.MallID == 11192 && request.DiscountName.Trim() != rightName.Trim())
                {
                    WriteNLog($"核销失败|Name|{request.MallID}|{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = "核销失败|N";
                    return result;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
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
                        if (park.IsBonusBindNeed)
                        {
                            if (!(await CanUseBindCar(park.IsBonusBindNeed, request.MallID, request.UID, order.PlateNo)))
                            {
                                result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                                result.Message = "该车牌未绑定当前会员";
                                return result;
                            }
                        }

                        //当前积分规则列表
                        List<ParkBonusRules> parkBonusRulesList = new List<ParkBonusRules>();
                        List<double> bonusConvertTime = new List<double>();
                        DateTime now = DateTime.Now.AddMinutes(-7);
                        ParkBonusRules parkBonusRules = null;

                        // 获取当前时间是否节假日
                        bool isHoliday = false;
                        if (park.ParkBonusRulesList.Exists(x => x.BonusRulesStatus == Status.Normal && (x.BonusConvertTimeType == Enum.BonusConvertTimeType.Holiday || x.BonusConvertTimeType == Enum.BonusConvertTimeType.Workday)))
                        {
                            ValidateDateRange validateDateRange = new ValidateDateRange();
                            isHoliday = await validateDateRange.IsHolidayByCommon();
                        }

                        //根据时间选取积分规则  固定时段>法定节假日>工作日=周末>全部时段
                        foreach (ParkBonusRules item in park.ParkBonusRulesList.Where(x => x.BonusRulesStatus == Status.Normal).ToList())
                        {
                            switch (item.BonusConvertTimeType)
                            {
                                case Enum.BonusConvertTimeType.PlanTime:
                                    if (now >= item.PlanStartTime && now <= item.PlanEndTime)
                                        parkBonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Holiday:
                                    if (isHoliday)
                                        parkBonusRulesList.Add(item);
                                    break;
                                case Enum.BonusConvertTimeType.Workday:
                                    if (!isHoliday)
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
                            RefID = order.OrderTradeNo + suffix,
                            Other = "{\"CarNo\":\"" + order.PlateNo + "\"}",
                            IsAsynchronous = true,
                        });

                        if (bonusPostResponse.Code != 1)
                        {
                            result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }
                        parkBonusLogRepo.InsertAsync(new ParkBonusLog(order.MallID, order.ParkID, order.UID, order.OpenId, double.Parse(rightID)));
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
            if (result.Code == 1)
            {
                result.Data = new DeductRightsModel()
                {
                    RightsID = request.RightID,
                    RightsName = request.DiscountName
                };
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="res"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<string> WriteLog(DeductStandardRightsResponse res, ParkFeeOrder order)
        {
            string result = "";

            if (res.Code == 1)
            {
                string desc = string.Format("业务系统--->交易号为:{0}的订单积分核销成功", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }
            else
            {
                if (order == null) { order = new ParkFeeOrder(); }
                //核销失败时记录到订单中
                order.VerifyStatus = Enum.VerifyStatus.BounsVerifyFail;
                await parkFeeOrderRepo.UpdateOneAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                string desc = string.Format("业务系统--->交易号为:{0}的订单积分核销失败", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, res.Message));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            return result;
        }

        /// <summary>
        /// 回滚积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackBonusRights(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                //if(request.DeductStates == 2 || request.DeductStates == 0)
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
                //if (request.Bonus > 0)
                {
                    //if (order.PayChannel == 2 && order.PayChannel == 1)//edit by wulefu 2018-04-20
                    //{//免密支付回滚积分，也就是现在的万科和环球港积分回滚接口
                    //    var bonusRollback = await ClientUser.Service.StandardClient.APIClient.GetInstance.BonusRollbackAsync(new BonusRollbackRequest()
                    //    {
                    //        MallID = order.MallID,
                    //        UID = order.UID,
                    //        BonusAction = ClientUser.Enum.BonusAction.ParkFeeMianmi_Redu_Return,
                    //        TradeSerialNo = order.OrderTradeNo,
                    //    });
                    //    if (bonusRollback.Code == 1)
                    //    {
                    //        refundOrder.RefundedFlag.Add(Enum.DeductionType.Bonus.GetValue());
                    //        await AddRefundLog(order, refundOrder, "退款服务--->会员积分回滚成功");
                    //    }
                    //    else
                    //    {
                    //        code = 0;
                    //        logList.Add(string.Format("会员积分回滚失败，原因：{0}", bonusRollback.Message));
                    //        await AddRefundLog(order, refundOrder, string.Format("退款服务--->会员积分回滚失败，原因：{0}", bonusRollback.Message));
                    //    }
                    //}
                    //else
                    //{
                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        Bonus = double.Parse(rightModel.RightsID),
                        BonusAction = ClientUser.Enum.BonusAction.ParkFee_Redu,
                        Reason = "积分退还",
                        RefID = order.OrderTradeNo + suffix,
                        RollBackRefID = string.Concat("rf_", request.OrderId) + "_" + suffix,
                    });
                    if (bonusRes.Code == 1)
                    {
                        var startTime = DateTime.Now.Date;
                        var endTime = DateTime.Now.Date.AddDays(1);
                        parkBonusLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.Bonus == double.Parse(rightModel.RightsID) && u.CreateTime > startTime && u.CreateTime <= endTime);
                    }
                    //if (bonus.Code == 1)
                    //{
                    //    refundOrder.RefundedFlag.Add(Enum.DeductionType.Bonus.GetValue());
                    //    await AddRefundLog(order, refundOrder, "退款服务--->会员积分回滚成功");
                    //    await parkFeeOrderLogRepo.InsertAsync(new ParkFeeOrderLog(order, desc));
                    //    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, desc));
                    //}
                    //else
                    //{
                    //    code = 0;
                    //    logList.Add(string.Format("会员积分回滚失败，原因：{0}", bonus.Message));
                    //    await AddRefundLog(order, refundOrder, string.Format("退款服务--->会员积分回滚失败，原因：{0}", bonus.Message));
                    //}
                    //}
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

        public async Task<string> WriteLog(RollbackStandardRightsResponse res, ParkFeeOrder order)
        {
            string result = "";

            if (res.Code == 1)
            {
                string desc = string.Format("业务系统--->交易号为:{0}的订单积分回滚成功", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0}", desc));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }
            else
            {
                if (order == null) { order = new ParkFeeOrder(); }
                string desc = string.Format("业务系统--->交易号为:{0}的订单积分回滚失败", order.OrderTradeNo);
                ParkFeeOrderLog log = new ParkFeeOrderLog(order, string.Format("{0},原因：{1}", desc, res.Message));
                await parkFeeOrderLogRepo.InsertAsync(log);
            }

            return result;
        }

        public BonusRightsFactory() { }

        public BonusRightsFactory(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return GetMemberBonusRights(request);
        }

        public Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return DeductBonusRights(request);
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return RollbackBonusRights(request);
        }
    }
}
