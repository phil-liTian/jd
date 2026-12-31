
using Mc.Park.DiscountService.ContractModel;
using Mc.Mall.Code;
using MongoDB.Driver;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Discount.Service.Util;
using System.Threading.Tasks;
using System;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 会员权益Pro,定制车牌限制
    /// 与PlateNoLimitCouponV1DiscountService有关联入场时间
    /// 提示限制内容：您本次入场优惠已使用
    /// </summary>
    [ParameterCheck]
    public class PlateNoLimitMemberProV1DiscountService : LimitRightServiceBase, IDiscountService
    {
        public PlateNoLimitMemberProV1DiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        private string type = "LRPlateNoMemberPro";
        private int typeNum = 4;
        /// <summary>
        ///  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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
             
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    if (string.IsNullOrWhiteSpace(PlateNo))
                    {
                        PlateNo = (string)extend["Barcode"];
                    }
                }
                catch (Exception ex) { }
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

            // 判断是否在时间周期内
            var validDateRes = await ValidateDate(setLog);
            if (validDateRes.Code != 1)
            {
                result.Code = (int)validDateRes.Code;
                result.Message = validDateRes.Message;
                return result;
            }
            // 检查次数限制,车牌转大写
            var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, PlateNo.ToUpper(), request.UID, CardID, request.CardNo, request.Mobile, request.OrderRecord, setLog: setLog, discountInfo: discountInfo, type: type, typeNum: typeNum, munites: request.ParkingMinutes);
            if (check.Code != 1)
            {
                check.Data.RuleName = result.Data.RuleName;
                return check;
            }

            result.Data.ShowType = 0;
            result.Data.IsShow = true; //展示
            result.Data.Status = true;
            result.Data.RightsList = check.Data.RightsList;
            result.Data.IsIntellegent = setLog.IsIntellegent;
            result.Data.IntellegentType = 1;
            #region 
            // 如果可用，查看当天入场时间内是否使用过停车券权益优惠
            if (await CheckOtherDiscount(request.ParkingMinutes, request.MallID, request.ParkID, PlateNo, typeNum))
            {
                result.Data.Status = false;
                result.Data.ListTips = "您本次入场优惠已使用";
                result.Data.RightsList.Add(new RightsModel());
            }
            #endregion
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
                    result.Message = string.Format("当前时间不在节假日内");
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

        
        #endregion

        /// <summary>
        ///  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            string rightID = request.RightID;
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
                    // 检查使用金额情况
                    if (!((discountInfo.LimitType == 0 && discountInfo.LimitNumber == amount && minutes == 0) || (discountInfo.LimitType == 1 && discountInfo.LimitNumber == minutes && amount == 0)))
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
                    if (order == null)
                    {
                        order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                        if (order == null || order.ID == 0)
                        {
                            result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                            result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                            return result;
                        }
                    }
                    // 判断限制,车牌转大写
                    string plateNo = order.PlateNo;
                    if (string.IsNullOrWhiteSpace(plateNo))
                    {
                        plateNo = order.Barcode;
                    }
                    // 如果可用，查看当天入场时间内是否使用过停车券权益优惠
                    if (await CheckOtherDiscount(order.ParkingMinutes, order.MallID, order.ParkID, plateNo, typeNum, DateTime.Parse(order.EntryTime)))
                    {
                        result.Code = -1;
                        result.Message = "您本次入场优惠已使用";
                        return result;
                    }
                    var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, plateNo.ToUpper(), request.UID, CardID, request.CardNo, request.Mobile, request.OrderRecord, setLog: setLog, discountInfo: discountInfo,  prefixT: "deduction", type: type, typeNum: typeNum, func: ChangeStatus, isNeed: false, order: order, rightID: rightID, munites: order.ParkingMinutes);
                    if (check.Code != 1)
                    {
                        WriteNLog($"核销失败|CheckDiscountUsedInfo|PlateNoLimitMemberPro|{request.MallID}|{Newtonsoft.Json.JsonConvert.SerializeObject(request)}");
                        result.Code = check.Code;
                        result.Message = check.Message;
                        return result;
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
            }
            return result;
        }

        /// <summary>
        ///  
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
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
                    // 需要删除，不然会把车牌绑定在该用户身上，导致其他用户也无法使用。
                    await memberProRightsLogRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Status.Deleted).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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

    }
}
