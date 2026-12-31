using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Park.Enum;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 三里屯太古里 定制积分
    /// </summary>
    [ParameterCheck(false)]
    public class SltBonusDiscountService : BaseDiscountService, IDiscountService
    {
        private DZCommonRightSetRepo dzCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();

        public SltBonusDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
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

            //0|积分抵扣金额  1|积分抵扣时长
            int deductionType = 0;
            //需要的积分
            double needBonus = 0;
            //key:积分 value:金额/时长
            Dictionary<string, double> dic = new Dictionary<string, double>();
            ParkBonusRules parkBonusRules = null;
            int usedNumberDaily = 0;//每日积分使用次数
            bool bonusUpperLimit = false;//每日积分是否已达上限
            int usedTotalDaily = 0;//配置每日积分使用总和
            int dailySum = 0;//用户当日已使用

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
            var rightsSet = await dzCommonRightSetRepo.GetAsync(x => x.MallID == request.MallID);
            usedTotalDaily = rightsSet != null && rightsSet.SltConfigSet != null ? rightsSet.SltConfigSet.UsedTotalDaily : 0;

            if ((!string.IsNullOrEmpty(request.RefID) || !string.IsNullOrEmpty(request.CardNo)) && request.Bonus > 0 && request.NeedPayAmount > 0)
            {
                double needPayAmount = request.NeedPayAmount;
                double parkingMinutes = request.ParkingMinutes;

                DateTime now = DateTime.Now;
                //当前积分规则列表
                List<ParkBonusRules> parkBonusRulesList = new List<ParkBonusRules>();
                List<double> bonusConvertTime = new List<double>();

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
                    deductionType = parkBonusRules.DeductionType;

                    if (parkBonusRules.BonusLimitType == 0)
                    {
                        usedNumberDaily = await parkBonusLogRepo.GetBonusNumber(request.MallID, request.ParkID, request.UID, now);
                    }
                    //积分使用次数限制
                    if (parkBonusRules.BonusLimitType == 1
                         || (parkBonusRules.BonusLimitType == 0 && usedNumberDaily < parkBonusRules.Number))
                    {
                        dailySum = await dzDiscountUseInfoRepo.GetSltBonusSum(request.MallID, request.ParkID, request.UID, now.ToString("yyyy-MM-dd"));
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
                                if (usedTotalDaily > 0 && i + dailySum > usedTotalDaily)
                                {
                                    bonusUpperLimit = true;
                                    continue;
                                }
                                dic.Add(i.ToString("0.##"), Math.Round((i / (parkBonusRules.NewBonusConvertRules / parkBonusRules.NewBonusConvertUnit / (double)100.0)), 0, MidpointRounding.AwayFromZero));
                            }
                            //needBonus = 0;
                        }
                        //积分抵扣时长
                        else if (deductionType == 1)
                        {
                            //最多可用积分
                            //var mostBonus = Math.Floor(request.Bonus / parkBonusRules.NewBonusConvertRules);
                            //bonusConvertTime.Add(mostBonus);
                            needBonus = Math.Floor(request.Bonus / parkBonusRules.NewBonusConvertRules);
                            bonusConvertTime.Add(needBonus);
                            //最多可用时长
                            var mostTime = Math.Ceiling(parkingMinutes / (parkBonusRules.NewBonusConvertTimeUnit == 0 ? parkBonusRules.NewBonusConvertTime : parkBonusRules.NewBonusConvertTime * 60));
                            bonusConvertTime.Add(mostTime);
                            if (parkBonusRules.MaxBonbus > 0)
                                bonusConvertTime.Add(Math.Floor(parkBonusRules.MaxBonbus / parkBonusRules.NewBonusConvertRules));

                            for (int i = (int)bonusConvertTime.Min(); i > 0; i--)
                            {
                                if (usedTotalDaily > 0 && parkBonusRules.NewBonusConvertRules * i + dailySum > usedTotalDaily)
                                {
                                    bonusUpperLimit = true;
                                    continue;
                                }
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
            if (usedTotalDaily > 0)
            {
                //result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}每天最多可使用{rightsSet.SltConfigSet.UsedTotalDaily}积分兑换";
                result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}每天最高可兑换{rightsSet.SltConfigSet.UsedTotalDaily / 200}小时";
            }
            else if (parkBonusRules != null && parkBonusRules.MaxBonbus > 0)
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
                //if (usedTotalDaily > 0 && dailySum>=usedTotalDaily)
                //    result.Data.ListTips = "当日积分优惠已达上限";
                if (usedNumberDaily >= parkBonusRules?.Number)
                    result.Data.ListTips = "您已经享受过优惠了";
                else if (bonusUpperLimit)
                    result.Data.ListTips = "当日积分优惠已达上限";
                else //if (request.Bonus == 0 || needBonus == 0 || request.Bonus < needBonus)
                    result.Data.ListTips = "您的积分不足";
            }
            return result;
        }

        /// <summary>
        /// 核销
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
                            result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }
                        await parkBonusLogRepo.InsertAsync(new ParkBonusLog(order.MallID, order.ParkID, order.UID, order.OpenId, double.Parse(rightID)));

                        DZDiscountUseInfo dzDiscountUseInfo = new DZDiscountUseInfo();
                        dzDiscountUseInfo.MallID = order.MallID;
                        dzDiscountUseInfo.ParkID = order.ParkID;
                        dzDiscountUseInfo.OrderID = order.ID;
                        dzDiscountUseInfo.UID = order.UID;
                        dzDiscountUseInfo.OrderRecord = request.OrderRecord;
                        dzDiscountUseInfo.Identify = rightID;
                        dzDiscountUseInfo.Amount = (int)amount;
                        dzDiscountUseInfo.Minutes = minutes;
                        await dzDiscountUseInfoRepo.InsertAsync(dzDiscountUseInfo);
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
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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
                        var startTime = DateTime.Now.Date;
                        var endTime = DateTime.Now.Date.AddDays(1);
                        await parkBonusLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.Bonus == double.Parse(rightModel.RightsID) && u.CreateTime > startTime && u.CreateTime <= endTime);
                        await dzDiscountUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.CreateDate == DateTime.Now.ToString("yyyy-MM-dd") && u.Identify == rightModel.RightsID);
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
//2. 如果用户积分足够，支持选择超过当前停车时长的一档选项
//3. 支持配置每个用户：xx积分/日。即限制用户每日使用的积分数，用户每日使用积分数限制使得当前用户没有任何一档积分抵扣可选时c端提示：当日积分优惠已达上限