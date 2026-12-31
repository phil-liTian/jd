using Mallcoo.Extensions;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Discount.Service;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 荟聚 积分pro
    /// </summary>
    [ParameterCheck]
    public class HJBonusProLimitDiscountService : HJServiceBase, IDiscountService
    {
        public long MallID { get; set; }

        public HJBonusProLimitDiscountService(long mallID)
        {
            MallID = mallID;
        }

        /// <summary>
        /// 积分订单后缀
        /// </summary>
        private string suffix = "2";

        static readonly string typeName = "bonusPro";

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

            // 获取积分Pro后台配置
            var model = await bonusProSettingRepo.GetModel(request.MallID, request.ParkID);
            if (model == null || model.BonusProConfigs == null || model.BonusProConfigs.Count == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"配置信息不存在{request.MallID},{request.ParkID}");
                return result;
            }

            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                }
                catch (Exception ex) { }
                if (string.IsNullOrWhiteSpace(PlateNo))
                {
                    try
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                    catch (Exception ex) { }
                }
            }

            //当前积分规则列表
            var configSet = await bonusLimitSettingRepo.GetModel(request.MallID, request.ParkID);
            if (configSet == null)
            {
                result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                return result;
            }
            
            // 检查限制次数
            var rightset = await GetRightSet(request.MallID, request.ParkID);
            if (rightset != null)
            {
                if (string.IsNullOrWhiteSpace(PlateNo))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }

                var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardCode, type: typeName);
                if (res.Item1.Code != 1)
                {
                    result.Code = res.Item1.Code;
                    result.Message = res.Item1.Message;
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = res.Item1.Message;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }
            }

            var bonusUserInfo = await parkBonusProLogRepo.GetBonusUserInfo(request.MallID, request.ParkID, request.UID, DateTime.Now);
            if (request.NeedPayAmount > 0)
            {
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
                    var IsBonusLimitValidate = await ValidateBonusLimit(limitInfo, userNumber, userBonus);
                    //优惠规则将超过单笔积分限制的档剔除 todo 转为自身卡等级配置的限制信息
                    //var useBonus = config.MaxBonbus > 0 ? config.MaxBonbus - userBonus : double.MaxValue;
                    var useBonus = (limitInfo != null && limitInfo.MaxBonbus > 0) ? limitInfo.MaxBonbus - userBonus : double.MaxValue;
                    var fiterCardScoreSetList = config.CardScoreSetList.Where(m => m.CardGradeID == cardTypeID).OrderByDescending(n => n.Score).ToList();
                    if (IsDateValidate && IsBonusLimitValidate && fiterCardScoreSetList.Count > 0)//有效期类型满足&&积分限制满足&&且存在积分比例
                    {

                        var macthCardScoreSetList = fiterCardScoreSetList.Where(m => request.Bonus >= m.Score && useBonus >= m.Score).ToList();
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
                                //if (result.Data.RightsList.Count == 0)
                                //{
                                //    result.Data.ListTips = $"请选择，{p.Score}积分可用";
                                //}
                                result.Data.RightsList.Add(m);
                            });
                            if (limitInfo != null && limitInfo.MaxNumber > 0)
                            {
                                result.Data.PanelTips = $"每日可用积分抵扣{limitInfo.MaxNumber}次";
                            }
                            if (limitInfo != null && limitInfo.MaxBonbus > 0)
                            {
                                result.Data.PanelTips += $"{(!string.IsNullOrWhiteSpace(result.Data.PanelTips) ? "，" : "")}每日最多可使用{limitInfo.MaxBonbus}积分抵扣";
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
                        else if (!IsBonusLimitValidate)//积分使用限制导致没有任意优惠项可选时显示
                        {
                            if (limitInfo != null && limitInfo.BonusLimitType == 1)
                            {
                                if (limitInfo.MaxBonbus > 0 && limitInfo.MaxBonbus <= userBonus)
                                {
                                    result.Data.ListTips = "已达今日积分抵扣上限";
                                }
                                else if (limitInfo.MaxNumber > 0 && limitInfo.MaxNumber <= userNumber)
                                {
                                    result.Data.ListTips = "已达今日积分抵扣次数上限";
                                }
                            }
                            else
                            {
                                result.Data.ListTips = "您已经享受过优惠了";
                            }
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
            string insertID = string.Empty;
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
                        //当前积分规则列表
                        var configSet = await bonusLimitSettingRepo.GetModel(request.MallID, request.ParkID);
                        if (configSet == null)
                        {
                            result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                            result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                            return result;
                        }

                        // 检查限制次数
                        var rightset = await GetRightSet(order.MallID, order.ParkID);
                        if (rightset != null)
                        {
                            string PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                            InsertXtdDiscountUseInfoModel insertModel = new InsertXtdDiscountUseInfoModel();
                            insertModel.identify = typeName;
                            insertModel.type = 2;
                            insertModel.minutes = minutes;
                            insertModel.amount = (int)amount;
                            insertModel.rightIds = rightID;
                            insertModel.orderRecord = request.OrderRecord;
                            var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardCode, func: InsertDiscountUseInfo, order: order, rightID: rightID, insertModel: insertModel);
                            if (res.Item1.Code != 1)
                            {
                                result.Code = res.Item1.Code;
                                result.Message = res.Item1.Message;
                                return result;
                            }
                            insertID = res.Item2;
                        }

                        #region 检查积分对应的优惠信息是否有误

                        // 获取积分Pro后台配置
                        var model = await bonusProSettingRepo.GetModel(request.MallID, request.ParkID);
                        if (model == null || model.BonusProConfigs == null || model.BonusProConfigs.Count == 0)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format($"配置信息不存在{request.MallID},{request.ParkID}");
                            return result;
                        }
                        var bonusUserInfo = await parkBonusProLogRepo.GetBonusUserInfo(request.MallID, request.ParkID, request.UID, DateTime.Now);
                        BonusProConfig bonusProConfig = null;
                        foreach (var config in model.BonusProConfigs.OrderBy(n => n.OrderIndex).ToList())
                        {
                            var bonusConfigUserInfo = bonusUserInfo.Where(n => n.ConfigID == config.ConfigID).ToList();
                            var userNumber = bonusConfigUserInfo.Count;
                            var userBonus = bonusConfigUserInfo.Sum(n => n.Bonus);
                            var cardTypeID = config.IsLimitByCard ? request.CardTypeID : 0;
                            var limitInfo = config.LimitSets != null ? config.LimitSets.FirstOrDefault(x => x.CardGradeID == cardTypeID) : null;
                            if (await ValidateDate(config) && await ValidateBonusLimit(limitInfo, userNumber, userBonus))
                            {
                                // todo 转为自身卡等级配置的限制信息
                                //var useBonus = config.MaxBonbus > 0 ? config.MaxBonbus - userBonus : double.MaxValue;
                                var useBonus = (limitInfo != null && limitInfo.MaxBonbus > 0) ? limitInfo.MaxBonbus - userBonus : double.MaxValue;
                                var count = config.CardScoreSetList.Where(m => m.CardGradeID == cardTypeID && double.Parse(rightID) == m.Score && m.Price == amount && useBonus >= m.Score).ToList().Count; if (count > 0)
                                {
                                    bonusProConfig = config;
                                    break;
                                }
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
                        var logItem = new ParkBonusProLog(order.MallID, order.OrderTradeNo, order.ParkID, order.UID, order.OpenId, bonusProConfig.ConfigID, double.Parse(rightID));
                        logItem.Mobile = order.MemberInfo.Mobile;
                        logItem.PlateNo = order.PlateNo ?? order.Barcode;
                        await parkBonusProLogRepo.InsertAsync(logItem);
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
                // 删除记录
                if (result.Code != 1 && !string.IsNullOrWhiteSpace(insertID))
                {
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.ID == insertID);
                    try
                    {
                        NLogFactory.Instance.Warn($"{request.MallID},{insertID},{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                    }
                    catch
                    {
                    }
                }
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

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightModel.RightsID);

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
                        await parkBonusProLogRepo.DeleteOneAsync(u => u.MallID == order.MallID && u.ParkID == order.ParkID && u.UID == order.UID && u.Bonus == double.Parse(rightModel.RightsID)&& u.OrderTradeNo==order.OrderTradeNo && u.CreateTime > startTime && u.CreateTime <= endTime);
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
        private async Task<bool> ValidateDate(BonusProConfig model)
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

        private async Task<bool> ValidateBonusLimit(LimitSet model, int userNumber, double userBonus)
        {
            if (model != null)
            {
                if (model.BonusLimitType == 1)
                {
                    if (model.MaxBonbus > 0 && model.MaxBonbus <= userBonus)
                    {
                        return false;
                    }
                    if (model.MaxNumber > 0 && model.MaxNumber <= userNumber)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
