using Mc.Mall.Code;
using Mc.Park.Enum;
using Mc.Park.Discount.Service;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.WebApi.StandardService
{
    /// <summary>
    /// 车场随机立减规则
    /// </summary>
    [ParameterCheck(false)]
    public class ReductionFactory : BasicParkService, IFactoryService
    {
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetReduction(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //1.获取UUID
            string UUID = string.Empty;
            string PlateNo = string.Empty;
            string Barcode = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    Barcode = (string)extend["Barcode"];
                    UUID = (string)extend["UUID"];
                }
                catch (Exception ex) { }
            }

            // 2.检查配置信息
            if (string.IsNullOrEmpty(UUID) && request.UID == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"可享用户类型不符{UUID},{request.UID}");
                return result;
            }
            //获取后台配置
            var memberSet = await randomReductionRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Status.Normal);
            if (memberSet != null && !string.IsNullOrWhiteSpace(memberSet.DiscountName))
            {
                result.Data.RuleName = memberSet.DiscountName;
            }

            Tuple<string, int> logItem = new Tuple<string, int>("", 0);
            // 3.获取业务发放
            logItem = await GetAmountByOther(request.MallID, request.UID, UUID);
            if(logItem != null && !string.IsNullOrWhiteSpace(logItem.Item1) && logItem.Item2 > 0)
            {
                result.Data.ShowType = 0;
                result.Data.IsShow = !string.IsNullOrWhiteSpace(logItem.Item1);//展示
                result.Data.Status = true;
                result.Data.RightsList.Add(new RightsModel()
                {
                    OrderRecord = request.OrderRecord,
                    RightsID = logItem.Item1,
                    RightsType = 0,
                    Amount = logItem.Item2,
                    RightsName = $"您此次随机立减{(logItem.Item2 / 100.0m).ToString("0.##")}元",
                    Minutes = 0
                });
                result.Data.IsIntellegent = memberSet == null ? true : memberSet.IsIntellegent;
                result.Data.IntellegentType = 1;
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    canExceed = false
                });
            }

            // 4.获取车场配置随机立减
            if (memberSet == null)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format("后台没有配置规则");
                return result;
            }

            // 检查配置信息
            if (memberSet.UseType == 1 && request.UID == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"可享用户类型不符{UUID},{request.UID}");
                return result;
            }

            // 判断是否在时间周期内
            var validDateRes = await ValidateDate(memberSet);
            if (validDateRes.Code != 1)
            {
                result.Code = (int)validDateRes.Code;
                result.Message = validDateRes.Message;
                return result;
            }

            // 判断每人每天限制或活动期间限制
            var validRes = await Validate(memberSet, request.MallID, request.UID, UUID);
            if (validRes.Code != 1)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = validRes.Message;
                result.Data.RightsList.Add(new RightsModel());
                result.Code = (int)validRes.Code;
                result.Message = validRes.Message;
                return result;
            }

            // 随机获取立减
            logItem = await GetAmount(memberSet, request.UID, UUID, PlateNo, Barcode);

            result.Data.ShowType = 0;
            result.Data.IsShow = !string.IsNullOrWhiteSpace(logItem.Item1);//展示
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = logItem.Item1;
            m.RightsType = 0;
            m.Amount = logItem.Item2;
            m.RightsName = $"您此次随机立减{(logItem.Item2 / 100.0m).ToString("0.##")}元";
            m.Minutes = 0;
            result.Data.RightsList.Add(m);
            result.Data.IsIntellegent = memberSet.IsIntellegent;
            result.Data.IntellegentType = 1;
            var temp = new
            {
                canExceed = false
            };
            result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);

            return result;
        }


        /// <summary>
        /// 新版核销商场补贴 add by wulefu 2018-07-17
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> DeductReduction(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                //取订单
                order = await orderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetValue();
                    result.Message = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetDesc();
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = 0;
                if (!string.IsNullOrWhiteSpace(rightID))
                {
                    // 获取立减项
                    var logItem = await randomReductionUseInfoRepo.GetAsync(x => x.ID == rightID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null)
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    if (logItem.Amount < (decimal)amount)
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    if (logItem.isByOther)
                    {
                        if (await ValidateOtherItem(logItem))
                        {
                            // 更新一下使用时间
                            await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
                                x => x.Set(m => m.UseTime, DateTime.Now)
                                .Set(m => m.Status, Status.Freezed)
                                .Set(m => m.OrderTradeNo, order.OrderTradeNo));
                            // 统计表，待确认是否需要在此处进行操作
                            await AddOrUpdateAllowanceData(logItem.MallID, logItem.ID, logItem.Amount, DateTime.Now);
                            result.Data = new DeductRightsModel();
                            result.Data.DeductStates = 1;
                            result.Data.IsSuc = true;
                            result.Data.RightsID = rightID;
                            #region 核销的金额数据保存6分钟
                            // 可以从这个缓存中获取上次的随机金额做为第一备选
                            try
                            {
                                var PKey = order.Barcode;
                                if (!string.IsNullOrWhiteSpace(order.PlateNo))
                                {
                                    var endIndex = Math.Min(6, order.PlateNo.Length - 1);
                                    PKey = order.PlateNo.Substring(1, endIndex);
                                }
                                string cacheKey = $"{logItem.MallID}_{(logItem.UID > 0 ? logItem.UID.ToString() : logItem.UUID)}_{PKey}_Reduction";
                                var cacheObj = new CacheEntity.ParkDiscount_CE(logItem.MallID, cacheKey, 6 * 60, logItem.Amount, logItem.RandomItemID, !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode);
                                await Cache.ParkDiscountCache.Instance.SetAsync(cacheObj);
                            }
                            catch (Exception ex)
                            {
                              
                            }
                            #endregion

                            return result;
                        }
                    }
                    else
                    {
                        //1、获取后台配置
                        var memberSet = await randomReductionRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Status.Normal);
                        if (memberSet == null)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format("后台没有配置规则");
                            return result;
                        }
                        // 检查配置信息
                        if (memberSet.UseType == 1 && request.UID == 0)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format($"可享用户类型不符,{request.UID}");
                            return result;
                        }
                        // 判断是否在时间周期内
                        var validDateRes = await ValidateDate(memberSet);
                        if (validDateRes.Code != 1)
                        {
                            result.Code = (int)validDateRes.Code;
                            result.Message = validDateRes.Message;
                            return result;
                        }

                        // 判断每日首笔或每会员首笔
                        var validRes = await Validate(memberSet, request.MallID, order.UID, order.UUID);
                        if (validRes.Code != 1)
                        {
                            result.Code = (int)CodeEnum.Fail;
                            result.Message = validDateRes.Message;
                            return result;
                        }

                        // 更新一下预算值
                        var rTemp = await randomItemRepo.OperateRandomItem(logItem.RandomItemID, logItem.Amount);
                        if (!rTemp)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = $"预算不足";
                            return result;
                        }

                        // 更新一下使用时间
                        await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
                            x => x.Set(m => m.UseTime, DateTime.Now)
                            .Set(m => m.Status, Status.Freezed)
                            .Set(m => m.OrderTradeNo, order.OrderTradeNo));
                        // 统计表
                        await AddOrUpdateAllowanceData(logItem.MallID, logItem.ID, logItem.Amount, DateTime.Now);
                        result.Data = new DeductRightsModel();
                        result.Data.DeductStates = 1;
                        result.Data.IsSuc = true;
                        result.Data.RightsID = rightID;
                        #region 核销的金额数据保存6分钟
                        // 可以从这个缓存中获取上次的随机金额做为第一备选
                        try
                        {
                            var PKey = order.Barcode;
                            if (!string.IsNullOrWhiteSpace(order.PlateNo))
                            {
                                var endIndex = Math.Min(6, order.PlateNo.Length - 1);
                                PKey = order.PlateNo.Substring(1, endIndex);
                            }
                            string cacheKey = $"{logItem.MallID}_{(logItem.UID > 0 ? logItem.UID.ToString() : logItem.UUID)}_{PKey}_Reduction";
                            var cacheObj = new CacheEntity.ParkDiscount_CE(logItem.MallID, cacheKey, 6 * 60, logItem.Amount, logItem.RandomItemID, !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode);
                            await Cache.ParkDiscountCache.Instance.SetAsync(cacheObj);
                        }
                        catch (Exception ex)
                        {

                        }
                        #endregion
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
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
        /// <summary>
        /// 新版回滚商场补贴 add by wulefu 2018-07-18
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackReduction(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrder order = null;
            try
            {
                order = await orderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID))
                {
                    var logItem = await randomReductionUseInfoRepo.GetAsync(x => x.ID == rightModel.RightsID && x.Status == Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null)
                    {
                        return result;
                    }
                    if (!logItem.isByOther)
                    {
                        // 预算回滚
                        await randomItemRepo.OperateRandomItem(logItem.RandomItemID, logItem.Amount, false);
                    }
                    // 统计记录回滚
                    await AddOrUpdateAllowanceData(logItem.MallID, logItem.ID, -logItem.Amount, DateTime.Now);
                    // 使用记录清空
                    await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
                        x => x.Set(m => m.UpdateTime, DateTime.Now)
                        .Set(m => m.Status, Status.Normal)
                        .Set(m => m.OrderTradeNo, ""));
                }
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }


        #region 辅助函数

        /// <summary>
        /// 验证周期
        /// </summary>
        /// <param name="memberSet"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel> ValidateDate(ParkRandomReduction memberSet)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            if (memberSet.DateValidityType == DateValidityType.Fixed)
            {
                if (DateTime.Now < memberSet.StartTime || DateTime.Now > memberSet.EndTime.Value.AddDays(1))
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在固定时间内");
                    return result;
                }
            }
            else if (memberSet.DateValidityType == DateValidityType.Regular)
            {
                ValidateDateRange validateDateRange = new ValidateDateRange();
                bool isHoliday = await validateDateRange.IsHolidayByCommon();
                if (!isHoliday && memberSet.ConvertTimeType == ConvertTimeType.Holiday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在节假日内");
                    return result;
                }

                if (isHoliday && memberSet.ConvertTimeType == ConvertTimeType.Workday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在工作日内");
                    return result;
                }
                if (!validateDateRange.ValidWeekDay(memberSet.Days) && memberSet.ConvertTimeType == ConvertTimeType.WeekDays)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在指定星期内");
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 验证限制次数
        /// </summary>
        /// <param name="memberConfig"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="uid"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel<long>> Validate(ParkRandomReduction memberConfig, long mallID, long uid, string UUID)
        {
            DiscountService.ContractModel.ResponseModel<long> result = new DiscountService.ContractModel.ResponseModel<long> { Code = 1 };
            if (memberConfig.LimitType == 1 && memberConfig.DailyPersonLimit > 0)
            {
                DateTime now = DateTime.Now;
                DateTime today = new DateTime(now.Year, now.Month, now.Day);
                // 每人每天限制
                var count = await randomReductionUseInfoRepo.GetUseNumber(mallID, uid, UUID, today);
                if (count >= memberConfig.DailyPersonLimit)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "您今天已经享受过优惠了";
                    return result;
                }
            }
            else if (memberConfig.DateValidityType == DateValidityType.Fixed && memberConfig.LimitType == 2 && memberConfig.PeriodLimit > 0)
            {
                // 活动期间限制
                var count = await randomReductionUseInfoRepo.GetUseNumber(mallID, uid, UUID, useResetTime: memberConfig.PeriodLimitResetTime);
                if (count >= memberConfig.PeriodLimit)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "您已经享受过优惠了";
                    return result;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取随机金额，并产生对应的记录
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task<Tuple<string, int>> GetAmount(ParkRandomReduction config, long UID, string UUID, string PlateNo, string Barcode)
        {
            int Amount = 0;
            string ID = string.Empty;
            bool flag = false;
            List<int> hasRandomItem = new List<int>();
            DateTime? createTime = null;
            if (config.DateValidityType == DateValidityType.Fixed)
            {
                createTime = config.PeriodLimitResetTime;
            }
            // 获取已存在的立减信息
            var logItem = await randomReductionUseInfoRepo.GetModel(config.MallID, UID, UUID, createTime: createTime);
            if (logItem != null)
            {
                var randomRuleItem = await randomItemRepo.GetAsync(x => x.ID == logItem.RandomItemID && x.Status == Status.Normal);
                if (randomRuleItem != null && randomRuleItem.LeftBudget >= logItem.Amount)
                {
                    Amount = logItem.Amount;
                    return new Tuple<string, int>(logItem.ID, Amount);
                }
                else
                {
                    // 对已有超过预算的立减项清除,并根据现有情况重新生成
                    await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
                        x => x.Set(m => m.UpdateTime, DateTime.Now)
                        .Set(m => m.Status, Status.Deleted));
                }
            }

            #region 检查缓存是否存在最近记录
            // 如果发生车场通知失败，核销成功的权益处于回滚中，如果在满足条件的基础上为其生成同样金额的权益
            try
            {
                var PKey = Barcode;
                if (!string.IsNullOrWhiteSpace(PlateNo))
                {
                    var endIndex = Math.Min(6, PlateNo.Length - 1);
                    PKey = PlateNo.Substring(1, endIndex);
                }
                string cacheKey = $"{config.MallID}_{(UID > 0 ? UID.ToString() : UUID)}_{PKey}_Reduction";
                var cacheObj = Cache.ParkDiscountCache.Instance.Get(cacheKey);
                if (cacheObj != null && !string.IsNullOrWhiteSpace(cacheObj.BusiID) && cacheObj.BusiName == PlateNo)
                {
                    var item = await randomItemRepo.GetAsync(x => x.ID == cacheObj.BusiID);
                    var tempResult = await GetItemByCache(item, UID, UUID, config, cacheObj.Amount);
                    if (tempResult.Item1)
                    {
                        ID = tempResult.Item2.Item1;
                        Amount = tempResult.Item2.Item2;
                        return new Tuple<string, int>(ID, Amount);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            //获取随机立减规则
            var randomItemList = await randomItemRepo.GetRandomItemList(config.MallID);
            if (randomItemList?.Count > 0)
            {
                var count = randomItemList.Count;
                do
                {
                    var randomItem = GetRandomItem(count);
                    if (!hasRandomItem.Contains(randomItem))
                    {
                        var item = randomItemList[randomItem];
                        hasRandomItem.Add(randomItem);
                        var tempResult = await GetItem(item, UID, UUID, config);
                        if (tempResult.Item1)
                        {
                            ID = tempResult.Item2.Item1;
                            Amount = tempResult.Item2.Item2;
                        }
                        flag = tempResult.Item1 || (hasRandomItem.Count == count);
                    }
                } while (!flag);
            }

            return new Tuple<string, int>(ID, Amount);
        }

        /// <summary>
        /// 判断传入值是否满足随机区间条件，满足返回
        /// </summary>
        /// <param name="item"></param>
        /// <param name="UID"></param>
        /// <param name="UUID"></param>
        /// <param name="config"></param>
        /// <param name="needAmount"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, Tuple<string, int>>> GetItemByCache(RandomItem item, long UID, string UUID, ParkRandomReduction config, int needAmount)
        {
            var leftAmount = item.LeftBudget;
            if (leftAmount < item.BugdegMin || needAmount > leftAmount || needAmount == 0)
            {
                return new Tuple<bool, Tuple<string, int>>(false, new Tuple<string, int>("", 0));
            }
            // 预算减免，查询的时候只判断预算是否够用，不需要占用预算，等到核销的时候减去预算
            var rTemp = await randomItemRepo.GetRandomItem(item.ID, needAmount);
            if (rTemp)
            {
                // 记录表
                var itemLog = await randomReductionUseInfoRepo.AddModel(new RandomReductionUseInfo()
                {
                    RandomItemID = item.ID,
                    Amount = needAmount,
                    MallID = item.MallID,
                    Status = Status.Normal,
                    CreateTime = DateTime.Now,
                    UID = UID,
                    UUID = UUID,
                    isByOther = false
                });
                return new Tuple<bool, Tuple<string, int>>(true, new Tuple<string, int>(itemLog.ID, needAmount));
            }
            return new Tuple<bool, Tuple<string, int>>(false, new Tuple<string, int>("", 0));
        }

        private async Task<Tuple<bool, Tuple<string, int>>> GetItem(RandomItem item, long UID, string UUID, ParkRandomReduction config)
        {
            //var mallAllowanceData = await randomItemBudgetDataRepo.GetAsync(x => x.MallID == item.MallID && x.RandomItemID == item.ID && x.Status == MallcooPark.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            //var leftAmount = item.Budget - mallAllowanceData.Amount;
            var leftAmount = item.LeftBudget;
            if (leftAmount < item.BugdegMin)
            {
                return new Tuple<bool, Tuple<string, int>>(false, new Tuple<string, int>("", 0));
            }
            leftAmount = leftAmount > item.BugdegMax ? item.BugdegMax : leftAmount;
            Random random = new Random(Guid.NewGuid().GetHashCode());
            // 需要获取一个大于等于最小单位，小于等于最大值的随机数
            var minValue = item.BugdegMin > 0 ? item.BugdegMin : 1;
            var rAmount = random.Next(minValue, leftAmount + 1);
            // 预算减免，查询的时候只判断预算是否够用，不需要占用预算，等到核销的时候减去预算
            var rTemp = await randomItemRepo.GetRandomItem(item.ID, rAmount);
            if (rTemp)
            {
                // 记录表
                var itemLog = await randomReductionUseInfoRepo.AddModel(new RandomReductionUseInfo()
                {
                    RandomItemID = item.ID,
                    Amount = rAmount,
                    MallID = item.MallID,
                    Status = Status.Normal,
                    CreateTime = DateTime.Now,
                    UID = UID,
                    UUID = UUID,
                    isByOther = false
                });
                return new Tuple<bool, Tuple<string, int>>(true, new Tuple<string, int>(itemLog.ID, rAmount));
            }
            return new Tuple<bool, Tuple<string, int>>(false, new Tuple<string, int>("", 0));
        }

        private int GetRandomItem(int max)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            var rI = random.Next(0, max);
            return rI;
        }

        /// <summary>
        /// 统计值添加
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <param name="amount"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        private async Task AddOrUpdateAllowanceData(long mallID, string ID, int amount, DateTime date)
        {
            var mallAllowanceData = await randomItemBudgetDataRepo.GetAsync(x => x.MallID == mallID && x.RandomItemID == ID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (mallAllowanceData == null)
            {
                mallAllowanceData = new RandomItemBudgetData { MallID = mallID, RandomItemID = ID, Amount = amount > 0 ? amount : 0 };
                // 后台重置预算，在使用的时候产生预算值，防止第一单回滚，创建时候提前3秒
                mallAllowanceData.CreateTime = DateTime.Now.AddSeconds(-3);
                await randomItemBudgetDataRepo.InsertAsync(mallAllowanceData, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                if (amount > 0 || date >= mallAllowanceData.CreateTime)
                {
                    await randomItemBudgetDataRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.RandomItemID == ID && x.Status == Status.Normal, x => x
                  .Inc(u => u.Amount, amount)
                  .Set(u => u.UpdateTime, DateTime.Now));
                }
            }
        }


        /// <summary>
        /// 获取随机金额，并产生对应的记录
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task<Tuple<string, int>> GetAmountByOther(long MallID, long UID, string UUID)
        {
            int Amount = 0;
            string ID = string.Empty;
            RandomReductionUseInfo logItem = null;
            // 获取已存在的立减信息
            var logItemList = await randomReductionUseInfoRepo.GetModelListByOther(MallID, UID, UUID);
            if (logItemList?.Count > 0)
            {
                for(var i = 0; i < logItemList.Count; i++)
                {
                    var item = logItemList[i];
                    if (await ValidateOtherItem(item))
                    {
                        logItem = item;
                        break;
                    }
                    else
                    {
                        // 业务发放的已经无用，此处进行作废
                        await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, 
                            x => x.Set(m => m.Status, Status.Deleted)
                            .Set(m => m.UpdateTime, DateTime.Now));
                    }
                }
            }
            if (logItem != null)
            {
                Amount = logItem.Amount;
                ID = logItem.ID;
            }
            return new Tuple<string, int>(ID, Amount);
        }

        /// <summary>
        /// 验证其他业务发放
        /// </summary>
        /// <param name="logItem"></param>
        /// <returns></returns>
        public async Task<bool> ValidateOtherItem(RandomReductionUseInfo logItem)
        {
            bool flag = false;
            try
            {
                if (logItem.DateValidityType == DateValidityType.Fixed)
                {
                    if (DateTime.Now < logItem.OtherStartTime.Value || DateTime.Now > logItem.OtherEndTime.Value.AddDays(1))
                    {
                        return flag;
                    }
                }
                else if (logItem.DateValidityType == DateValidityType.Regular)
                {
                    ValidateDateRange validateDateRange = new ValidateDateRange();
                    bool isHoliday = await validateDateRange.IsHolidayByCommon();
                    if (!isHoliday && logItem.ConvertTimeType == ConvertTimeType.Holiday)
                    {
                        return flag;
                    }

                    if (isHoliday && logItem.ConvertTimeType == ConvertTimeType.Workday)
                    {
                        return flag;
                    }
                    if (!validateDateRange.ValidWeekDay(logItem.Days) && logItem.ConvertTimeType == ConvertTimeType.WeekDays)
                    {
                        return flag;
                    }
                }
                flag = true;
            }
            catch (Exception)
            {

            }
            return flag;
        }

        #endregion

        public ReductionFactory() { }

        public ReductionFactory(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return GetReduction(request);
        }

        public Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return DeductReduction(request);
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return RollbackReduction(request);
        }
    }
}
