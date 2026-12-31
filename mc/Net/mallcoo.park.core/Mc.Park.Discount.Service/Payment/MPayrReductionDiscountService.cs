using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.MallcooPay.Entity;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using MongoDB.Driver;
using Mc.MallcooMall.Enum;
using Mc.MallcooPay.Enum;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 随机立减
    /// </summary>
    [ParameterCheck(false)]
    public class MPayrReductionDiscountService : MPayServiceBase, IDiscountService
    {
        public MPayrReductionDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 取优惠列表
        /// * 1、判断参数是否有问题
        /// * 2、判断适用商户、有效期类型（长期优惠、周期优惠）
        /// * 3、判断每天使用次数限制
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //1\判断参数是否有问题
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = 0;
                result.Message = "业务参数[ShopID,UUID]为空";
                return result;
            }

            //2\适用商户
            var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
            long shopID = 0;
            string UUID = string.Empty;
            try
            {
                shopID = (long)extend["ShopID"];
                UUID = (string)extend["UUID"];
            }
            catch (Exception ex) { }

            if (shopID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = string.Format("商户ID有误");
                return result;
            }

            // 检查配置信息
            if (string.IsNullOrEmpty(UUID) && request.UID == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"可享用户类型不符{UUID},{request.UID}");
                return result;
            }

            //获取后台配置
            var memberSet = await randomReductionRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
            if (memberSet == null)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format("后台没有配置规则");
                return result;
            }

            if (!string.IsNullOrWhiteSpace(memberSet.DiscountName))
            {
                result.Data.RuleName = memberSet.DiscountName;
            }

            // 检查配置信息
            if (memberSet.UseType == 1 && request.UID == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"可享用户类型不符{UUID},{request.UID}");
                return result;
            }


            if (!memberSet.ShopIds.Exists(x => x == shopID))
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format("不在可使用的商户内");
                return result;
            }

            //2\判断是否在时间周期内
            var validDateRes = await ValidateDate(memberSet);

            if (validDateRes.Code != 1)
            {
                result.Code = (int)validDateRes.Code;
                result.Message = validDateRes.Message;
                return result;
            }

            //3\判断每人每天限制或活动期间限制
            var validRes = await Validate(memberSet, request.MallID, shopID, request.UID, UUID);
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

            // 4、随机获取立减
            var logItem = await GetAmount(memberSet, shopID, request.UID, UUID);

            result.Data.ShowType = 0;
            result.Data.IsShow = !string.IsNullOrWhiteSpace(logItem.Item1);//展示
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = logItem.Item1;
            m.RightsType = 0;
            m.Amount = logItem.Item2.Item1;
            m.RightsName = $"您此次买单享随机立减{(logItem.Item2.Item1 / 100.0m).ToString("0.##")}元";
            m.Minutes = 0;
            //补差
            if (memberSet.EnableAllowance)
            {
                m.AllowanceAmount = m.Amount * memberSet.AllowanceRatio / 100;
                #region 检查补差开关是否调整
                if (logItem.Item2.Item2 == 0 && m.AllowanceAmount > 0)
                {
                    // 对补差数据进行处理
                    await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.Item1,
                        x => x.Set(y => y.UpdateTime, DateTime.Now)
                        .Set(y => y.AllowanceAmount, m.AllowanceAmount));
                }
                #endregion
            }
            result.Data.RightsList.Add(m);
            result.Data.IsIntellegent = false;
            result.Data.IntellegentType = 1;
            var temp = new
            {
                canExceed = false
            };
            result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);

            return result;
        }

        #region 辅助函数

        /// <summary>
        /// 验证周期
        /// </summary>
        /// <param name="memberSet"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel> ValidateDate(RandomReduction memberSet)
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
        private async Task<DiscountService.ContractModel.ResponseModel<long>> Validate(RandomReduction memberConfig, long mallID, long shopID, long uid, string UUID)
        {
            DiscountService.ContractModel.ResponseModel<long> result = new DiscountService.ContractModel.ResponseModel<long> { Code = 1 };
            if (memberConfig.UnLimit && memberConfig.DailyPersonLimit > 0)
            {
                DateTime now = DateTime.Now;
                DateTime today = new DateTime(now.Year, now.Month, now.Day);
                // 每人每天限制
                var count = await randomReductionUseInfoRepo.GetUseNumber(mallID, shopID, uid, UUID, today);
                if (count >= memberConfig.DailyPersonLimit)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "您今天已经享受过优惠了";
                    return result;
                }
            }
            else if (memberConfig.DateValidityType == DateValidityType.Fixed && memberConfig.UnLimit && memberConfig.PeriodLimit > 0)
            {
                // 活动期间限制
                var count = await randomReductionUseInfoRepo.GetUseNumber(mallID, shopID, uid, UUID, useResetTime: memberConfig.PeriodLimitResetTime);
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
        private async Task<Tuple<string, Tuple<int, int>>> GetAmount(RandomReduction config, long shopID, long UID, string UUID)
        {
            int Amount = 0;
            int AllowanceAmount = 0;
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
                var randomRuleItem = await randomItemRepo.GetAsync(x => x.ID == logItem.RandomItemID && x.Status == MallcooMall.Enum.Status.Normal);
                if (randomRuleItem != null && randomRuleItem.LeftBudget >= logItem.Amount)
                {
                    Amount = logItem.Amount;
                    return new Tuple<string, Tuple<int, int>>(logItem.ID, new Tuple<int, int>(Amount, logItem.AllowanceAmount));
                }
                else
                {
                    // 对已有超过预算的立减项清除,并根据现有情况重新生成
                    await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
                        x => x.Set(m => m.UpdateTime, DateTime.Now)
                        .Set(m => m.Status, Mc.MallcooMall.Enum.Status.Deleted));
                }
            }

            #region 检查缓存是否存在最近记录
            // 核销成功的权益处于回滚中，如果在满足条件的基础上为其生成同样金额的权益
            try
            {
                string cacheKey = $"{shopID}_{(UID > 0 ? UID.ToString() : UUID)}_MPayReduction";
                var cacheObj = Cache.ParkDiscountCache.Instance.Get(cacheKey);
                if (cacheObj != null && !string.IsNullOrWhiteSpace(cacheObj.BusiID) && cacheObj.BusiName == shopID.ToString())
                {
                    var item = await randomItemRepo.GetAsync(x => x.ID == cacheObj.BusiID);
                    var tempResult = await GetItemByCache(item, shopID, UID, UUID, config, cacheObj.Amount, cacheObj.AllowanceAmount);
                    if (tempResult.Item1)
                    {
                        ID = tempResult.Item2.Item1;
                        Amount = tempResult.Item2.Item2.Item1;
                        AllowanceAmount = tempResult.Item2.Item2.Item2;
                        return new Tuple<string, Tuple<int, int>>(ID, new Tuple<int, int>(Amount, AllowanceAmount));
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
                        var tempResult = await GetItem(item, shopID, UID, UUID, config);
                        if (tempResult.Item1)
                        {
                            ID = tempResult.Item2.Item1;
                            Amount = tempResult.Item2.Item2.Item1;
                            AllowanceAmount = tempResult.Item2.Item2.Item2;
                        }
                        flag = tempResult.Item1 || (hasRandomItem.Count == count);
                    }
                } while (!flag);
            }

            return new Tuple<string, Tuple<int, int>>(ID, new Tuple<int, int>(Amount, AllowanceAmount));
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
        private async Task<Tuple<bool, Tuple<string, Tuple<int, int>>>> GetItemByCache(RandomItem item, long shopID, long UID, string UUID, RandomReduction config, int needAmount, int allowanceAmount)
        {
            var leftAmount = item.LeftBudget;
            if (leftAmount < item.BugdegMin || needAmount > leftAmount || needAmount == 0)
            {
                return new Tuple<bool, Tuple<string, Tuple<int, int>>>(false, new Tuple<string, Tuple<int, int>>("", new Tuple<int, int>(0, 0)));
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
                    AllowanceAmount = allowanceAmount,
                    MallID = item.MallID,
                    ShopID = shopID,
                    Status = MallcooMall.Enum.Status.Normal,
                    CreateTime = DateTime.Now,
                    UID = UID,
                    UUID = UUID,
                });
                return new Tuple<bool, Tuple<string, Tuple<int, int>>>(true, new Tuple<string, Tuple<int, int>>(itemLog.ID, new Tuple<int, int>(needAmount, allowanceAmount)));
            }
            return new Tuple<bool, Tuple<string, Tuple<int, int>>>(false, new Tuple<string, Tuple<int, int>>("", new Tuple<int, int>(0, 0)));
        }

        private async Task<Tuple<bool, Tuple<string, Tuple<int, int>>>> GetItem(RandomItem item, long shopID, long UID, string UUID, RandomReduction config)
        {
            //var mallAllowanceData = await randomItemBudgetDataRepo.GetAsync(x => x.MallID == item.MallID && x.RandomItemID == item.ID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            //var leftAmount = item.Budget - mallAllowanceData.Amount;
            var leftAmount = item.LeftBudget;
            if (leftAmount < item.BugdegMin)
            {
                return new Tuple<bool, Tuple<string, Tuple<int, int>>>(false, new Tuple<string, Tuple<int, int>>("", new Tuple<int, int>(0, 0)));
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
                    AllowanceAmount = (config.EnableAllowance ? rAmount * config.AllowanceRatio / 100 : 0),
                    MallID = item.MallID,
                    ShopID = shopID,
                    Status = MallcooMall.Enum.Status.Normal,
                    CreateTime = DateTime.Now,
                    UID = UID,
                    UUID = UUID
                });
                return new Tuple<bool, Tuple<string, Tuple<int, int>>>(true, new Tuple<string, Tuple<int, int>>(itemLog.ID, new Tuple<int, int>(rAmount, itemLog.AllowanceAmount)));
            }
            return new Tuple<bool, Tuple<string, Tuple<int, int>>>(false, new Tuple<string, Tuple<int, int>>("", new Tuple<int, int>(0, 0)));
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
            var mallAllowanceData = await randomItemBudgetDataRepo.GetAsync(x => x.MallID == mallID && x.RandomItemID == ID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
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
                    await randomItemBudgetDataRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.RandomItemID == ID && x.Status == MallcooMall.Enum.Status.Normal, x => x
                  .Inc(u => u.Amount, amount)
                  .Set(u => u.UpdateTime, DateTime.Now));
                }
            }
        }


        public async Task<string> RefreshLogs(long mallID)
        {
            StringBuilder sbStr = new StringBuilder();
            var nowDate = DateTime.Now.AddDays(-1);
            var listNow = await randomReductionUseInfoRepo.GetListAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal && x.CreateTime >= nowDate, limit: 1000, skip: 0);
            if (listNow?.Count > 0)
            {
                sbStr.Append($"{listNow.Count};");
                var list = listNow.Where(x => x.Amount > x.AllowanceAmount).ToList();
                if (list?.Count > 0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        var model = list[i];
                        var AllowanceAmount = model.Amount;
                        await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == model.ID, x => x.Set(m => m.AllowanceAmount, AllowanceAmount));
                    }
                    sbStr.Append($"{list.Count};");
                }
            }
            return sbStr.ToString();
        }

        #endregion

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            PaymentOrder order = null;
            try
            {
                //1、获取后台配置
                var memberSet = await randomReductionRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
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

                //取订单
                order = await paymentOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetValue();
                    result.Message = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetDesc();
                    return result;
                }

                //2、适用商户
                long shopID = order.ShopID;
                if (!memberSet.ShopIds.Exists(x => x == shopID))
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("不在可使用的商户内");
                    return result;
                }
                //2\判断是否在时间周期内
                var validDateRes = await ValidateDate(memberSet);
                if (validDateRes.Code != 1)
                {
                    result.Code = (int)validDateRes.Code;
                    result.Message = validDateRes.Message;
                    return result;
                }

                //3\判断每日首笔或每会员首笔
                var validRes = await Validate(memberSet, request.MallID, shopID, order.UID, order.UUID);
                if (validRes.Code != 1)
                {
                    result.Code = (int)CodeEnum.Fail;
                    result.Message = validDateRes.Message;
                    return result;
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                int AllowanceAmount = request.AllowanceAmount;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    if (rightID != rightModel.RightsID || rightModel.Amount != request.Amount || rightModel.AllowanceAmount != request.AllowanceAmount)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                    AllowanceAmount = rightModel.AllowanceAmount;
                }
                if (!string.IsNullOrWhiteSpace(rightID))
                {
                    var logItem = await randomReductionUseInfoRepo.GetAsync(x => x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null || logItem.Amount < (decimal)amount)
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    //补差上限
                    if (memberSet.EnableAllowance)
                    {
                        if (logItem.AllowanceAmount < AllowanceAmount)
                        {
                            result.Code = (int)CodeEnum.Fail;
                            result.Message = CodeEnum.ParamsError.GetDesc();
                            return result;
                        }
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
                        .Set(m => m.Status, MallcooMall.Enum.Status.Freezed)
                        .Set(m => m.OrderTradeNo, order.OrderTradeNo));
                    // 统计表
                    await AddOrUpdateAllowanceData(logItem.MallID, logItem.ID, logItem.Amount, DateTime.Now);
                    result.Data = new DeductRightsModel();
                    result.Data.DeductStates = 1;
                    result.Data.IsSuc = true;
                    result.Data.RightsID = rightID;

                    #region 核销的金额数据保存半小时
                    // 可以从这个缓存中获取上次的随机金额做为第一备选
                    try
                    {
                        string cacheKey = $"{logItem.ShopID}_{(logItem.UID > 0 ? logItem.UID.ToString() : logItem.UUID)}_MPayReduction";
                        var cacheObj = new CacheEntity.ParkDiscount_CE(logItem.MallID, cacheKey, 30 * 60
                            , logItem.Amount, logItem.RandomItemID, logItem.ShopID.ToString(), logItem.AllowanceAmount);
                        await Cache.ParkDiscountCache.Instance.SetAsync(cacheObj);
                    }
                    catch (Exception ex)
                    {

                    }
                    #endregion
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
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            PaymentOrder order = null;
            try
            {
                order = await paymentOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID))
                {
                    var logItem = await randomReductionUseInfoRepo.GetAsync(x => x.ID == rightModel.RightsID && x.Status == MallcooMall.Enum.Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null)
                    {
                        return result;
                    }
                    // 预算回滚
                    await randomItemRepo.OperateRandomItem(logItem.RandomItemID, logItem.Amount, false);
                    // 统计记录回滚
                    await AddOrUpdateAllowanceData(logItem.MallID, logItem.ID, -logItem.Amount, DateTime.Now);
                    // 使用记录清空
                    await randomReductionUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
                        x => x.Set(m => m.UpdateTime, DateTime.Now)
                        .Set(m => m.Status, MallcooMall.Enum.Status.Normal)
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

    }
}