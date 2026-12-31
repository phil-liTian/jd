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
    /// 新能源汽车
    /// </summary>
    [ParameterCheck(false)]
    public class NewEnergyFactory : BasicParkService, IFactoryService
    {
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetNewEnergy(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //1.获取UUID
            string UUID = string.Empty;
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                    UUID = (string)extend["UUID"];
                }
                catch (Exception ex) { }
            }

            // 检查用户信息
            if (string.IsNullOrEmpty(UUID) && request.UID == 0)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"可享用户类型不符{UUID},{request.UID}");
                return result;
            }

            // 检查车牌信息
            var validatePlateNo = ValidatePlateNo(PlateNo);
            if (!validatePlateNo.Item1)
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"车牌有误{PlateNo}");
                return result;
            }
            CarType nowCarType = validatePlateNo.Item2;

            // 获取后台配置
            var model = await greenCarSettingRepo.GetModel(request.MallID, request.ParkID);
            if (model == null || (model != null && model.EVConfig == null))
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"配置信息不存在{request.MallID},{request.ParkID}");
                return result;
            }
            var nowDiscount = model.EVConfig.FirstOrDefault(x => x.CarType == nowCarType);
            if (nowDiscount == null || (nowDiscount != null && nowDiscount.FreeTargetConfigs == null))
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"优惠信息不存在{nowCarType}");
                return result;
            }

            // 判断是否在时间周期内
            var validDateRes = await ValidateDate(model);
            if (validDateRes.Code != 1)
            {
                result.Code = (int)validDateRes.Code;
                result.Message = validDateRes.Message;
                return result;
            }

            // 是否已经存在直接返回
            var rightsModel = await newEnergyUseInfoRepo.GetModel(request.MallID, request.ParkID, request.UID, UUID, PlateNo, nowCarType);
            if (rightsModel != null)
            {
                if (rightsModel.CreateTime <= DateTime.Now.AddMinutes(-10))
                {
                    await newEnergyUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightsModel.ID
                    , x => x.Set(n => n.Status, Status.Deleted).Set(n => n.UpdateTime, DateTime.Now));
                }
                else
                {
                    #region

                    FreeTargetConfig freeTargetConfigT = null;
                    if (request.UID > 0)
                    {
                        freeTargetConfigT = nowDiscount.FreeTargetConfigs.FirstOrDefault(x => x.FreeTarget == FreeTarget.Member);
                    }
                    else
                    {
                        freeTargetConfigT = nowDiscount.FreeTargetConfigs.FirstOrDefault(x => x.FreeTarget == FreeTarget.Visitor);
                    }
                    if (freeTargetConfigT != null)
                    {
                        if (((int)freeTargetConfigT.MallAllowanceType != rightsModel.DiscountType)
                            || (freeTargetConfigT.MallAllowanceType == MallAllowanceType.Cash && freeTargetConfigT.FreeAmount != rightsModel.Amount)
                            || (freeTargetConfigT.MallAllowanceType == MallAllowanceType.Time && freeTargetConfigT.FreeTime != rightsModel.Minutes)
                            || (rightsModel.PlateNo != PlateNo)
                            )
                        {
                            if (freeTargetConfigT.MallAllowanceType == MallAllowanceType.Cash)
                            {
                                rightsModel = await newEnergyUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightsModel.ID
                          , x => x.Set(n => n.PlateNo, PlateNo)
                          .Set(n => n.DiscountType, (int)freeTargetConfigT.MallAllowanceType)
                          .Set(n => n.Amount, (int)freeTargetConfigT.FreeAmount)
                          .Set(n => n.Minutes, 0).Set(n => n.UpdateTime, DateTime.Now));
                            }
                            else
                            {
                                rightsModel = await newEnergyUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == rightsModel.ID
                          , x => x.Set(n => n.PlateNo, PlateNo)
                          .Set(n => n.DiscountType, (int)freeTargetConfigT.MallAllowanceType)
                          .Set(n => n.Amount, 0)
                          .Set(n => n.Minutes, (int)freeTargetConfigT.FreeTime).Set(n => n.UpdateTime, DateTime.Now));
                            }
                        }
                    }
                    result.Data.ShowType = 0;
                    result.Data.IsShow = true; //展示
                    result.Data.Status = true;
                    RightsModel mm = new RightsModel();
                    mm.OrderRecord = request.OrderRecord;
                    mm.RightsID = rightsModel.ID;
                    mm.RightsType = rightsModel.DiscountType;
                    mm.Amount = rightsModel.Amount;
                    mm.RightsName = GetRightName(nowCarType, rightsModel);
                    mm.Minutes = rightsModel.Minutes;
                    result.Data.RightsList.Add(mm);
                    result.Data.IsIntellegent = model.IsIntellegent;
                    result.Data.IntellegentType = 1;

                    return result;
                    #endregion
                }
            }

            // 判断每人每天限制
            var validRes = await Validate(nowDiscount, request.MallID, request.ParkID, request.UID, UUID, PlateNo, nowCarType);
            if (validRes.Code != 1)
            {
                if (validRes.Code == 1207)
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = !string.IsNullOrWhiteSpace(validRes.Message) ? validRes.Message : "您已经享受过优惠了";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = (int)validRes.Code;
                    result.Message = validRes.Message;
                    return result;
                }
                result.Code = validRes.Code;
                result.Message = validRes.Message;
                return result;
            }
            else if (validRes.Code == 1 && validRes.Data == null)
            {
                if (request.UID == 0 && !string.IsNullOrWhiteSpace(UUID))
                {
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = "注册登录后可享新能源车缴费优惠";
                    result.Data.RightsList.Add(new RightsModel());
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = validRes.Message;
                    return result;
                }
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = string.Format($"优惠信息不存在");
                return result;
            }

            FreeTargetConfig freeTargetConfig = validRes.Data;

            #region

            var tempModel = new NewEnergyUseInfo()
            {
                MallID = request.MallID,
                BusiID = request.ParkID,
                UID = request.UID,
                UUID = UUID,
                Amount = freeTargetConfig.MallAllowanceType == MallAllowanceType.Cash ? (int)freeTargetConfig.FreeAmount : 0,
                Minutes = freeTargetConfig.MallAllowanceType == MallAllowanceType.Time ? (int)freeTargetConfig.FreeTime : 0,
                DiscountType = freeTargetConfig.MallAllowanceType == MallAllowanceType.Cash ? 0 : 1,
                CreateTime = DateTime.Now,
                Status = Park.Enum.Status.Normal,
                PlateNo = PlateNo,
                CarType = nowCarType
            };
            await newEnergyUseInfoRepo.InsertAsync(tempModel);

            #endregion

            result.Data.ShowType = 0;
            result.Data.IsShow = true; //展示
            result.Data.Status = true;
            RightsModel m = new RightsModel();
            m.OrderRecord = request.OrderRecord;
            m.RightsID = tempModel.ID;
            m.RightsType = tempModel.DiscountType;
            m.Amount = tempModel.Amount;
            m.RightsName = GetRightName(nowCarType, tempModel);
            m.Minutes = tempModel.Minutes;
            result.Data.RightsList.Add(m);
            result.Data.IsIntellegent = model.IsIntellegent;
            result.Data.IntellegentType = 1;

            return result;
        }

        /// <summary>
        /// 核销
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> DeductNewEnergy(DeductStandardRightsRequest request)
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
                    var logItem = await newEnergyUseInfoRepo.GetAsync(x => x.ID == rightID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null)
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }
                    if ((logItem.DiscountType == 0 && logItem.Amount < (decimal)amount) ||
                        (logItem.DiscountType == 1 && logItem.Minutes < minutes))
                    {
                        result.Code = (int)CodeEnum.Fail;
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    {
                        // 获取后台配置
                        var model = await greenCarSettingRepo.GetModel(request.MallID, request.ParkID);
                        if (model == null)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format("后台没有配置规则");
                            return result;
                        }

                        // 检查车牌信息
                        var validatePlateNo = ValidatePlateNo(logItem.PlateNo);
                        if (!validatePlateNo.Item1)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format($"车牌有误{logItem.PlateNo}");
                            return result;
                        }
                        CarType nowCarType = validatePlateNo.Item2;
                        var nowDiscount = model.EVConfig.FirstOrDefault(x => x.CarType == nowCarType);
                        if (nowDiscount == null)
                        {
                            result.Code = CodeEnum.ConfigIsError.GetValue();
                            result.Message = string.Format($"优惠信息不存在{nowCarType}");
                            return result;
                        }
                        // 判断是否在时间周期内
                        var validDateRes = await ValidateDate(model);
                        if (validDateRes.Code != 1)
                        {
                            result.Code = (int)validDateRes.Code;
                            result.Message = validDateRes.Message;
                            return result;
                        }

                        // 判断每人每天限制或活动期间限制
                        var validRes = await Validate(nowDiscount, request.MallID, request.ParkID, logItem.UID, logItem.UUID, logItem.PlateNo, logItem.CarType);
                        if (validRes.Code != 1)
                        {
                            result.Code = (int)CodeEnum.Fail;
                            result.Message = validDateRes.Message;
                            return result;
                        }

                        // 更新一下使用时间
                        await newEnergyUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
                            x => x.Set(m => m.UseTime, DateTime.Now)
                            .Set(m => m.Status, Status.Freezed)
                            .Set(m => m.OrderTradeNo, order.OrderTradeNo));
                        result.Data = new DeductRightsModel();
                        result.Data.DeductStates = 1;
                        result.Data.IsSuc = true;
                        result.Data.RightsID = rightID;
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
        /// 回滚
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackNewEnergy(RollbackStandardRightsRequest request)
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
                    var logItem = await newEnergyUseInfoRepo.GetAsync(x => x.ID == rightModel.RightsID && x.Status == Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                    if (logItem == null)
                    {
                        return result;
                    }
                    // 使用记录清空
                    await newEnergyUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == logItem.ID,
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
        /// 获取名称
        /// </summary>
        /// <param name="carType"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private string GetRightName(CarType carType, NewEnergyUseInfo model)
        {
            StringBuilder sbString = new StringBuilder();
            switch (carType)
            {
                case CarType.BEV:
                    sbString.Append($"纯电新能源车");
                    break;
                case CarType.HEV:
                    sbString.Append($"混电新能源车");
                    break;
            }
            if (model.DiscountType == 0)
            {
                sbString.Append($"停车费优惠{(model.Amount / (double)100.0).ToString("0.##")}元");
            }
            else
            {
                sbString.Append($"停车时长减免{Revert(model.Minutes)}");
            }
            return sbString.ToString();
        }

        // 纯电
        private List<string> BEVList = new List<string>()
        {
            "D","A","B","C","E"
        };
        
        // 混电
        private List<string> HEVList = new List<string>()
        {
            "F","G","H","J","K"
        };

        // 验证车牌
        private Tuple<bool, CarType> ValidatePlateNo(string plateNo)
        {
            bool isFlag = false;
            CarType type = CarType.None;
            if (!string.IsNullOrWhiteSpace(plateNo) && plateNo.Length == 8)
            {
                var plateNoThree = plateNo.Substring(2, 1);
                if (BEVList.Contains(plateNoThree))
                {
                    type = CarType.BEV;
                    isFlag = true;
                }
                else if (HEVList.Contains(plateNoThree))
                {
                    type = CarType.HEV;
                    isFlag = true;
                }
            }
            return new Tuple<bool, CarType>(isFlag, type);
        }

        /// <summary>
        /// 验证周期
        /// </summary>
        /// <param name="memberSet"></param>
        /// <returns></returns>
        private async Task<DiscountService.ContractModel.ResponseModel> ValidateDate(GreenCarSetting model)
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
        private async Task<DiscountService.ContractModel.ResponseModel<FreeTargetConfig>> Validate(EVConfig model, long mallID, long parkID, long uid, string UUID, string plateNo, CarType carType)
        {
            DiscountService.ContractModel.ResponseModel<FreeTargetConfig> result = new DiscountService.ContractModel.ResponseModel<FreeTargetConfig> { Code = 1 };
            FreeTargetConfig freeTargetConfig = null;
            if (model.FreeTargetConfigs != null && model.FreeTargetConfigs.Count > 0)
            {
                if (uid > 0)
                {
                    freeTargetConfig = model.FreeTargetConfigs.FirstOrDefault(x => x.FreeTarget == FreeTarget.Member);
                }
                else
                {
                    freeTargetConfig = model.FreeTargetConfigs.FirstOrDefault(x => x.FreeTarget == FreeTarget.Visitor);
                }
                if (freeTargetConfig != null && freeTargetConfig.FreeFrequency == 0)
                {
                    DateTime now = DateTime.Now;
                    DateTime today = new DateTime(now.Year, now.Month, now.Day);
                    // 每人每天限制
                    var count = await newEnergyUseInfoRepo.GetUseNumber(mallID, parkID, uid, UUID, plateNo, carType, today);
                    if (count > 0)
                    {
                        result.Code = CodeEnum.RightHasUsed.GetValue();
                        result.Message = "您已经享受过优惠了";
                        return result;
                    }
                }
            }
            else
            {
                result.Code = (int)CodeEnum.Fail;
                result.Message = "优惠信息不存在 Validate";
            }
            result.Data = freeTargetConfig;
            return result;
        }

        #endregion

        public NewEnergyFactory() { }

        public NewEnergyFactory(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        public Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return GetNewEnergy(request);
        }

        public Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return DeductNewEnergy(request);
        }

        public Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return RollbackNewEnergy(request);
        }
    }
}
