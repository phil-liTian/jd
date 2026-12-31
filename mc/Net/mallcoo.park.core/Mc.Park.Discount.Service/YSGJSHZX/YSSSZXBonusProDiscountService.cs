using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Discount.Service;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using StackExchange.Redis;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using static MongoDB.Driver.WriteConcern;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 云尚武汉国际时尚中心
    /// </summary>
    [ParameterCheck]
    public class YSSSZXBonusProDiscountService : BaseDiscountService, IDiscountService
    {
        protected Park.Service.Repository.ParkBonusProLogRepo parkBonusProLogRepo = RepositoryContainer.Resolve<Park.Service.Repository.ParkBonusProLogRepo>();

        public YSSSZXBonusProDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }
        /// <summary>
        /// 积分订单后缀
        /// </summary>
        private string suffix = "YSSSZX";

        public async Task<GetStandardRightsResponse> GetBonusPro(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            if (request.UID == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"可享用户类型不符{request.UID},{request.UID}");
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

            string plateNo = string.Empty;
            // 获取停车时长
            DateTime? EntryTime = null;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                try
                {
                    var ExtObj = Newtonsoft.Json.Linq.JObject.Parse((string)extend["Ext"]);
                    var FeeAttachIDObj = Newtonsoft.Json.Linq.JObject.Parse((string)ExtObj["FeeAttachID"]);
                    EntryTime = DateTime.Parse((string)FeeAttachIDObj["EntryTime"]);
                    plateNo = (string)extend["PlateNo"];
                    if (string.IsNullOrWhiteSpace(plateNo))
                    {
                        plateNo = (string)extend["Barcode"];
                    }
                }
                catch (Exception ex) { }
            }
            if (!EntryTime.HasValue)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"停车时长存在异常");
                return result;
            }
          
            // 获取积分Pro后台配置
            var model = await timeLimitBonusProSettingRepo.GetModel(request.MallID, request.ParkID);
            if (model == null || model.BonusProConfigs == null || model.BonusProConfigs.Count == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"配置信息不存在{request.MallID},{request.ParkID}");
                return result;
            }
            var bonusUserInfo = await parkBonusProLogRepo.GetBonusUserInfo(request.MallID, request.ParkID, request.UID, DateTime.Now);
            if (request.NeedPayAmount > 0)
            {
                // 当前时间减去入场时间，停车总小时数
                // 注意：是否有当前会员对当前车牌已使用过的优惠信息（大于等于入场时间内使用过的记录）
                double hoursDifference = Math.Ceiling((DateTime.Now - EntryTime.Value).TotalHours);
                var logList = await dzDiscountUseInfoRepo.GetRecordByTime(request.MallID, request.ParkID, request.UID, plateNo, EntryTime.Value);

                result.Data.IsShow = true;//展示
                var list = model.BonusProConfigs.OrderBy(n => n.OrderIndex).ToList();
                var i = 0;
                foreach (var config in list)
                {
                    i++;
                    var IsDateValidate = await ValidateDate(config);
                    var bonusConfigUserInfo = bonusUserInfo.Where(n => n.ConfigID == config.ConfigID).ToList();
                    var userNumber = bonusConfigUserInfo.Count;
                    var userBonus = bonusConfigUserInfo.Sum(n => n.Bonus);
                    var cardTypeID = config.IsLimitByCard ? request.CardTypeID : 0;
                    // todo 转为自身卡等级配置的限制信息
                    //var IsBonusLimitValidate = await ValidateBonusLimit(config, userNumber, userBonus);
                    var limitInfo = config.LimitSets != null ? config.LimitSets.FirstOrDefault(x => x.CardGradeID == cardTypeID) : null;
                    //var IsBonusLimitValidate = await ValidateBonusLimit(limitInfo, userNumber, userBonus);
                    //优惠规则将超过单笔积分限制的档剔除 todo 转为自身卡等级配置的限制信息
                    //var useBonus = config.MaxBonbus > 0 ? config.MaxBonbus - userBonus : double.MaxValue;
                    // var useBonus = (limitInfo != null && limitInfo.MaxUpperAmount > 0) ? limitInfo.MaxUpperAmount - userBonus : double.MaxValue;
                    // 限制最大使用金额
                    var useMaxAmount = (limitInfo != null && limitInfo.MaxUpperAmount > 0) ? limitInfo.MaxUpperAmount * hoursDifference : double.MaxValue;
                    if (logList?.Count > 0)
                    {
                        useMaxAmount = useMaxAmount - logList.Select(x => x.Amount).Sum();
                    }
                    var fiterCardScoreSetList = config.CardScoreSetList.Where(m => m.CardGradeID == cardTypeID).OrderByDescending(n => n.Score).ToList();
                    if (IsDateValidate && fiterCardScoreSetList.Count > 0)//有效期类型满足&&积分限制满足&&且存在积分比例
                    {

                        var macthCardScoreSetList = fiterCardScoreSetList.Where(m => request.Bonus >= m.Score && useMaxAmount >= m.Price).ToList();
                        if (macthCardScoreSetList.Count > 0)
                        {
                            macthCardScoreSetList.ForEach(p =>
                            {
                                var m = new RightsModel();
                                m.OrderRecord = request.OrderRecord;
                                m.RightsID = p.Score.ToString();
                                m.Amount = (int)p.Price;
                                string tip = string.IsNullOrEmpty(p.CardGradeTitle)?"": p.CardGradeTitle+"会员";

                                m.RightsName = string.Format("{0}{1}积分抵扣{2}元",tip,p.Score.ToString(), (m.Amount / (double)100.0).ToString("0.##"));
                                
                                result.Data.RightsList.Add(m);
                            });
                            if (limitInfo != null && limitInfo.MaxUpperAmount > 0)
                            {
                                result.Data.PanelTips = $"停车满{hoursDifference}小时，使用积分最多抵扣{(hoursDifference * limitInfo.MaxUpperAmount / (double)100.0).ToString("0.##")}元";
                            }
                            result.Data.Status = true;
                            break;
                        }
                    }
                    if (i == list.Count)
                    {
                        //最后一个都没匹配到
                        result.Data.Status = false;
                        if (!IsDateValidate)// 有效期受限不能享受时，不显示此优惠规则
                        {
                            result.Data.IsShow = false;
                            result.Data.ListTips = "不在有效期内";
                        }
                        else if (limitInfo != null && limitInfo.BonusLimitType == 1 && limitInfo.MaxUpperAmount > 0 && limitInfo.MaxUpperAmount > useMaxAmount)//积分使用限制导致没有任意优惠项可选时显示
                        {

                            result.Data.ListTips = "已达今日积分抵扣上限";
                        }
                        else if (fiterCardScoreSetList.Count == 0)
                        {
                            result.Data.IsShow = false;
                            result.Data.ListTips = "积分比例配置信息不存在";
                        }
                        else if (fiterCardScoreSetList.Where(m => request.Bonus >= m.Score).ToList().Count == 0)
                        {
                            result.Data.ListTips = "您的积分不足";
                        }
                        else
                        {
                            result.Data.ListTips = "您已达每日可抵扣积分上限";
                        }
                    }
                }
            }
            result.Data.ShowType = 1;
            //支持0元限制
            result.Data.IsZeroLimit = model.BonusZeroLimit;
            result.Data.IsIntellegent = model.IsIntellegent;
            // 积分已排序，所以这里设置1，选择第一个
            result.Data.IntellegentType = 2;
            if (result.Data.IsShow && result.Data.Status && result.Data.RightsList?.Count > 0)
            {
                result.Data.ListTips = $"请选择，您有{request.Bonus}积分";
            }
            return result;
        }

        /// <summary>
        /// 核销积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> DeductBonusPro(DeductStandardRightsRequest request)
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
                    if (order.PayType == PayType.AliNoSec && order.PayChannel == 1)
                    {
                        // 线下 支付宝免密 积分核销 暂不做处理
                    }
                    else
                    {
                        #region 检查积分对应的优惠信息是否有误

                        // 获取积分Pro后台配置
                        var model = await timeLimitBonusProSettingRepo.GetModel(request.MallID, request.ParkID);
                        if (model == null || model.BonusProConfigs == null || model.BonusProConfigs.Count == 0)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format($"配置信息不存在{request.MallID},{request.ParkID}");
                            return result;
                        }
                        var bonusUserInfo = await parkBonusProLogRepo.GetBonusUserInfo(request.MallID, request.ParkID, request.UID, DateTime.Now);
                        TimeLimitBonusProConfig bonusProConfig = null;
                        foreach (var config in model.BonusProConfigs.OrderBy(n => n.OrderIndex).ToList())
                        {
                            var bonusConfigUserInfo = bonusUserInfo.Where(n => n.ConfigID == config.ConfigID).ToList();
                            var userNumber = bonusConfigUserInfo.Count;
                            var userBonus = bonusConfigUserInfo.Sum(n => n.Bonus);
                            var cardTypeID = config.IsLimitByCard ? request.CardTypeID : 0;
                            var limitInfo = config.LimitSets != null ? config.LimitSets.FirstOrDefault(x => x.CardGradeID == cardTypeID) : null;
                            if (await ValidateDate(config) && await ValidateBonusLimit(limitInfo, order, amount))
                            {
                                // todo 转为自身卡等级配置的限制信息
                                //var useBonus = config.MaxBonbus > 0 ? config.MaxBonbus - userBonus : double.MaxValue;
                                //var useBonus = (limitInfo != null && limitInfo.MaxBonbus > 0) ? limitInfo.MaxBonbus - userBonus : double.MaxValue;
                                //var count = config.CardScoreSetList.Where(m => m.CardGradeID == cardTypeID && double.Parse(rightID) == m.Score && m.Price == amount && useBonus >= m.Score).ToList().Count; if (count > 0)
                                //{
                                bonusProConfig = config;
                                break;
                                //}
                            }
                        }
                        if (bonusProConfig == null)
                        {
                            result.Code = Code.CodeEnum.NotHasedItem.GetValue();
                            result.Message = Code.CodeEnum.NotHasedItem.GetDesc();
                            return result;
                        }
                        #endregion
                        // 核销积分
                        var bonusPostResponse = await ClientUser.Service.StandardClient.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest()
                        {
                            MallID = order.MallID,
                            UserID = order.UID,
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
                            result.Code = 2;// CardVoucher.Enum.Code.Failure.GetValue();
                            result.Message = "积分核销失败";
                            return result;
                        }
                        await parkBonusProLogRepo.InsertAsync(new ParkBonusProLog(order.MallID,order.OrderTradeNo, order.ParkID, order.UID, order.OpenId, bonusProConfig.ConfigID, double.Parse(rightID)));
                        await dzDiscountUseInfoRepo.InsertAsync(new DZDiscountUseInfo()
                        {
                            MallID = order.MallID,
                            ParkID = order.ParkID,
                            OrderID = order.ID,
                            UID = order.UID,
                            Mobile = order.MemberInfo.Mobile ?? "",
                            PlateNo = order.PlateNo ?? order.Barcode,
                            Type = 3,// 积分
                            Identify = "yssszx_bonus",
                            Minutes = minutes, // 记录时转为分钟
                            Amount = (int)amount,
                            RightsName = rightID,// 积分
                            OrderRecord = request.OrderRecord,
                            CreateTime = !string.IsNullOrWhiteSpace(order.EntryTime) ? DateTime.Parse(order.EntryTime) : DateTime.Now,
                            CreateDate = !string.IsNullOrWhiteSpace(order.EntryTime) ? DateTime.Parse(order.EntryTime).ToString("yyyy-MM-dd") : DateTime.Now.Date.ToString("yyyy-MM-dd")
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
        public async Task<RollbackStandardRightsResponse> RollbackBonusPro(RollbackStandardRightsRequest request)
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
                        RefID = order.OrderTradeNo + suffix,
                        RollBackRefID = string.Concat("rf_", request.OrderId) + "_" + suffix,
                    });
                    if (bonusRes.Code == 1)
                    {
                        var startTime = DateTime.Now.Date;
                        var endTime = DateTime.Now.Date.AddDays(1);
                        await parkBonusProLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.Bonus == double.Parse(rightModel.RightsID)&& u.OrderTradeNo == order.OrderTradeNo && u.CreateTime > startTime && u.CreateTime <= endTime);
                        await dzDiscountUseInfoRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.RightsName == rightModel.RightsID && u.CreateTime > startTime && u.CreateTime <= endTime && u.Identify == "yssszx_bonus" && u.Type == 3);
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

            }
            return result;
        }
        /// <summary>
        /// 验证周期
        /// </summary>
        /// <param name="memberSet"></param>
        /// <returns></returns>
        private async Task<bool> ValidateDate(TimeLimitBonusProConfig model)
        {
            if (model.DateValidityType == DateValidityType.Fixed)
            {
                if (DateTime.Now < model.StartTime || DateTime.Now > model.EndTime.Value.AddDays(1))
                {
                    return false;
                }
            }
            else if (model.DateValidityType == DateValidityType.Regular)
            {
                var validateDateRange = new ValidateDateRange();
                bool isHoliday = await validateDateRange.IsHolidayByCommon();
                if (!isHoliday && model.ConvertTimeType == ConvertTimeType.Holiday)
                {
                    return false;
                }

                if (isHoliday && model.ConvertTimeType == ConvertTimeType.Workday)
                {
                    return false;
                }
                if (!validateDateRange.ValidWeekDay(model.Days) && model.ConvertTimeType == ConvertTimeType.WeekDays)
                {
                    return false;
                }
            }
            return true;
        }

        private async Task<bool> ValidateBonusLimit(TimeLimitSet model, ParkFeeOrder order, double amount)
        {
            if (model != null)
            {
                if (model.BonusLimitType == 1)
                {
                    if (model.MaxUpperAmount > 0)
                    {
                        double hoursDifference = Math.Ceiling((DateTime.Now - DateTime.Parse(order.EntryTime)).TotalHours);
                        var useMaxAmount = (model != null && model.MaxUpperAmount > 0) ? model.MaxUpperAmount * hoursDifference : double.MaxValue;
                        var logList = await dzDiscountUseInfoRepo.GetRecordByTime(order.MallID, order.ParkID, order.UID, order.PlateNo ?? order.Barcode, DateTime.Parse(order.EntryTime));
                        if (logList?.Count > 0)
                        {
                            useMaxAmount = useMaxAmount - logList.Select(x => x.Amount).Sum();
                        }
                        return useMaxAmount >= amount;
                    }
                }
            }
            return true;
        }

        public Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return GetBonusPro(request);
        }

        public Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return DeductBonusPro(request);
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return RollbackBonusPro(request);
        }
    }
}
