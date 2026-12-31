using Mc.ClientUser.Service.ContractModel;
using Mc.DiscountCore.Repository;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MallcooPay.Entity;
using Mc.MallcooPay.Enum;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 买单 积分权益
    /// </summary>
    //[ParameterCheck(false)]
    public class MPayBonusDiscountService : MPayServiceBase, IDiscountService
    {
        public MPayBonusDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        
        /// <summary>
        /// 取优惠列表
        /// * 1、判断参数是否有问题
        /// * 2、判断适用商户、有效期类型（长期优惠、周期优惠）
        /// * 3、判断每天使用次数限制
        /// * 4、取积分列表
        /// * 5、去掉最高积分上限以上的积分数，不包含当前数
        /// * 6、返回包含补差信息的积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //1\判断参数是否有问题
            if (request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)) && string.IsNullOrWhiteSpace(request.CardTitle))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = 0;
                result.Message = "业务参数[ShopID]为空";
                return result;
            }
            //获取后台配置
            var bonusSet = await bonusRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
            if (bonusSet == null)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format("后台没有配置规则");
                return result;
            }

            //2\适用商户
            var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
            long shopID = 0;
            try
            {
                shopID = (long)extend["ShopID"];
            }
            catch(Exception ex) { }
            if(shopID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = string.Format("商户ID有误");
                return result;
            }
            if (!bonusSet.ShopIds.Exists(x => x == shopID))
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format("不在可使用的商户内");
                return result;
            }

            // 添加门槛限制
            if (bonusSet.UnLimit && bonusSet.UpperThreshold > 0 && request.NeedPayAmount < bonusSet.UpperThreshold)
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                result.Data.ListTips = "参与优惠金额未达门槛";
                return result;
            }

            //2\判断是否在时间周期内
            var validDateRes = await ValidateDate(bonusSet);
            if (validDateRes.Code != 1)
            {
                result.Code = (int)validDateRes.Code;
                result.Message = validDateRes.Message;
                return result;
            }

            //3\判断每天使用次数限制
            int usedCount = await bonusUseInfoRepo.GetCount(request.MallID, shopID, request.UID, DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
            if(bonusSet.UnLimit && bonusSet.UsedBonusDailyLimit!=0 && usedCount >= bonusSet.UsedBonusDailyLimit)
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                result.Data.ListTips = "您已经享受过优惠了";
                //result.Code = CodeEnum.ConfigIsError.GetValue();
                //result.Message = string.Format("每天积分可抵扣次数{0}次" , bonusSet.UsedBonusDailyLimit);
                return result;
            }

            if (bonusSet.UnLimit && bonusSet.UsedBonusDailyLimit > 0)
            {
                result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}每日可用积分抵扣{bonusSet.UsedBonusDailyLimit}次";
            }
            
            if (bonusSet.UnLimit && bonusSet.UsedBonusEverytimeLimitPer == 0 && bonusSet.UsedBonusEverytimeLimit > 0)
            {
                result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}每次最多可使用{bonusSet.UsedBonusEverytimeLimit}积分抵扣";
            }

            // 活动期内可使用次数判断
            if (bonusSet.DateValidityType == DateValidityType.Fixed && bonusSet.UnLimit && bonusSet.FixedUsedLimit > 0)
            {
                var startTime = bonusSet.StartTime;
                var endTime = bonusSet.EndTime.Value.AddDays(1).AddSeconds(-1);
                if (startTime < bonusSet.FixedUsedLimitResetTime)
                {
                    startTime = bonusSet.FixedUsedLimitResetTime;
                }
                int usedCountFixed = await bonusUseInfoRepo.GetCountByTime(request.MallID, shopID, request.UID, startTime.Value, endTime);
                if (usedCountFixed >= bonusSet.FixedUsedLimit)
                {
                    result.Data.Status = false;
                    result.Data.IsShow = true;
                    result.Data.ListTips = "您已经享受过优惠了";
                    return result;
                }
                result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}活动期内最多抵扣{bonusSet.FixedUsedLimit}次";
            }

            //4、取积分列表
            List<CardScoreSet> cardScoreList = bonusSet.CardScoreSetList != null ? bonusSet.CardScoreSetList.Where(x => x.CardGradeID == request.CardTypeID).ToList() : null;
            string tipsTemp = "您的积分不足";
            if (request.Bonus > 0 && cardScoreList != null && cardScoreList.Count > 0)
            {
                //确定最大积分值,覆盖当前应付金额
                double maxScore = 0;
                var templist = cardScoreList.Where(x => x.Price >= request.NeedPayAmount).ToList();
                if (templist != null && templist.Count > 0)
                {
                    var model = templist.OrderBy(x => x.Score).FirstOrDefault();
                    maxScore = model.Score;
                }
                //maxScore=0，则代表当前积分档没有超过当前价格的
                if (maxScore ==0)
                {
                    maxScore = cardScoreList.OrderByDescending(x => x.Score).FirstOrDefault().Score;
                }
                // 计算每笔可用积分最多不超过买单金额百分比
                bool neenCheckPer = false;
                int canPay = 0;
                if (bonusSet.UnLimit && bonusSet.UsedBonusEverytimeLimitPer > 0)
                {
                    neenCheckPer = true;
                    canPay = (int)((request.NeedPayAmount / 100) * bonusSet.UsedBonusEverytimeLimitPer);
                }
                //再判断当前用户积分数和最大使用积分限制
                else if (bonusSet.UsedBonusEverytimeLimitPer == 0 && bonusSet.UsedBonusEverytimeLimit > 0 && bonusSet.UnLimit)
                {
                    maxScore = Math.Min(bonusSet.UsedBonusEverytimeLimit, maxScore);
                }
                //再与自己的积分对比
                maxScore = Math.Min(request.Bonus, maxScore);
                
                foreach (var item in cardScoreList.OrderByDescending(x => x.Score))
                {
                    if (item.Score <= maxScore)
                    {
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.Score.ToString();
                        m.Amount = (int)item.Price;
                        m.Minutes = 0;
                        m.RightsType = 0;
                        m.RightsName = string.Format("{2}会员{0}积分抵扣{1}元", item.Score, (m.Amount / (double)100.0).ToString("0.##"), request.CardTitle);
                        if (result.Data.RightsList.Count == 0)
                        {
                            result.Data.ListTips = $"{request.Bonus}积分可用";
                        }
                        // 补差
                        if (bonusSet.EnableAllowance)
                        {
                            m.AllowanceAmount = (int)Math.Round((decimal)(bonusSet.AllowanceRatio * 0.01) * m.Amount);
                            // 补差上限
                            if (!(await ValidateAllowanceData(request.MallID, m.AllowanceAmount, bonusSet)))
                            {
                                // 超过补差上限跳过
                                continue;
                            }
                        }
                        result.Data.RightsList.Add(m);
                    }
                }
                if (neenCheckPer && result.Data.RightsList?.Count > 0)
                {
                    var canList = result.Data.RightsList.Where(x => x.Amount <= canPay).ToList();
                    if (canList?.Count > 0)
                    {
                        result.Data.RightsList = canList;
                    }
                    else
                    {
                        result.Data.RightsList = new List<RightsModel>();
                        tipsTemp = "买单金额未达门槛";
                    }
                }
            }

            result.Data.IsIntellegent = bonusSet.IsIntellegent;
            result.Data.IntellegentType = 2;
            result.Data.IsZeroLimit = bonusSet.BonusZeroLimit;
            result.Data.Status = result.Data.RightsList.Count > 0;
            result.Data.ListTips = result.Data.RightsList.Count == 0 ? tipsTemp : result.Data.ListTips;
            result.Data.IsShow = cardScoreList != null && cardScoreList.Count > 0;
            result.Data.ShowType = 1;
            return result;
        }

        #region

        private async Task<Tuple<bool, string>> HandleAllowanceData(DeductStandardRightsRequest request, BonusRightsSet backSet, PaymentOrder order)
        {
            bool isFlag = false;
            string msg = string.Empty;

            string value = "Allowance";
            string prefix = "MPAYBonus_Allowance";
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                try
                {
                    var validAllowanceRes = await ValidateAllowanceData(request.MallID, request.AllowanceAmount, backSet);
                    if (!validAllowanceRes)
                    {
                        msg = "超过补差预算上限";
                    }
                    else
                    {
                        await AddOrUpdateAllowanceData(order.MallID, request.AllowanceAmount, order.CreateTime);
                    }
                    isFlag = true;
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            else
            {
                msg = "补差预算待计算";
            }
            return new Tuple<bool, string>(isFlag, msg);
        }


        private async Task<Tuple<bool, string>> RetrunAllowanceData(DeductStandardRightsRequest request, BonusRightsSet backSet, PaymentOrder order)
        {
            bool isFlag = false;
            string msg = string.Empty;

            string value = "Allowance";
            string prefix = "MPAYBonus_Allowance";
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                try
                {
                    await AddOrUpdateAllowanceData(order.MallID, -request.AllowanceAmount, order.CreateTime);
                    isFlag = true;
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            else
            {
                msg = "补差预算待计算";
                try
                {
                    await bonusRetrunTaskRepo.InsertAsync(new Entity.BonusRetrunTask()
                    {
                       MallID = order.MallID,
                       Amount = request.AllowanceAmount,
                       TradeNo = order.OrderTradeNo
                    });
                }
                catch { }
            }
            return new Tuple<bool, string>(isFlag, msg);
        }

        private async Task<bool> ValidateAllowanceData(long mallID, int amount, BonusRightsSet backSet)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel { Code = 1 };
            if (!backSet.EnableAllowanceUpperLimit)
                return true;
            var mallAllowanceData = await bonusAllowancedDataRepo.GetAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            var allowanceData = mallAllowanceData == null || mallAllowanceData.Amount < 0 ? 0 : mallAllowanceData.Amount;
            return allowanceData + amount <= backSet.AllowanceUpperLimitAmount;
        }


        private async Task AddOrUpdateAllowanceData(long mallID, int amount, DateTime date)
        {
            var mallAllowanceData = await bonusAllowancedDataRepo.GetAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (mallAllowanceData == null)
            {
                mallAllowanceData = new  BonusAllowancedData { MallID = mallID, Amount = amount > 0 ? amount : 0 };
                // 后台重置预算，在使用的时候产生预算值，防止第一单回滚，创建时候提前3秒
                mallAllowanceData.CreateTime = DateTime.Now.AddSeconds(-3);
                await bonusAllowancedDataRepo.InsertAsync(mallAllowanceData, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                if (amount > 0 || date >= mallAllowanceData.CreateTime)
                {
                    await bonusAllowancedDataRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, x => x
                  .Inc(u => u.Amount, amount)
                  .Set(u => u.UpdateTime, DateTime.Now));
                }
            }
        }

        #endregion
        private async Task<DiscountService.ContractModel.ResponseModel> ValidateDate(BonusRightsSet bonusSet)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            if (bonusSet.DateValidityType == DateValidityType.Fixed)
            {
                if (DateTime.Now < bonusSet.StartTime || DateTime.Now > bonusSet.EndTime.Value.AddDays(1))
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在固定时间内");
                    return result;
                }
            }
            else if(bonusSet.DateValidityType == DateValidityType.Regular)
            {
                ValidateDateRange validateDateRange = new ValidateDateRange();
                bool isHoliday = await validateDateRange.IsHolidayByCommon();
                if (bonusSet.ConvertTimeType == ConvertTimeType.Holiday && !isHoliday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在节假日内");
                    return result;
                }

                if (isHoliday && bonusSet.ConvertTimeType == ConvertTimeType.Workday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在工作日内");
                    return result;
                }

                if (!validateDateRange.ValidWeekDay(bonusSet.Days) && bonusSet.ConvertTimeType == ConvertTimeType.WeekDays)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在指定星期内");
                    return result;
                }
            }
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
            PaymentOrder order = null;
            try
            {
                //1、获取后台配置
                var bonusSet = await bonusRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
                if (bonusSet == null)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("后台没有配置规则");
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
                if (!bonusSet.ShopIds.Exists(x => x == shopID))
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("不在可使用的商户内");
                    return result;
                }
                //2\判断是否在时间周期内
                var validDateRes = await ValidateDate(bonusSet);
                if (validDateRes.Code != 1)
                {
                    result.Code = (int)validDateRes.Code;
                    result.Message = validDateRes.Message;
                    return result;
                }

                //3、判断每天使用次数限制
                int usedCount = await bonusUseInfoRepo.GetCount(request.MallID, shopID, request.UID, DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
                if (bonusSet.UnLimit && bonusSet.UsedBonusDailyLimit != 0 && usedCount >= bonusSet.UsedBonusDailyLimit)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("每天积分可抵扣次数{0}次", bonusSet.UsedBonusDailyLimit);
                    return result;
                }

                // 活动期内可使用次数判断
                if (bonusSet.DateValidityType == DateValidityType.Fixed && bonusSet.UnLimit && bonusSet.FixedUsedLimit > 0)
                {
                    var startTime = bonusSet.StartTime;
                    var endTime = bonusSet.EndTime.Value.AddDays(1).AddSeconds(-1);
                    if (startTime < bonusSet.FixedUsedLimitResetTime)
                    {
                        startTime = bonusSet.FixedUsedLimitResetTime;
                    }
                    int usedCountFixed = await bonusUseInfoRepo.GetCountByTime(request.MallID, shopID, request.UID, startTime.Value, endTime);
                    if (usedCountFixed >= bonusSet.FixedUsedLimit)
                    {
                        result.Code = CodeEnum.ConfigIsError.GetValue();
                        result.Message = string.Format("活动期内最多抵扣{0}次", bonusSet.FixedUsedLimit);
                        return result;
                    }
                }

                string rightID = request.RightID;
                double amount = request.Amount;
                int AllowanceAmount = request.AllowanceAmount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                    AllowanceAmount = rightModel.AllowanceAmount;
                }

                //4、取积分列表,积分数是否满足会员等级配置积分
                List<CardScoreSet> cardScoreList = null;
                if (bonusSet.CardScoreSetList != null && order.MemberInfo != null && order.MemberInfo.CardGradeID != 0)
                {
                    cardScoreList = bonusSet.CardScoreSetList.Where(x => x.CardGradeID == order.MemberInfo.CardGradeID).ToList();
                }
                var itemScore = cardScoreList.Where(x => x.Score == double.Parse(rightID)).FirstOrDefault();
                if (cardScoreList == null || itemScore == null || (itemScore != null && amount > itemScore.Price) || (bonusSet.EnableAllowance && itemScore != null && AllowanceAmount > (int)Math.Round((decimal)(bonusSet.AllowanceRatio * 0.01) * (int)itemScore.Price)))
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("积分不满足后台配置规则");
                    return result;
                }

                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0)) 
                {
                    //判断是否超过了单次积分使用上限
                    if (bonusSet.UsedBonusEverytimeLimit > 0 && bonusSet.UnLimit && double.Parse(rightID)> bonusSet.UsedBonusEverytimeLimit)
                    {
                        result.Code = 0;
                        result.Message = "超过了单次积分使用上限";
                        return result;
                    }
                    // 补差预算上限
                    if (bonusSet.EnableAllowance)
                    {
                        var AllowanceAmountTemp = (int)Math.Round((decimal)(bonusSet.AllowanceRatio * 0.01) * (int)amount);
                        if (AllowanceAmountTemp < AllowanceAmount)
                        {
                            result.Code = 0;
                            result.Message = "补贴有误";
                            return result;
                        }
                    }
                    if (bonusSet.EnableAllowance && bonusSet.EnableAllowanceUpperLimit)
                    {
                        var resHandle = await HandleAllowanceData(request, bonusSet, order);
                        if (!resHandle.Item1)
                        {
                            result.Code = (int)CodeEnum.Fail;
                            result.Message = resHandle.Item2;
                            return result;
                        }
                    }

                    // 核销积分
                    var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                    {
                        MallID = order.MallID,
                        UserID = order.UID,
                        Bonus = -double.Parse(rightID),
                        BonusAction = ClientUser.Enum.BonusAction.MMallcooPay_Redu,//这个类型要改掉，等CRM那边加好
                        BonusTime = DateTime.Now,
                        Reason = $"{order.ShopName}-买单金额抵扣",
                        RefID = order.OrderTradeNo,
                        //Other = "{\"QMMTradeNo\":\"" + order.QMMTradeNo + "\"}",
                        IsAsynchronous = true,
                    });

                    if (bonusPostResponse.Code != 1)
                    {
                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = "积分核销失败";
                        // 补差预算恢复
                        if (bonusSet.EnableAllowance && bonusSet.EnableAllowanceUpperLimit)
                        {
                            await RetrunAllowanceData(request, bonusSet, order);
                        }
                        return result;
                    }
                    await bonusUseInfoRepo.InsertAsync(new BonusUseInfo(order.MallID, order.ShopID, order.UID, int.Parse(rightID), (int)amount, order.ID.ToString()));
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
        /// 回滚积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            PaymentOrder order = null;
            try
            {
                if (request.DeductStates == 2)
                {
                    result.Message = "积分超时核销状态的不回滚";
                    return result;
                }

                order = await paymentOrderRepo.GetAsync(request.OrderId);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                    {
                        MallID = order.MallID,
                        UserID = order.UID,
                        Bonus = double.Parse(rightModel.RightsID),
                        BonusAction = ClientUser.Enum.BonusAction.MMallcooPay_Redu_Return,//这个类型要改掉，等CRM那边加好
                        BonusTime = DateTime.Now,
                        Reason = $"{order.ShopName}-买单金额抵扣退还",
                        RefID = string.Concat("rf_", order.OrderTradeNo),
                        //Other = "{\"QMMTradeNo\":\"" + order.QMMTradeNo + "\"}",
                        IsAsynchronous = true,
                    });

                    if (bonusRes.Code != 1)
                    {
                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                        result.Message = "积分回滚失败";
                        return result;
                    }

                    // 补差预算恢复
                    var bonusSet = await bonusRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
                    if (bonusSet != null && bonusSet.EnableAllowance && bonusSet.EnableAllowanceUpperLimit)
                    {
                        var requestTemp = new DeductStandardRightsRequest()
                        {
                            AllowanceAmount = rightModel.AllowanceAmount
                        };
                        await RetrunAllowanceData(requestTemp, bonusSet, order);
                    }
                    await bonusUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ShopID == order.ShopID && u.Bonus == double.Parse(rightModel.RightsID) && u.Identify == order.ID.ToString());
                }
                else
                {
                    try
                    {
                        Mallcoo.Extensions.NLogFactory.Instance.Warn($"[MPayBonusDiscountService-RollbackDiscounts]{request.MallID}|{Newtonsoft.Json.JsonConvert.SerializeObject(order)}");
                        // 发现如果是支付宝订单，并且对应的订单的总优惠金额也被清0。
                        if (order.IsAliSCF && order.TotalFreeAmount == 0)
                        {
                            var discountDeductInfo = await discountDeductInfoRepo.Get(request.MallID, 2, request.BusiID, request.BusinessID);
                            if (discountDeductInfo != null)
                            {
                                var deductDetailList = discountDeductInfo.DeductDetailList.Where(x => x.OrderRecord == request.OrderRecord && x.IsSuccess && x.DeductStates == 1).ToList();
                                if (deductDetailList?.Count > 0)
                                {
                                    var deduct = deductDetailList[0];
                                    rightModel.RightsID = deduct.RightsID;
                                    var bonusRes = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                                    {
                                        MallID = order.MallID,
                                        UserID = order.UID,
                                        Bonus = double.Parse(rightModel.RightsID),
                                        BonusAction = ClientUser.Enum.BonusAction.MMallcooPay_Redu_Return,//这个类型要改掉，等CRM那边加好
                                        BonusTime = DateTime.Now,
                                        Reason = $"{order.ShopName}--买单金额抵扣退还",
                                        RefID = string.Concat("rf_", order.OrderTradeNo),
                                        //Other = "{\"QMMTradeNo\":\"" + order.QMMTradeNo + "\"}",
                                        IsAsynchronous = true,
                                    });

                                    if (bonusRes.Code != 1)
                                    {
                                        result.Code = 2;// Mc.CardVoucher.Enum.Code.Failure.GetValue();
                                        result.Message = "积分回滚失败";
                                        return result;
                                    }

                                    // 补差预算恢复
                                    var bonusSet = await bonusRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
                                    if (bonusSet != null && bonusSet.EnableAllowance && bonusSet.EnableAllowanceUpperLimit && rightModel.AllowanceAmount > 0)
                                    {
                                        var requestTemp = new DeductStandardRightsRequest()
                                        {
                                            AllowanceAmount = rightModel.AllowanceAmount
                                        };
                                        await RetrunAllowanceData(requestTemp, bonusSet, order);
                                    }
                                    await bonusUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.UID == order.UID && u.ShopID == order.ShopID && u.Bonus == double.Parse(rightModel.RightsID) && u.Identify == order.ID.ToString());
                                }
                            }
                           
                        }
                    }
                    catch { }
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
