using Mc.Mall.Code;
using Mc.Park.DiscountService.ContractModel;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 定制优惠规则，可设置车牌每日使用次数
    /// 分车场配置，车场使用
    /// </summary>
    public class MallAllowancesCustomDiscountService : BaseDiscountService, IDiscountService
    {
        DZMemberRightUseInfoRepo dzMemberRightUseInfoRepo = RepositoryContainer.Resolve<DZMemberRightUseInfoRepo>();

        public MallAllowancesCustomDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = string.IsNullOrWhiteSpace(request.DiscountName) ? "商场补贴权益" : request.DiscountName;
            result.Data.ShowType = 2;
            result.Data.Status = true;

            #region 基础判断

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

            if ((request.UID == 0) || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|ExtendFields";
                return result;
            }
            var extend = JObject.Parse(request.ExtendFields);
            if (string.IsNullOrEmpty((string)extend["PlateNo"]) && string.IsNullOrEmpty((string)extend["Barcode"]))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|ExtendFields|PlateNo";
                return result;
            }

            string plateNo = string.Empty;
            if (!string.IsNullOrWhiteSpace((string)extend["PlateNo"]))
            {
                plateNo = ((string)extend["PlateNo"]).ToUpper();
            }
            else
            {
                plateNo = ((string)extend["Barcode"]).ToUpper();
            }
          
            // 基础信息
            var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }
            var rightSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
            if (rightSet == null || rightSet.MallAllowanceSetO == null || rightSet.MallAllowanceSetO.MallAllowances == null || rightSet.MallAllowanceSetO.MallAllowances.Count == 0)
            {
                result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                return result;
            }

            #endregion

            if (rightSet.MallAllowanceSetO.MallAllowanceStart <= DateTime.Now && DateTime.Now < rightSet.MallAllowanceSetO.MallAllowanceEnd)
            {
                var startTime = rightSet.MallAllowanceSetO.MallAllowanceFrequency == 0 ? rightSet.MallAllowanceSetO.MallAllowanceStart.Value : DateTime.Now.Date;
                var endTime = rightSet.MallAllowanceSetO.MallAllowanceFrequency == 0 ? rightSet.MallAllowanceSetO.MallAllowanceEnd.Value : DateTime.Now.AddDays(1).Date;

                //修改后的逻辑为先查找是否使用过优惠，如果使用过则返回错误
                var mallAllowance = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID && x.UID == request.UID && (x.CreateTime >= startTime && x.CreateTime < endTime) && x.Status == Park.Enum.Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                if (mallAllowance != null)
                {
                    result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                    result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.ListTips = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }

                // 检查车牌限制逻辑
                if (rightSet.MallAllowanceSetO.IsLimitPlate)
                {
                    var mallAllowanceList = await dzMemberRightUseInfoRepo.GetListAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID && x.PlateNo == plateNo && (x.CreateTime >= startTime && x.CreateTime < endTime) && x.Status == Enum.Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallAllowanceList?.Count >= rightSet.MallAllowanceSetO.LimitPlateCount)
                    {
                        result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                        result.Message = "该车牌的补贴已被使用";
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.ListTips = "该车牌的补贴已被使用";
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                }

                mallAllowance = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && (x.CreateTime >= startTime && x.CreateTime < endTime) && (x.CreateTime > DateTime.Now.AddHours(-1)) && x.Status == Park.Enum.Status.Normal && x.ExpireTime > DateTime.Now, readPreference: ReadPreference.PrimaryPreferred);

                MallAllowance allowance = null;
                if (!string.IsNullOrWhiteSpace(request.CardNo))
                    allowance = rightSet.MallAllowanceSetO.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Member);
                if (allowance == null)
                {
                    if (request.Bonus == -2)
                    {
                        result.Data.IsShow = false;//不展示
                        result.Data.Status = false;
                        result.Data.ListTips = $"您的会员卡已冻结";
                        return result;
                    }
                    allowance = rightSet.MallAllowanceSetO.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Register);
                }
                if (allowance == null)
                {
                    result.Code = Code.CodeEnum.AllowanceConfigNotExsit.GetValue();
                    result.Message = Code.CodeEnum.AllowanceConfigNotExsit.GetDesc();
                    return result;
                }

                if ((allowance.MallAllowanceType == Enum.MallAllowanceType.Cash && allowance.MallAllowanceAmount == 0)
                       || (allowance.MallAllowanceType == Enum.MallAllowanceType.Time && allowance.MallAllowanceTime == 0))
                {
                    result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                    result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                    return result;
                }

                MallAllowance allowanceOld = mallAllowance != null ? mallAllowance.Allowance : new MallAllowance();

                allowance.MallAllowanceAmount = allowance.MallAllowanceType == Enum.MallAllowanceType.Time ? 0 : allowance.MallAllowanceAmount;
                allowance.MallAllowanceTime = allowance.MallAllowanceType == Enum.MallAllowanceType.Cash ? 0 : allowance.MallAllowanceTime;

                // 生成记录
                if (mallAllowance == null)
                {
                    mallAllowance = new DZMemberRightUseInfo(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo);
                    mallAllowance.ParkID = request.ParkID;
                    mallAllowance.PlateNo = plateNo;
                    mallAllowance.Allowance = allowance;
                    mallAllowance.ExpireTime = endTime;
                    await dzMemberRightUseInfoRepo.InsertAsync(mallAllowance, MongoDB.Driver.WriteConcern.Acknowledged);
                }
                else
                {
                    int oldHashCode = mallAllowance.GetHashCode();
                    mallAllowance.Mobile = request.Mobile ?? "";
                    mallAllowance.CardID = request.RefID ?? "";
                    mallAllowance.CardNo = request.CardNo ?? "";
                    mallAllowance.PlateNo = plateNo;
                    mallAllowance.Allowance = allowance;
                    if ((oldHashCode != mallAllowance.GetHashCode()) || (mallAllowance.Allowance.GetHashCode() != allowanceOld.GetHashCode()))
                        await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(x => x.ID == mallAllowance.ID,
                            x => x.Set(u => u.Mobile, mallAllowance.Mobile)
                            .Set(u => u.CardID, mallAllowance.CardID)
                            .Set(u => u.CardNo, mallAllowance.CardNo)
                            .Set(u => u.PlateNo, mallAllowance.PlateNo)
                            .Set(u => u.Allowance, allowance)
                            .Set(u => u.UpdateTime, DateTime.Now));
                }

                #region 返回值处理

                result.Data.IsIntellegent = rightSet.MallAllowanceSetO.MallAllowanceIsIntellegent;
                result.Data.IntellegentType = 1;
                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = true;

                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = mallAllowance.ID;
                m.RightsType = (int)mallAllowance.Allowance.MallAllowanceType;
                m.Amount = (int)mallAllowance.Allowance.MallAllowanceAmount;
                m.Minutes = (int)mallAllowance.Allowance.MallAllowanceTime;

                if (m.RightsType == 0)
                {
                    m.RightsName = $"商场{(string.IsNullOrWhiteSpace(request.CardNo) ? "用户" : "会员")}停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                }
                else if (m.RightsType == 1)
                {
                    m.RightsName = $"商场{(string.IsNullOrWhiteSpace(request.CardNo) ? "用户" : "会员")}停车享受{Revert(m.Minutes)}优惠";
                }
                result.Data.RightsList.Add(m);

                #endregion

            }
            else
            {
                result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                return result;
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
            ParkFeeOrder order = null;
            try
            {
                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                if (string.IsNullOrEmpty(rightID))
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                    if (order == null || order.ID == 0)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var rightSet = await dzCommonRightsSetRepo.GetAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID);
                    if (rightSet == null || rightSet.MallAllowanceSetO == null || rightSet.MallAllowanceSetO.MallAllowances == null || rightSet.MallAllowanceSetO.MallAllowances.Count == 0)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    var mallAllowance = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallAllowance == null)
                    {
                        result.Code = Code.CodeEnum.AllowanceRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.AllowanceRecordNotExist.GetDesc();
                        return result;
                    }
                    if (mallAllowance.ExpireTime < DateTime.Now.Date)
                    {
                        result.Code = Code.CodeEnum.AllowanceHasExpired.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasExpired.GetDesc();
                        return result;
                    }
                    if ((mallAllowance.Status != Park.Enum.Status.Normal))
                    {
                        result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                        return result;
                    }
                    if ((mallAllowance.Allowance.MallAllowanceType == Enum.MallAllowanceType.Cash && mallAllowance.Allowance.MallAllowanceAmount != amount)
                        || (mallAllowance.Allowance.MallAllowanceType == Enum.MallAllowanceType.Time && mallAllowance.Allowance.MallAllowanceTime != minutes))
                    {
                        result.Code = Code.CodeEnum.AllowanceRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.AllowanceRecordNotExist.GetDesc();
                        return result;
                    }
                     
                    // 核销检查数量
                    if (rightSet.MallAllowanceSetO.IsLimitPlate)
                    {
                        if (order == null)
                        {
                            order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                        }
                        var startTime = rightSet.MallAllowanceSetO.MallAllowanceFrequency == 0 ? rightSet.MallAllowanceSetO.MallAllowanceStart.Value : DateTime.Now.Date;
                        var endTime = rightSet.MallAllowanceSetO.MallAllowanceFrequency == 0 ? rightSet.MallAllowanceSetO.MallAllowanceEnd.Value : DateTime.Now.AddDays(1).Date;

                        // 检查出入车牌是否受限
                        string plateNo = !string.IsNullOrEmpty(order.PlateNo) ? order.PlateNo : order.Barcode;
                        long plateCount = await dzMemberRightUseInfoRepo.CountAsync(x => x.MallID == request.MallID && x.ParkID == request.ParkID && x.PlateNo == plateNo && (x.CreateTime >= startTime && x.CreateTime < endTime) && x.Status == Park.Enum.Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);

                        if (plateCount >= rightSet.MallAllowanceSetO.LimitPlateCount)
                        {
                            // 清空权益
                            await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Deleted).Set(x => x.DeleteTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                            result.Code = Code.CodeEnum.NotEnoughUse.GetValue();
                            result.Message = "该车牌的补贴已被使用" + $"|({plateCount},{rightSet.MallAllowanceSetO.LimitPlateCount})";
                            return result;
                        }
                    }

                    await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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
            return result;
        }

        /// <summary>
        /// 回滚权益优惠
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
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var memberRight = await dzMemberRightUseInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    await dzMemberRightUseInfoRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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
