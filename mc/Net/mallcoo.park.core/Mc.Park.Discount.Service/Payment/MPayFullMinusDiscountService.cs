using Mc.Mall.Code;
using Mc.MallcooMall.Enum;
using Mc.MallcooPay.Entity;
using Mc.MallcooPay.Enum;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    public class MPayFullMinusDiscountService : MPayServiceBase, IDiscountService
    {
        public MPayFullMinusDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 参会优惠部分金额进行满减
        /// 如果存在补差，补差在实际核销的时候进行严格验证
        /// 暂时没有业务分发【2021-12-01】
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

            FullMinusUseInfo hasDispatch = null;
            var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
            string UUID = string.Empty;
            long shopID = 0;
            try
            {
                UUID = (string)extend["UUID"];
                shopID = (long)extend["ShopID"];
            }
            catch (Exception ex) { }
            //1、检查参数
            var validateResquestRes = ValidateRequest(request, UUID, shopID);
            if (validateResquestRes.Item1 != 1)
            {
                result.Code = validateResquestRes.Item1;
                result.Message = validateResquestRes.Item2;
                return result;
            }
           
            //获取后台配置
            var backSet = await fullMinusRightSetRepo.GetModelByMallID(request.MallID);
            if (backSet == null)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format("后台没有配置规则");
                return result;
            }

            // 不能自动分发
            if (backSet.UseFrequency == 2)
            {
                //需要查可使用的, 是否要查看是否满足满减的金额？？？？
                var hasDispatchList = await fullMinusUseInfoRepo.GetListByMU(request.MallID, shopID, request.UID, 1);
                if (hasDispatchList != null && hasDispatchList?.Count > 0)
                {
                    var hasDispatchTemp = hasDispatchList.Where(x => x.FullAmount >= request.NeedPayAmount).OrderBy(x => x.FullAmount).ToList();
                    if (hasDispatchTemp?.Count > 0)
                    {
                        hasDispatch = hasDispatchTemp[0];
                        result.Data.IsShow = true;
                        RightsModel rm = new RightsModel();
                        rm.OrderRecord = request.OrderRecord;
                        rm.RightsID = hasDispatch.ID;
                        rm.ThresholdAmount = (int)hasDispatch.FullAmount;
                        rm.Amount = (int)hasDispatch.FreeAmount;
                        rm.Minutes = 0;
                        rm.AllowanceAmount = (int)hasDispatch.AllowanceAmount;
                        rm.RightsType = 0;
                        rm.RightsName = $"买单享受满{(hasDispatch.FullAmount / (double)100.0).ToString("0.##")}元，立减{(result.Data.RightsList[0].Amount / (double)100.0).ToString("0.##")}元";
                        result.Data.RightsList.Add(rm);
                        result.Code = 1;
                        result.Data.Status = true;
                        return result;
                    }
                }
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = $"不自动获得优惠资格";
                return result;
            }


            string RightID = string.Empty;
            // 需要检查是否有已存在优惠
            var hasNoUsedList = await fullMinusUseInfoRepo.GetListByMU(request.MallID, shopID, request.UID, 0);
            if (hasNoUsedList != null && hasNoUsedList?.Count > 0)
            {
                var hasDispatchTemp = hasNoUsedList.Where(x => x.NeedPayAmount == request.NeedPayAmount).OrderBy(x => x.FullAmount).ToList();
                if (hasDispatchTemp?.Count > 0)
                {
                    hasDispatch = hasDispatchTemp[0];
                    RightID = hasDispatch.ID;
                    // 检查满减金额是否发生变化，如果无变化直接返回。否则进行更新
                    // 如果生成的优惠长时间【暂时设置为10分钟】存在，应该需要进行一次更新操作
                    if (!((hasDispatch.NeedPayAmount != request.NeedPayAmount)
                        || hasDispatch.EffectiveTime <= DateTime.Now.AddMinutes(-10)))
                    {

                        result.Data.IsShow = true;
                        RightsModel rm = new RightsModel();
                        rm.OrderRecord = request.OrderRecord;
                        rm.RightsID = hasDispatch.ID;
                        rm.ThresholdAmount = (int)hasDispatch.FullAmount;
                        rm.Amount = (int)hasDispatch.FreeAmount;
                        rm.AllowanceAmount = (int)hasDispatch.AllowanceAmount;
                        rm.Minutes = 0;
                        rm.RightsType = 0;
                        result.Data.RightsList.Add(rm);
                        result.Code = 1;
                        result.Data.Status = true;
                        // return result;
                    }
                    else
                    {
                        hasDispatch = null;
                    }
                }
                else
                {
                    hasDispatch = hasNoUsedList[0];
                    RightID = hasDispatch.ID;
                    hasDispatch = null;
                }
            }

            string weekName = string.Empty;
            FullMinusDetail shopDiscountInfo = null;
            try
            {
                // 检查商户
                shopDiscountInfo = backSet.Details.Where(x => x.ShopIds.Contains(shopID)).FirstOrDefault();
                if (shopDiscountInfo == null)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = $"后台没有配置该商户({shopID})规则";
                    return result;
                }

                // 判断是否在时间周期内
                var validDateRes = await ValidateDate(backSet);
                if (validDateRes.Code != 1)
                {
                    result.Code = (int)validDateRes.Code;
                    result.Message = validDateRes.Message;
                    return result;
                }
                else if (backSet.DateValidityType == DateValidityType.Regular)
                {
                    weekName = validDateRes.Message;
                }
            }
            catch (Exception){
            }
            finally
            {
                if (hasDispatch != null && result.Code != 1)
                {
                    await fullMinusUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == hasDispatch.ID, x => x.Set(m => m.Status, Status.Deleted)
                    .Set(m => m.UpdateTime, DateTime.Now));
                }
                
                // 错误code，修复返回值
                if (result.Code != 1)
                {
                    result.Data = new RightsRuleModel();
                }
            }

            if (hasDispatch != null)
            {
                if (!string.IsNullOrWhiteSpace(weekName))
                {
                    result.Data.RightsList[0].RightsName = $"{weekName}买单享受满{(hasDispatch.FullAmount / (double)100.0).ToString("0.##")}元，立减{(result.Data.RightsList[0].Amount / (double)100.0).ToString("0.##")}元";
                }
                else if (shopDiscountInfo.DiscountType == ClassificationType.Unified)
                {
                    result.Data.RightsList[0].RightsName = $"买单享受满{(hasDispatch.FullAmount / (double)100.0).ToString("0.##")}元，立减{(result.Data.RightsList[0].Amount / (double)100.0).ToString("0.##")}元";
                }
                else if (shopDiscountInfo.DiscountType == ClassificationType.CardLevel)
                {
                    result.Data.RightsList[0].RightsName = $"{request.CardTitle}买单享受满{(hasDispatch.FullAmount / (double)100.0).ToString("0.##")}元，立减{(result.Data.RightsList[0].Amount / (double)100.0).ToString("0.##")}元";
                }
                result.Data.IsIntellegent = backSet.IsIntellegent;
                result.Data.IntellegentType = 1;
                return result;
            }

            result = await CheckAndAdd(backSet, shopDiscountInfo, request, shopID, UUID, RightID);
            if (result.Code == 1 && result.Data != null)
            {
                if(!string.IsNullOrWhiteSpace(weekName))
                {
                    result.Data.RightsList[0].RightsName = $"{weekName}买单享受满{(result.Data.RightsList[0].Minutes / (double)100.0).ToString("0.##")}元，立减{(result.Data.RightsList[0].Amount / (double)100.0).ToString("0.##")}元";
                }
                else if (shopDiscountInfo.DiscountType == ClassificationType.Unified)
                {
                    result.Data.RightsList[0].RightsName = $"买单享受满{(result.Data.RightsList[0].Minutes / (double)100.0).ToString("0.##")}元，立减{(result.Data.RightsList[0].Amount / (double)100.0).ToString("0.##")}元";
                }
                else if (shopDiscountInfo.DiscountType == ClassificationType.CardLevel)
                {
                    result.Data.RightsList[0].RightsName = $"{request.CardTitle}买单享受满{(result.Data.RightsList[0].Minutes / (double)100.0).ToString("0.##")}元，立减{(result.Data.RightsList[0].Amount / (double)100.0).ToString("0.##")}元";
                }
                // 恢复设置
                result.Data.RightsList[0].Minutes = 0;
                result.Data.IsIntellegent = backSet.IsIntellegent;
                result.Data.IntellegentType = 1;
            }

            return result;
        }

        #region
        /// <summary>
        /// 检查参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Tuple<int, string> ValidateRequest(GetStandardRightsRequest request, string uuid, long shopID)
        {
            if ((request.UID <= 0 && string.IsNullOrWhiteSpace(uuid)) || request.NeedPayAmount <= 0)
            {
                return new Tuple<int, string>(CodeEnum.ParamsError.GetValue(), CodeEnum.ParamsError.GetDesc());
            }
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                return new Tuple<int, string>(0, "业务参数[ShopID]为空");
            }

            // 适用商户
            if (shopID == 0)
            {
                return new Tuple<int, string>(0, "商户ID有误");
            }
            return new Tuple<int, string>(1, shopID.ToString());
        }

        private async Task<DiscountService.ContractModel.ResponseModel<Tuple<double, double>>> ValidateDetailInfo(FullMinusRightSet backSet, FullMinusDetail model, long CardTypeID, double needPay)
        {
            DiscountService.ContractModel.ResponseModel<Tuple<double, double>> res = new ResponseModel<Tuple<double, double>>();
            res.Data = new Tuple<double, double>(0, 0);
            Tuple<double, double> resInfo = new Tuple<double, double>(0, 0);
            List<CardFullMinusSet> discountInfoList = null;
            if (model.DiscountType == ClassificationType.Unified)
            {
                discountInfoList = model.DiscountItemParmAllList.Where(x => x.Score.HasValue && x.Price.HasValue && x.Score.Value <= needPay).OrderByDescending(x => x.Score).ToList();
            }
            else if (model.DiscountType == ClassificationType.CardLevel)
            {
                if (CardTypeID == 0)
                {
                    res.Code = 0;
                    res.Message = "会员卡等级无效";
                    return res;
                }
                discountInfoList = model.CardScoreSetList.Where(x => x.CardGradeID == CardTypeID && x.Score.HasValue && x.Price.HasValue && x.Score.Value <= needPay).OrderByDescending(x => x.Score).ToList();
            }

            if (discountInfoList?.Count > 0)
            {
                var discountInfo = discountInfoList[0];
                if (discountInfo != null)
                {
                    // 此处需要进行优惠预算处理
                    if (backSet.EnableDiscountBudget)
                    {
                        var validBudgetRes = await ValidateBudgetData(backSet.MallID, (int)discountInfo.Price.Value, backSet);
                        if (validBudgetRes.Code != 1)
                        {
                            res.Code = -110;
                            res.Message = validBudgetRes.Message;
                            return res;
                        }
                    }
                    // 此处需要进行预算处理
                    if (backSet.EnableAllowance && backSet.EnableAllowanceUpperLimit)
                    {
                        int AllowanceAmount = (int)discountInfo.Price.Value * model.AllowanceRatio.Value / 100;
                        var validAllowanceRes = await ValidateAllowanceData(backSet.MallID, AllowanceAmount, backSet);
                        if (validAllowanceRes.Code != 1)
                        {
                            res.Code = 0;
                            res.Message = "超过补差预算上限";
                            return res;
                        }
                    }
                    resInfo = new Tuple<double, double>(discountInfo.Score.Value, discountInfo.Price.Value);
                    res.Data = resInfo;
                    return res;
                }
            }
            res.Code = 0;
            res.Message = "没有可匹配配置信息";
            return res;
        }

        private async Task AddOrUpdateAllowanceData(long mallID, int amount, DateTime date)
        {
            var mallAllowanceData = await fullMinusDataRepo.GetAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (mallAllowanceData == null)
            {
                mallAllowanceData = new FullMinusData { MallID = mallID, Amount = amount > 0 ? amount : 0 };
                // 后台重置预算，在使用的时候产生预算值，防止第一单回滚，创建时候提前3秒
                mallAllowanceData.CreateTime = DateTime.Now.AddSeconds(-3);
                await fullMinusDataRepo.InsertAsync(mallAllowanceData, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                if (amount > 0 || date >= mallAllowanceData.CreateTime)
                {
                    await fullMinusDataRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, x => x
                  .Inc(u => u.Amount, amount)
                  .Set(u => u.UpdateTime, DateTime.Now));
                }

            }
        }

        private async Task<DiscountService.ContractModel.ResponseModel> ValidateAllowanceData(long mallID, int amount, FullMinusRightSet backSet)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel { Code = 1 };
            if (!backSet.EnableAllowanceUpperLimit)
                return result;
            var mallAllowanceData = await fullMinusDataRepo.GetAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            var allowanceData = mallAllowanceData == null || mallAllowanceData.Amount < 0 ? 0 : mallAllowanceData.Amount;
            if (allowanceData + amount > backSet.AllowanceUpperLimitAmount)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "超出补差预算上限";
                return result;
            }
            return result;
        }

        private async Task AddOrUpdateBudgetData(long mallID, int amount, DateTime date, int discountBudgetType)
        {
            var mallAllowanceData = await fullMinusBudgetDataRepo.GetAsync(x => x.MallID == mallID && x.DiscountBudgetType == discountBudgetType && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (mallAllowanceData == null)
            {
                mallAllowanceData = new FullMinusBudgetData { MallID = mallID, DiscountBudgetType = discountBudgetType, Amount = amount > 0 ? amount : 0 };
                // 后台重置预算，在使用的时候产生预算值，防止第一单回滚，创建时候提前3秒
                mallAllowanceData.CreateTime = DateTime.Now.AddSeconds(-3);
                await fullMinusBudgetDataRepo.InsertAsync(mallAllowanceData, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                if (amount > 0 || date >= mallAllowanceData.CreateTime)
                {
                    mallAllowanceData = await fullMinusBudgetDataRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.DiscountBudgetType == discountBudgetType && x.Status == MallcooMall.Enum.Status.Normal, x => x
                  .Inc(u => u.Amount, amount)
                  .Set(u => u.UpdateTime, DateTime.Now));
                }

            }
        }

        private async Task<DiscountService.ContractModel.ResponseModel> ValidateBudgetData(long mallID, int amount, FullMinusRightSet backSet)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel { Code = 1 };
            if (!backSet.EnableDiscountBudget)
                return result;
            var mallData = await fullMinusBudgetDataRepo.GetAsync(x => x.MallID == mallID && x.DiscountBudgetType == backSet.DiscountBudgetType && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            var allowanceData = mallData == null || mallData.Amount < 0 ? 0 : mallData.Amount;
            if (allowanceData + amount > backSet.DiscountBudgetAmount)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = (backSet.DiscountBudgetType == 1 ? "买单立减优惠额度已达上限" : "今日优惠份额已被领完");
                return result;
            }
            return result;
        }

        /// <summary>
        /// 验证周期
        /// </summary>
        /// <param name="memberSet"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel> ValidateDate(FullMinusRightSet backSet)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            if (backSet.DateValidityType == DateValidityType.Fixed)
            {
                if (DateTime.Now < backSet.StartTime || DateTime.Now > backSet.EndTime.Value.AddDays(1))
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在固定时间内");
                    return result;
                }
            }
            else if (backSet.DateValidityType == DateValidityType.Regular)
            {
                ValidateDateRange validateDateRange = new ValidateDateRange();
                bool isHoliday = await validateDateRange.IsHolidayByCommon();
                if (!isHoliday && backSet.ConvertTimeType == ConvertTimeType.Holiday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在节假日内");
                    return result;
                }

                if (isHoliday && backSet.ConvertTimeType == ConvertTimeType.Workday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在工作日内");
                    return result;
                }
                if (!validateDateRange.ValidWeekDay(backSet.Days) && backSet.ConvertTimeType == ConvertTimeType.WeekDays)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在指定星期内");
                    return result;
                }
                else
                {
                    result.Message = validateDateRange.GetWeekName();
                }
            }
            return result;
        }

        /// <summary>
        /// 验证频次
        /// </summary>
        /// <param name="backSet"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel<int>> ValidateUseFrequency(FullMinusRightSet backSet, long uid, string uuid)
        {
            DiscountService.ContractModel.ResponseModel<int> result = new ResponseModel<int>();
            if (backSet.UseFrequency == 1)
            {
                // 获取已使用记录，判断是否超过限制
                var count = await fullMinusUseInfoRepo.GetUseNumber(backSet.MallID, uid, uuid, DateTime.Now);
                if (count >= backSet.UsedTimesDailyLimit)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "您已享受过优惠了";
                    return result;
                }
            }
            else if (backSet.UseFrequency == 2)
            {
                // 获取自动发放记录

            }

            return result;
        }


        protected async Task<GetStandardRightsResponse> CheckAndAdd(FullMinusRightSet backSet, FullMinusDetail shopDiscountInfo, GetStandardRightsRequest request, long shopID, string UUID
            , string RightIDIn)
        {
            GetStandardRightsResponse res = new GetStandardRightsResponse();
            res.Data = new RightsRuleModel();
            res.Data.RuleName = request.DiscountName;
            res.Data.DiscountType = 0;
            
            string value =  request.MallID.ToString(); 
            string prefix = "MPAYFullMinus_CheckAndAdd_" + request.MallID.ToString();
            //if (Cache.QualificationDiscountCache.Instanche.LockTake(value, prefix, 1))
            if (LockTakeWait(prefix, value, 1))
            {
                try
                {
                    string RightsID = string.Empty;
                    if (backSet.UseFrequency == 1)
                    {
                        // 获取已使用记录，判断是否超过限制
                        var count = await fullMinusUseInfoRepo.GetUseNumber(backSet.MallID, request.UID, UUID, DateTime.Now);
                        if (count >= backSet.UsedTimesDailyLimit)
                        {
                            res.Code = CodeEnum.Fail.GetValue();
                            res.Message = "您已享受过优惠了";
                            res.Data.IsShow = true;
                            res.Data.Status = false;
                            res.Data.ListTips = "您已享受过优惠了";
                            res.Data.RightsList.Add(new RightsModel());
                            return res;
                        }
                    }
                    // 检查优惠配置信息
                    Tuple<double, double> resInfo = new Tuple<double, double>(0, 0);
                    var validateDetailInfoRes = await ValidateDetailInfo(backSet, shopDiscountInfo, request.CardTypeID, request.NeedPayAmount);
                    if (validateDetailInfoRes.Code != 1)
                    {
                        // 优惠预算不足
                        if (validateDetailInfoRes.Code == -110)
                        {
                            if (backSet.EnableDiscountBudget && backSet.DiscountBudgetType == 2)
                            {
                                res.Data.IsShow = true;
                                res.Data.Status = false;
                                res.Data.ListTips = validateDetailInfoRes.Message;
                                res.Data.RightsList.Add(new RightsModel()
                                {
                                    OrderRecord = request.OrderRecord,
                                    RightsID = RightsID,
                                    RightsType = 0
                                });
                                res.Code = 1;
                                return res;
                            }
                        }
                        res.Code = validateDetailInfoRes.Code;
                        res.Message = validateDetailInfoRes.Message;
                        return res;
                    }
                    resInfo = validateDetailInfoRes.Data;
                    // 此处设置补差金额
                    int AllowanceAmount = 0;
                    if (backSet.EnableAllowance)
                    {
                        AllowanceAmount = (int)resInfo.Item2 * shopDiscountInfo.AllowanceRatio.Value / 100;
                    }
                    if (!string.IsNullOrWhiteSpace(RightIDIn))
                    {
                        // 对记录进行更新
                        await UpdateModel(RightIDIn, resInfo.Item1, resInfo.Item2, request.NeedPayAmount, AllowanceAmount);
                        RightsID = RightIDIn;
                    }
                    else
                    {
                        // 插入一条优惠数据
                        var tempModel = await AddModel(request.MallID, shopID, request.UID, resInfo.Item1, resInfo.Item2, request.NeedPayAmount, AllowanceAmount, UUID);
                        RightsID = tempModel.ID;
                    }
                    res.Data.IsShow = true;
                    RightsModel rm = new RightsModel();
                    rm.OrderRecord = request.OrderRecord;
                    rm.RightsID = RightsID;
                    rm.ThresholdAmount = (int)resInfo.Item1;
                    rm.Amount = (int)resInfo.Item2;
                    rm.Minutes = (int)resInfo.Item1; // 满的金额数，记得清0
                    rm.AllowanceAmount = AllowanceAmount;
                    rm.RightsType = 0;
                    res.Data.RightsList.Add(rm);
                    res.Code = 1;
                    res.Data.Status = true;
                    return res;
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            else
            {
                res.Data.IsShow = false;
                res.Data.Status = false;
                res.Data.SelectedMaxCount = 0;
                RightsModel rm = new RightsModel();
                rm.OrderRecord = request.OrderRecord;
                rm.RightsID = "";
                rm.Amount = 0;
                rm.Minutes = 0;
                rm.RightsType = 0;
                res.Data.RightsList.Add(rm);
                res.Code = -2;
            }
            return res;
        }

        protected async Task<FullMinusUseInfo> AddModel(long mallID, long shopID, long uID
            , double fullAmount, double freeAmount, double needPayAmount, double allowanceAmount
            , string uUID, int dataType = 0)
        {
            FullMinusUseInfo baseInfo = new FullMinusUseInfo();
            baseInfo.MallID = mallID;
            baseInfo.ShopID = shopID;
            baseInfo.UID = uID;
            baseInfo.UUID = uUID;
            baseInfo.DataSourceType = dataType;
            baseInfo.FullAmount = fullAmount;
            baseInfo.FreeAmount = freeAmount;
            baseInfo.NeedPayAmount = needPayAmount;
            baseInfo.AllowanceAmount = allowanceAmount;
            baseInfo.Status = Status.Normal;
            baseInfo.CreateTime = DateTime.Now;
            baseInfo.EffectiveTime = DateTime.Now;
            await fullMinusUseInfoRepo.InsertAsync(baseInfo);
            return baseInfo;
        }

        protected async Task UpdateModel(string id, double fullAmount, double freeAmount, double needPayAmount, double AllowanceAmount)
        {
            await fullMinusUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == id
            , x => x.Set(m => m.FullAmount, fullAmount).Set(m => m.FreeAmount, freeAmount).Set(m => m.AllowanceAmount, AllowanceAmount)
            .Set(m => m.NeedPayAmount, needPayAmount).Set(m => m.EffectiveTime, DateTime.Now));
        }

        private async Task<Tuple<bool, string>> HandleAllowanceData(DeductStandardRightsRequest request, FullMinusRightSet backSet, PaymentOrder order, string UUID)
        {
            bool isFlag = false;
            string msg = string.Empty;
            if (!((backSet.EnableAllowance && backSet.EnableAllowanceUpperLimit) || backSet.EnableDiscountBudget))
            {
                return new Tuple<bool, string>(true, "");
            }
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            string value = order.MallID.ToString();
            string prefix = "MPAYFullMinus_Allowance_" + request.MallID.ToString();
            //if (Cache.QualificationDiscountCache.Instanche.LockTake(value, prefix, 1))
            if (LockTakeWait(prefix, value, 1))
            {
                try
                {
                    sw.Start();
                    bool isBudget = false;
                    // 
                    if (backSet.EnableDiscountBudget)
                    {
                        var validBudgetRes = await ValidateBudgetData(backSet.MallID, (int)request.Amount, backSet);
                        if (validBudgetRes.Code != 1)
                        {
                            msg = validBudgetRes.Message;
                            isFlag = false;
                            return new Tuple<bool, string>(isFlag, msg);
                        }
                        else
                        {
                            await AddOrUpdateBudgetData(order.MallID, (int)request.Amount, order.CreateTime, backSet.DiscountBudgetType);
                            isBudget = true;
                        }
                    }
                    // 
                    if (backSet.EnableAllowance && backSet.EnableAllowanceUpperLimit)
                    {
                        var validAllowanceRes = await ValidateAllowanceData(request.MallID, request.AllowanceAmount, backSet);
                        if (validAllowanceRes.Code != 1)
                        {
                            msg = "超过补差预算上限";
                            isFlag = false;
                            // 回滚优惠预算
                            if (isBudget)
                            {
                                await ReturnAllowanceData(request.MallID, 0, (int)request.Amount, order, backSet);
                            }
                            return new Tuple<bool, string>(isFlag, msg);
                        }
                        else
                        {
                            await AddOrUpdateAllowanceData(order.MallID, request.AllowanceAmount, order.CreateTime);
                        }
                    }
                    isFlag = true;
                    sw.Stop();
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            else
            {
                msg = "预算待计算";
            }
            return new Tuple<bool, string>(isFlag, $"{msg}:{sw.ElapsedMilliseconds}");
        }


        private async Task<bool> ReturnAllowanceData(long mallID, int AllowanceAmount, int Amount, PaymentOrder order, FullMinusRightSet backSet = null)
        {
            bool isFlag = false;
            if (backSet == null)
            {
                //获取后台配置
                backSet = await fullMinusRightSetRepo.GetModelByMallID(mallID);
            }
            string value = "AllowanceR_Value";
            string prefix = "MPAYFM_AllowanceR_" + mallID.ToString();
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                try
                {
                    if (backSet.EnableDiscountBudget)
                    {
                        await AddOrUpdateBudgetData(order.MallID, -Amount, order.CreateTime, backSet.DiscountBudgetType);
                    }

                    if (AllowanceAmount > 0)
                    {
                        await AddOrUpdateAllowanceData(order.MallID, -AllowanceAmount, order.CreateTime);
                    }
                    isFlag = true;
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            return isFlag;
        }


        private bool LockTakeWait(string prefix, string value, int lockExpirySeconds = 1, double waitLockSeconds = 1.1)
        {
            //间隔等待50毫秒
            int waitIntervalMs = 50;

            DateTime begin = DateTime.Now;
           
            while (true)
            {
                //循环获取取锁
                if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, lockExpirySeconds))
                {
                    return true;
                }

                //不等待锁则返回
                if (waitLockSeconds == 0) break;

                //超过等待时间，则不再等待
                if ((DateTime.Now - begin).TotalSeconds >= waitLockSeconds) break;

                System.Threading.Thread.Sleep(waitIntervalMs);
            }
            return false;
            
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
                //取订单
                order = await paymentOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetValue();
                    result.Message = Mall.Code.CodeEnum.CinemaOrderNotExsit.GetDesc();
                    return result;
                }
                //获取后台配置
                var backSet = await fullMinusRightSetRepo.GetModelByMallID(request.MallID);
                if (backSet == null)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("后台没有配置规则");
                    return result;
                }
                // 检查商户
                long shopID = order.ShopID;
                var shopDiscountInfo = backSet.Details.Where(x => x.ShopIds.Contains(shopID)).FirstOrDefault();
                if (shopDiscountInfo == null)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = $"后台没有配置该商户({shopID})规则";
                    return result;
                }
                // 判断是否在时间周期内
                var validDateRes = await ValidateDate(backSet);
                if (validDateRes.Code != 1)
                {
                    result.Code = (int)validDateRes.Code;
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
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                    AllowanceAmount = rightModel.AllowanceAmount;
                }
                if (!string.IsNullOrWhiteSpace(rightID))
                {
                    if (shopDiscountInfo.DiscountType == ClassificationType.CardLevel)
                    {
                        var details = shopDiscountInfo.CardScoreSetList.Where(x => x.CardGradeID == order.MemberInfo.CardGradeID).FirstOrDefault();
                        if (details == null)
                        {
                            result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                            result.Message = Code.CodeEnum.RightNotExsit.GetDesc() + "|卡等级无效";
                            return result;
                        }
                    }

                    // 查出记录进行验证
                    var rightLog = await fullMinusUseInfoRepo.GetAsync(x => x.ID == rightID && x.MallID == order.MallID, readPreference: MongoDB.Driver.ReadPreference.Primary);
                    if (rightLog == null)
                    {
                        result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightNotExsit.GetDesc() + "|优惠不存在";
                        return result;
                    }
                    if (rightLog.FreeAmount < amount || rightLog.AllowanceAmount < AllowanceAmount)
                    {
                        result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightNotExsit.GetDesc() + "|优惠情况不存在";
                        return result;
                    }
                    if (order.PartInDiscountAmount < rightLog.FullAmount)
                    {
                        result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightNotExsit.GetDesc() + "|优惠情况不存在1";
                        return result;
                    }
                    //补差上限
                    // if (backSet.EnableAllowance && backSet.EnableAllowanceUpperLimit)
                    //{
                    var resHandle = await HandleAllowanceData(request, backSet, order, order.UUID);
                    if (!resHandle.Item1)
                    {
                        // 预算不足，作废本次优惠记录
                        await fullMinusUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightID,
                    x => x.Set(m => m.Status, Status.Deleted).Set(m => m.UpdateTime, DateTime.Now)
                    , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = resHandle.Item2;
                        return result;
                    }
                    //}

                    await fullMinusUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightID, 
                        x => x.Set(m => m.Status, Status.Freezed).Set(m => m.UpdateTime, DateTime.Now).Set(m => m.DeductDate, DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")))
                        , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                    result.Data = new DeductRightsModel();
                    result.Data.RightsID = rightID;
                    result.Data.Msg = resHandle.Item2;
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
                    await fullMinusUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == request.MallID && x.ID == request.RightsID, 
                        x => x.Set(m => m.Status, Status.Normal).Set(m => m.EffectiveTime, DateTime.Now).Set(m => m.UpdateTime, DateTime.Now));
                    if (rightModel.AllowanceAmount > 0 || rightModel.Amount > 0)
                    {
                        await ReturnAllowanceData(request.MallID, rightModel.AllowanceAmount, rightModel.Amount, order);
                        //await AddOrUpdateAllowanceData(order.MallID, -rightModel.AllowanceAmount, order.CreateTime);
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
