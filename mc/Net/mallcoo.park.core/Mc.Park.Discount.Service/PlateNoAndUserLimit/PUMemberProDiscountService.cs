using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Discount.Service.Util;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    ///车辆 会员限制 会员权益Pro
    /// </summary>
    [ParameterCheck(true)]
    public class PUMemberProDiscountService : PlateNoAndUserLimitService, IDiscountService
    {
        public PUMemberProDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public int typeValue = 2;

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

            #region 参数验证

            if (request.CardNo == Code.CodeEnum.Exception.GetDesc() || request.Mobile == Code.CodeEnum.Exception.GetDesc()
                 || request.RefID == Code.CodeEnum.Exception.GetDesc()
                 || request.CardTitle == Code.CodeEnum.Exception.GetDesc()
                )
            {
                result.Data.Status = false;
                result.Data.IsShow = true;
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = "";
                m.Amount = 0;
                m.Minutes = 0;
                m.RightsType = 0;
                result.Data.RightsList.Add(m);
                result.Data.ListTips = "系统异常暂无法为您提供优惠";
                return result;
            }
            if (request.Bonus == -2)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"您的会员卡已冻结";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            #endregion

            var setLog = await memberProSettingRepo.GetModel(request.MallID, request.ParkID);
            if (setLog == null || !(setLog.MemberProConfigs?.Count > 0))
            {
                result.Data.Status = false;
                result.Data.IsShow = false;
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = "";
                m.Amount = 0;
                m.Minutes = 0;
                m.RightsType = 0;
                result.Data.RightsList.Add(m);
                result.Data.ListTips = "无相关配置信息";
                return result;
            }
            long CardID = -1;
            if (setLog.IsLimitByCard)
            {
                CardID = request.CardTypeID;
            }
            var discountInfo = setLog.MemberProConfigs.FirstOrDefault(x => x.CardGradeID == CardID);
            if (discountInfo == null || !discountInfo.IsOpen)
            {
                result.Data.IsShow = false;//不展示
                result.Data.Status = false;
                result.Data.ListTips = $"优惠配置信息有误";
                return result;
            }
            string PlateNo = string.Empty;
            // 检查限制次数
            var rightset = await GetModel(request.MallID, request.ParkID);
            if (rightset != null)
            {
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
                if (string.IsNullOrWhiteSpace(PlateNo))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardTypeID);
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
            var hasLog = await memberProRightsLogRepo.GetModel(request.MallID, request.ParkID, request.UID);
            if (hasLog != null)
            {
                DateTime now = DateTime.Now;
                var dateCreate = new DateTime(now.Year, now.Month, now.Day);
                if (hasLog.CreateTime < dateCreate)
                {
                    await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x =>
                    x.Set(u => u.Status, Status.Deleted).Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    hasLog = null;
                }
                else
                {
                    if (hasLog.GetHashCode() != getDiscountHashCode(discountInfo))
                        hasLog = await memberProRightsLogRepo.FindOneAndUpdateAsync(x => x.ID == hasLog.ID, x =>
                        x.Set(u => u.UseType, discountInfo.LimitType).Set(u => u.Num, discountInfo.LimitNumber)
                        .Set(u => u.Desc, discountInfo.Desc)
                        .Set(u => u.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                    result.Data.Status = true;
                    result.Data.IsShow = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = hasLog.ID;
                    m.Amount = hasLog.UseType == 0 ? hasLog.Num : 0;
                    m.Minutes = hasLog.UseType == 1 ? hasLog.Num : 0;
                    m.RightsType = hasLog.UseType;
                    m.RightsName = !string.IsNullOrWhiteSpace(hasLog.Desc) ? hasLog.Desc : "";
                    result.Data.RightsList.Add(m);
                    result.Data.IsIntellegent = setLog.IsIntellegent;
                    result.Data.IntellegentType = 1;
                    return result;
                }
            }

            // 判断是否在时间周期内
            var validDateRes = await ValidateDate(setLog);
            if (validDateRes.Code != 1)
            {
                result.Code = (int)validDateRes.Code;
                result.Message = validDateRes.Message;
                return result;
            }

            // 判断每人每天限制
            var validRes = await Validate(setLog, CardID, request.MallID, request.ParkID, request.UID);
            if (validRes.Code != 1)
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = !string.IsNullOrWhiteSpace(validRes.Message) ? validRes.Message : "您已经享受过优惠了";
                result.Data.RightsList.Add(new RightsModel());
                result.Code = (int)validRes.Code;
                result.Message = validRes.Message;
                return result;
            }

            #region

            var tempModel = new MemberProRightsLog()
            {
                MallID = request.MallID,
                ParkID = request.ParkID,
                UID = request.UID,
                CardNo = request.CardNo,
                Desc = discountInfo.Desc,
                Mobile = request.Mobile,
                Num = discountInfo.LimitNumber,
                UseType = discountInfo.LimitType,
                CreateTime = DateTime.Now,
                Status = Status.Normal
            };
            await memberProRightsLogRepo.InsertAsync(tempModel);

            #endregion

            result.Data.ShowType = 0;
            result.Data.IsShow = true; //展示
            result.Data.Status = true;
            RightsModel mm = new RightsModel();
            mm.OrderRecord = request.OrderRecord;
            mm.RightsID = tempModel.ID;
            mm.RightsType = tempModel.UseType;
            mm.Amount = tempModel.UseType == 0 ? tempModel.Num : 0;
            mm.Minutes = tempModel.UseType == 1 ? tempModel.Num : 0;
            mm.RightsName = tempModel.Desc;
            result.Data.RightsList.Add(mm);
            result.Data.IsIntellegent = setLog.IsIntellegent;
            result.Data.IntellegentType = 1;

            return result;
        }

        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            string rightID = request.RightID;
            string rightLimitID = string.Empty;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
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
                    if (request.CardTypeID <= 0)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var setLog = await memberProSettingRepo.GetModel(request.MallID, request.ParkID);
                    if (setLog == null || !(setLog.MemberProConfigs?.Count > 0))
                    {
                        result.Code = CodeEnum.ConfigIsError.GetValue();
                        result.Message = CodeEnum.ConfigIsError.GetDesc();
                        return result;
                    }
                    long CardID = -1;
                    if (setLog.IsLimitByCard)
                    {
                        CardID = request.CardTypeID;
                    }
                    var discountInfo = setLog.MemberProConfigs.FirstOrDefault(x => x.CardGradeID == CardID);
                    if (discountInfo == null)
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    // 判断是否在时间周期内
                    var validDateRes = await ValidateDate(setLog);
                    if (validDateRes.Code != 1)
                    {
                        result.Code = (int)validDateRes.Code;
                        result.Message = validDateRes.Message;
                        return result;
                    }

                    // 判断每人每天限制
                    var validRes = await Validate(setLog, CardID, request.MallID, request.ParkID, request.UID);
                    if (validRes.Code != 1)
                    {
                        result.Code = (int)validRes.Code;
                        result.Message = validRes.Message;
                        return result;
                    }

                    // discountInfo
                    if (!(discountInfo.LimitType == 0 && discountInfo.LimitNumber == amount && minutes == 0) || (discountInfo.LimitType == 1 && discountInfo.LimitNumber == minutes && amount == 0))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = "核销失败-1";
                        return result;
                    }

                    // 查出记录
                    var modelRight = await memberProRightsLogRepo.GetAsync(x => x.ID == rightID && x.Status == Status.Normal, readPreference: ReadPreference.Primary);
                    if (modelRight == null || (modelRight.Num != amount))
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = "核销失败-2";
                        return result;
                    }

                    var isSucModel = await memberProRightsLogRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID && x.Status == Status.Normal,
                         updateExp: u => u.Set(x => x.Status, Status.Freezed).Set(x => x.UseTime, DateTime.Now)
                     , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    if (isSucModel == null)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = "核销失败-3";
                        return result;
                    }
                    
                    string PlateNo = !string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode;
                    // 检查限制次数
                    var rightset = await GetModel(order.MallID, order.ParkID);
                    if (rightset != null)
                    {
                        InsertXtdDiscountUseInfoModel insertModel = new InsertXtdDiscountUseInfoModel();
                        insertModel.identify = "PU_MemberPro";
                        insertModel.type = 2;
                        insertModel.minutes = minutes;
                        insertModel.amount = (int)amount;
                        insertModel.rightIds = rightID;
                        insertModel.orderRecord = request.OrderRecord;
                        var res = await CheckDiscountUsedInfo(request.MallID, request.ParkID, rightset, PlateNo, request.UID, request.CardTypeID, func: InsertDiscountUseInfo, order: order, rightID: rightID, insertModel: insertModel);
                        if (res.Item1.Code != 1)
                        {
                            result.Code = res.Item1.Code;
                            result.Message = res.Item1.Message;
                            return result;
                        }
                        rightLimitID = res.Item2;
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
                if ((result.Code != 1 && result.Code != Code.CodeEnum.Exception.GetValue() && result.Code != Code.CodeEnum.ResourceNoEnough.GetValue()) && !string.IsNullOrWhiteSpace(rightID))
                {
                    await memberProRightsLogRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID && x.Status == Status.Normal,
                        updateExp: u => u.Set(x => x.Status, Status.Deleted).Set(x => x.UpdateTime, DateTime.Now)
                    , writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                }
                if (result.Code != 1 && !string.IsNullOrWhiteSpace(rightLimitID))
                {
                    await DeleteLimitRecord(rightLimitID);
                }
            }
            return result;
        }

        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            try
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }

                var rightModel = GetRightsInfo(request.OrderRecord, order);
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID))
                {
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightModel.RightsID);
                    await memberProRightsLogRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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

        #region 辅助函数

        /// <summary>
        /// 
        /// </summary>
        /// <param name="memberProConfig"></param>
        /// <returns></returns>
        private static int getDiscountHashCode(MemberProConfig memberProConfig)
        {
            return string.Concat(memberProConfig.LimitType, memberProConfig.LimitNumber, memberProConfig.Desc).GetHashCode();
        }

        /// <summary>
        /// 验证周期
        /// </summary>
        /// <param name="memberSet"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel> ValidateDate(MemberProSetting model)
        {
            DiscountService.ContractModel.ResponseModel result = new DiscountService.ContractModel.ResponseModel() { Code = 1 };
            if (model.DateValidityType == DateValidityType.Fixed)
            {
                if (DateTime.Now < model.StartTime || DateTime.Now > model.EndTime.Value.AddDays(1))
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在固定时间内");
                    return result;
                }
            }
            else if (model.DateValidityType == DateValidityType.Regular)
            {
                ValidateDateRange validateDateRange = new ValidateDateRange();
                bool isHoliday = await validateDateRange.IsHolidayByCommon();
                if (!isHoliday && model.ConvertTimeType == ConvertTimeType.Holiday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在法定节假日内");
                    return result;
                }

                if (isHoliday && model.ConvertTimeType == ConvertTimeType.Workday)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = string.Format("当前时间不在工作日内");
                    return result;
                }
                if (!validateDateRange.ValidWeekDay(model.Days) && model.ConvertTimeType == ConvertTimeType.WeekDays)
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
        private async Task<DiscountService.ContractModel.ResponseModel<int>> Validate(MemberProSetting setLog, long CardID, long mallID, long parkID, long uid)
        {
            DiscountService.ContractModel.ResponseModel<int> result = new DiscountService.ContractModel.ResponseModel<int> { Code = 1 };

            string value = uid.ToString();
            string prefix = "MemberProFactory_Prefix";
            if (Cache.QualificationDiscountCache.Instance.LockTake(value, prefix, 1))
            {
                try
                {
                    var discountInfo = setLog.MemberProConfigs.FirstOrDefault(x => x.CardGradeID == CardID);
                    // 验证每日，再验证周期
                    DateTime now = DateTime.Now;
                    DateTime today = new DateTime(now.Year, now.Month, now.Day);
                    // 每日次数
                    var count = await memberProRightsLogRepo.GetUseNumber(mallID, parkID, uid, today, today.AddDays(1).AddSeconds(-1));
                    if (count >= discountInfo.MaxNumber)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "您已经享受过优惠了";
                        return result;
                    }
                    DateTime startTime = today;
                    DateTime endTime = today;
                    #region 时间
                    if (discountInfo.CycleType == 1)
                    {
                        endTime = today.AddDays(1).AddSeconds(-1);
                    }
                    else if (discountInfo.CycleType == 2)
                    {
                        int week = (int)DateTime.Today.DayOfWeek;
                        if (week == 0) week = 7; //周日
                        startTime = now.Date.AddDays(-(week - 1));
                        endTime = startTime.AddDays(7).AddSeconds(-1);
                    }
                    else if (discountInfo.CycleType == 3)
                    {
                        startTime = new DateTime(now.Year, now.Month, 1);
                        endTime = startTime.AddMonths(1).AddSeconds(-1);
                    }
                    #endregion
                    var countCycle = await memberProRightsLogRepo.GetUseNumber(mallID, parkID, uid, startTime, endTime);
                    if (countCycle >= discountInfo.CycleNumber)
                    {
                        result.Code = CodeEnum.Fail.GetValue();
                        result.Message = "您已经享受过优惠了";
                        return result;
                    }
                }
                catch (Exception ex) { }
                finally
                {
                    Cache.QualificationDiscountCache.Instance.LockRelease(value, prefix);
                }
            }
            else
            {
                result.Code = Code.CodeEnum.ResourceNoEnough.GetValue();
                result.Message = $"该会员({uid})使用权益系统未分配";
            }

            return result;
        }

        #endregion

    }
}
