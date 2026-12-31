using Mc.ClientUser.Service.ContractModel;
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
    /// 买单 会员权益
    /// </summary>
    //[ParameterCheck(false)]
    public class MPayMemberDiscountService : MPayServiceBase, IDiscountService
    {
        public MPayMemberDiscountService(long mallID)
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
            if (request.UID <= 0 || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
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

            //2\适用商户
            var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
            long shopID = 0;
            try
            {
                shopID = (long)extend["ShopID"];
            }
            catch (Exception ex) { }

            //获取后台配置
            var memberSet = await memberRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
            if (memberSet == null)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format("后台没有配置规则");
                return result;
            }

            if (shopID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = string.Format("商户ID有误");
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

            //3\判断每日首笔或每会员首笔
            var validRes = await Validate(memberSet, request.MallID, shopID, request.UID);
            if (validRes.Code != 1)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "您已享受过优惠了";
                result.Data.RightsList.Add(new RightsModel());
                result.Code = (int)validRes.Code;
                result.Message = validRes.Message;
                return result;
            }

            //4、展示
            var memberRightsConfig = memberSet.MemberRightsList.Find(x => x.CardTypeID == request.CardTypeID);
            if (memberRightsConfig == null)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            if ((memberSet.DiscountType == 1 && memberRightsConfig.Discount <= 0) || (memberSet.DiscountType == 2 && memberRightsConfig.Amount <= 0))
            {
                result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                return result;
            }

            result.Data.ShowType = 0;
            result.Data.IsShow = true;//展示
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = Guid.NewGuid().ToString("N");
            m.RightsType = 0;
            if (memberSet.DiscountType == 1)
            {
                //(int)Math.Round((decimal)request.NeedPayAmount * (1 - memberRightsConfig.Discount / 10), 2, MidpointRounding.AwayFromZero)
                m.Amount = (int)((decimal)request.NeedPayAmount * (1 - memberRightsConfig.Discount / 10));
                m.RightsName = $"{request.CardTitle}会员买单享受{memberRightsConfig.Discount}折优惠";
                if (m.Amount > memberRightsConfig.UpperLimit)
                {
                    m.Amount = memberRightsConfig.UpperLimit;
                    m.RightsName = $"{m.RightsName}，优惠上限{(memberRightsConfig.UpperLimit / 100.0m).ToString("0.##") }元";
                }
                //if (m.Amount > memberRightsConfig.UpperLimit)
                //{
                //    result.Data.IsShow = true;
                //    result.Data.Status = false;
                //    result.Data.ListTips = $"{m.RightsName}，优惠上限{(memberRightsConfig.UpperLimit / 100.0m).ToString("0.##") }元";
                //    result.Data.RightsList.Add(new RightsModel());
                //    result.Code = 0;
                //    result.Message = "超过单笔上限";
                //    return result;
                //}
            }
            else
            {
                m.Amount = memberRightsConfig.Amount;
                m.RightsName = $"{request.CardTitle}会员享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
            }
            m.Minutes = 0;
            //补差上限
            if (memberSet.EnableAllowance)
            {
                m.AllowanceAmount = m.Amount * memberSet.AllowanceRatio / 100;
                var validAllowanceRes = await ValidateAllowanceData(request.MallID, m.AllowanceAmount, memberSet);
                if (validAllowanceRes.Code != 1)
                {
                    result.Data.IsShow = false;
                    //result.Data.Status = false;
                    //result.Data.ListTips = $"超过补差预算上限";
                    //result.Data.RightsList.Add(new RightsModel());
                    result.Code = 0;
                    result.Message = "超过补差预算上限";
                    return result;
                }
            }
            result.Data.RightsList.Add(m);
            result.Data.IsIntellegent = memberSet.IsIntellegent;//result.Data.RightsList.Count > 0 && park.CouponIsIntellegent;
            result.Data.IntellegentType = 1;
            var temp = new
            {
                canExceed = false//park.CouponCanExceed
            };
            result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
            return result;
        }

        /// <summary>
        /// 验证周期
        /// </summary>
        /// <param name="memberSet"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel> ValidateDate(MemberRightsSet memberSet)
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
                if (request.CardTypeID == 0 || request.CardNo == "一般异常")
                {
                    result.Code =  Mc.Park.Code.CodeEnum.UseCenterError.GetValue();
                    result.Message = Mc.Park.Code.CodeEnum.UseCenterError.GetDesc();
                    return result;
                }

                //1、获取后台配置
                var memberSet = await memberRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Mc.MallcooMall.Enum.Status.Normal);
                if (memberSet == null)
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
                var validRes = await Validate(memberSet, request.MallID, shopID, request.UID);
                if (validRes.Code != 1)
                {
                    result.Code = (int)CodeEnum.Fail;
                    result.Message = "您已享受过优惠了";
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
                    var memberRightsConfig = memberSet.MemberRightsList.Find(x => x.CardTypeID == request.CardTypeID);
                    if (memberRightsConfig == null)
                    {
                        result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                        return result;
                    }
                    if ((memberSet.DiscountType == 1 && memberRightsConfig.Discount <= 0) || (memberSet.DiscountType == 2 && memberRightsConfig.Amount <= 0))
                    {
                        result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                        result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                        return result;
                    }
                    if (memberSet.DiscountType == 1)
                    {
                        //折扣是否相同，上限是否限制
                        if (amount > memberRightsConfig.UpperLimit)
                        {
                            result.Code = (int)CodeEnum.Fail;
                            result.Message = "超过单笔上限";
                            return result;
                        }
                        var amountOrder = (double)((decimal)order.PartInDiscountAmount * (1 - memberRightsConfig.Discount / 10));
                        if (amount > amountOrder || AllowanceAmount > amountOrder * memberSet.AllowanceRatio / 100)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format("会员权益未满足后台配置规则");
                            return result;
                    }
                    }
                    else if (memberSet.DiscountType == 2 && (amount > memberRightsConfig.Amount || AllowanceAmount > memberRightsConfig.Amount * memberSet.AllowanceRatio / 100)) //每笔金额限制
                    {
                        result.Code = CodeEnum.ConfigIsError.GetValue();
                        result.Message = string.Format("会员权益未满足后台配置规则");
                        return result;
                    }

                    //补差上限
                    if (memberSet.EnableAllowance && memberSet.EnableAllowanceUpperLimit)
                    {
                        var validAllowanceRes = await ValidateAllowanceData(request.MallID, request.AllowanceAmount, memberSet);
                        if (validAllowanceRes.Code != 1)
                        {
                            result.Code = (int)CodeEnum.Fail;
                            result.Message = "超过补差预算上限";
                            return result;
                        }
                        await AddOrUpdateAllowanceData(order.MallID, request.AllowanceAmount, order.CreateTime);
                    }

                    var memberRight = new MemberUseInfo(order.MallID, order.ShopID, order.UID, (int)amount, rightID);
                    await memberUseInfoRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);

                    result.Data = new DeductRightsModel();
                    result.Data.RightsID = rightID;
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
                //if (request.DeductStates == 2)
                //{
                //    result.Message = "积分超时核销状态的不回滚";
                //    return result;
                //}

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
                    await memberUseInfoRepo.DeleteOneAsync(x => x.MallID == request.MallID && x.Identify == request.RightsID);
                    if (rightModel.AllowanceAmount > 0)
                    {
                        await AddOrUpdateAllowanceData(order.MallID, -rightModel.AllowanceAmount, order.CreateTime);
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

        private async Task<DiscountService.ContractModel.ResponseModel<long>> Validate(MemberRightsSet memberConfig, long mallID, long shopID, long uid)
        {
            DiscountService.ContractModel.ResponseModel<long> result = new DiscountService.ContractModel.ResponseModel<long> { Code = 1 };
            if (memberConfig.UseFrequency == 1)
            {
                var count = await memberUseInfoRepo.GetUseNumber(mallID, shopID, uid, DateTime.Now);
                if (count > 0)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "您已享受过优惠了:每日首笔";
                    return result;
                }
            }
            else if (memberConfig.UseFrequency == 2)
            {
                var count = await memberUseInfoRepo.GetUseNumber(mallID, shopID, uid, useResetTime: memberConfig.MemberFirstUseResetTime);
                if (count > 0)
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "您已享受过优惠了:每会员首笔";
                    return result;
                }
            }
            return result;
        }

        private async Task AddOrUpdateAllowanceData(long mallID, int amount, DateTime date)
        {
            var mallAllowanceData = await mallAllowancedDataRepo.GetAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (mallAllowanceData == null)
            {
                mallAllowanceData = new MallAllowancedData { MallID = mallID, Amount = amount > 0 ? amount : 0 };
                // 后台重置预算，在使用的时候产生预算值，防止第一单回滚，创建时候提前3秒
                mallAllowanceData.CreateTime = DateTime.Now.AddSeconds(-3);
                await mallAllowancedDataRepo.InsertAsync(mallAllowanceData, MongoDB.Driver.WriteConcern.Acknowledged);
            }
            else
            {
                if (amount > 0 || date >= mallAllowanceData.CreateTime)
                {
                    await mallAllowancedDataRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, x => x
                  .Inc(u => u.Amount, amount)
                  .Set(u => u.UpdateTime, DateTime.Now));
                }

            }
        }

        private async Task<DiscountService.ContractModel.ResponseModel> ValidateAllowanceData(long mallID, int amount, MemberRightsSet memberSet)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel { Code = 1 };
            if (!memberSet.EnableAllowanceUpperLimit)
                return result;
            var mallAllowanceData = await mallAllowancedDataRepo.GetAsync(x => x.MallID == mallID && x.Status == MallcooMall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            var allowanceData = mallAllowanceData == null || mallAllowanceData.Amount < 0 ? 0 : mallAllowanceData.Amount;
            if (allowanceData + amount > memberSet.AllowanceUpperLimitAmount)
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "超出补差预算上限";
                return result;
            }
            return result;
        }
    }
}

