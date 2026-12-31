using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.DiscountService.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Enum;
using MongoDB.Driver;

using Mc.Park.Entity;
using System.Web;
using Mc.Park.Service.Repository;
using Newtonsoft.Json.Linq;
using MallCoo.Framework.MongoDB;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 新城 商场补贴
    /// </summary>
    [ParameterCheck]
    public class XcMallAllowanceDiscountService : XcDiscountServiceBase, IDiscountService
    {
        public XcMallAllowanceDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }
        /// <summary>
        /// 权益优惠类型 商场补贴3
        /// </summary>
        readonly int type = 3;

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();//IsShow = false/初始化为不显示（异常发生，参数不符合，补贴不在周期内），需要显示时修改该值
            result.Data.RuleName = request.DiscountName;
            //result.Data.DisplayOrder = 1;
            result.Data.Checked = true;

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
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc() + "|ExtendFields";
                return result;
            }

            if ((request.UID == 0) || (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile)))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 验证车场
            var park = await parkRepo.GetAsync(x => x.ID == request.ParkID);
            if (park == null)
            {
                result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                return result;
            }

            try
            {
                if (park.MallAllowanceStart <= DateTime.Now && DateTime.Now < park.MallAllowanceEnd)
                {
                    var startTime = park.MallAllowanceFrequency == 0 ? park.MallAllowanceStart.Value : DateTime.Now.Date;
                    var endTime = park.MallAllowanceFrequency == 0 ? park.MallAllowanceEnd.Value : DateTime.Now.AddDays(1).Date;

                    //修改后的逻辑为先查找是否使用过优惠，如果使用过则返回错误
                    //如果未使用优惠,则取当前1小时之内有效的商场补贴的数据，有可能之前没有生成
                    var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && (x.CreateTime >= startTime && x.CreateTime < endTime) && x.Status == Park.Enum.Status.Freezed, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallAllowance != null)
                    {
                        result.Code = Code.CodeEnum.AllowanceHasUsed.GetValue();
                        result.Message = Code.CodeEnum.AllowanceHasUsed.GetDesc();
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                    var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, JObject.Parse(request.ExtendFields)["PlateNo"].ToString(), type, request.UID);
                    if (check.Code != 1)
                    {
                        result.Code = check.Code;
                        result.Message = check.Message;
                        result.Data.IsShow = false;
                        result.Data.Status = false;
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                    mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && (x.CreateTime >= startTime && x.CreateTime < endTime) && (x.CreateTime > DateTime.Now.AddHours(-1)) && x.Status == Park.Enum.Status.Normal && x.ExpireTime > DateTime.Now, readPreference: ReadPreference.PrimaryPreferred);

                    MallAllowance allowance = null;
                    if (!string.IsNullOrWhiteSpace(request.CardNo))
                        allowance = park.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Member);
                    if (allowance == null)
                        allowance = park.MallAllowances.Find(x => x.MallAllowanceTarget == Enum.MallAllowanceTarget.Register);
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

                    allowance.MallAllowanceAmount = allowance.MallAllowanceType == Enum.MallAllowanceType.Time ? 0 : allowance.MallAllowanceAmount;
                    allowance.MallAllowanceTime = allowance.MallAllowanceType == Enum.MallAllowanceType.Cash ? 0 : allowance.MallAllowanceTime;

                    if (mallAllowance == null)
                    {
                        mallAllowance = new Entity.ParkMallAllowance(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo, allowance, endTime);
                        await parkMallAllowanceRepo.InsertAsync(mallAllowance, MongoDB.Driver.WriteConcern.Acknowledged);
                    }
                    else
                    {
                        int oldHashCode = mallAllowance.GetHashCode();
                        mallAllowance.Mobile = request.Mobile ?? "";
                        mallAllowance.CardID = request.RefID ?? "";
                        mallAllowance.CardNo = request.CardNo ?? "";
                        mallAllowance.Allowance = allowance;
                        if ((oldHashCode != mallAllowance.GetHashCode()) || (mallAllowance.Allowance.GetHashCode() != allowance.GetHashCode()))
                            await parkMallAllowanceRepo.FindOneAndUpdateAsync(x => x.ID == mallAllowance.ID,
                                x => x.Set(u => u.Mobile, mallAllowance.Mobile)
                                .Set(u => u.CardID, mallAllowance.CardID)
                                .Set(u => u.CardNo, mallAllowance.CardNo)
                                .Set(u => u.Allowance, allowance)
                                .Set(u => u.UpdateTime, DateTime.Now));
                    }

                    result.Data.ShowType = 0;
                    result.Data.IsShow = true;//展示
                    result.Data.Status = true;
                    RightsModel m = new RightsModel();
                    m.OrderRecord = request.OrderRecord;
                    m.RightsID = mallAllowance.ID;
                    m.RightsType = (int)mallAllowance.Allowance.MallAllowanceType;
                    m.Amount = (int)mallAllowance.Allowance.MallAllowanceAmount;
                    m.Minutes = (int)mallAllowance.Allowance.MallAllowanceTime;

                    //string discoutnDesc = string.Empty;
                    if (m.RightsType == 0)
                    {
                        m.RightsName = $"商场{(string.IsNullOrWhiteSpace(request.CardNo) ? "用户" : "会员")}停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                        //m.RightsName = string.Format("{1}免{0}元停车费", (m.Amount / (double)100.0).ToString("f2"), mallAllowance.Allowance.MallAllowanceTarget.GetDesc());
                    }
                    else if (m.RightsType == 1)
                    {
                        m.RightsName = $"商场{(string.IsNullOrWhiteSpace(request.CardNo) ? "用户" : "会员")}停车享受{Revert(m.Minutes)}优惠";
                        //m.RightsName = string.Format("{1}免{0}停车费", Revert(m.Minutes), mallAllowance.Allowance.MallAllowanceTarget.GetDesc());
                    }
                    //else
                    //{
                    //    m.RightsName = "无";
                    //    result.Data.Status = false;//不可用，当权益为0时，展示\不可用
                    //    result.Data.IsShow = true;//展示
                    //}
                    result.Data.RightsList.Add(m);
                }
                else
                {
                    result.Code = Code.CodeEnum.AllowanceNotExsit.GetValue();
                    result.Message = Code.CodeEnum.AllowanceNotExsit.GetDesc();
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();// ex.ToString();
                return result;
            }
            return result;
        }

        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            ParkFeeOrderLog log = new ParkFeeOrderLog();
            ParkFeeOrder order = null;
            try
            {
                string rightID = request.RightID;
                double amount = request.Amount;
                int minutes = request.Minutes;
                order = await parkFeeOrderRepo.GetAsync(x => x.ID == request.OrderId, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null || order.ID == 0)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                if (string.IsNullOrEmpty(rightID))
                {
                    var rightModel = GetRightsInfo(request.OrderRecord, order);
                    rightID = rightModel.RightsID;
                    amount = rightModel.Amount;
                    minutes = rightModel.Minutes;
                }
                if (!string.IsNullOrWhiteSpace(rightID) && (amount > 0 || minutes > 0))
                {
                    var check = await CheckDiscountUsedInfo(request.MallID, order.ParkID, order.PlateNo, type, request.UID);
                    if (check.Code != 1)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }

                    //televition is really a great invention
                    //var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && (x.CardNo == request.CardNo || x.Mobile == request.Mobile || x.UID == request.UID) && x.ID == order.MallAllowanceID, readPreference: ReadPreference.PrimaryPreferred);
                    var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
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

                    // 检查金额
                    if ((mallAllowance.Allowance.MallAllowanceType == Enum.MallAllowanceType.Cash && mallAllowance.Allowance.MallAllowanceAmount != amount)
                       || (mallAllowance.Allowance.MallAllowanceType == Enum.MallAllowanceType.Time && mallAllowance.Allowance.MallAllowanceTime != minutes))
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }

                    await parkMallAllowanceRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                    var useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.UID == order.UID && x.CreateTime == DateTime.Now.Date, sortExp: x => x.ID, sortType: SortType.Descending);
                    if (useInfo == null)
                    {
                        await InsertDiscountUseInfo(order, type);
                        return result;
                    }
                    useInfo = await xcDiscountUseInfoRepo.GetAsync(x => x.MallID == order.MallID && x.PlateNo == order.PlateNo && x.CreateTime == DateTime.Now.Date, sortExp: x => x.ID, sortType: SortType.Descending);
                    if (useInfo == null)
                    {
                        await InsertDiscountUseInfo(order, type);
                        return result;
                    }
                    var userUseRight = useInfo.UserUsedRightList.FirstOrDefault(x => x.UID == request.UID);
                    if (userUseRight == null)
                    {
                        var userUsedRight = new UserUsedRight();
                        userUsedRight.UID = request.UID;
                        userUsedRight.TypeList.Add(type);
                        useInfo.UserUsedRightList.Add(userUsedRight);
                    }
                    else
                    {
                        if (!userUseRight.TypeList.Contains(type))
                            userUseRight.TypeList.Add(type);
                    }
                    useInfo.UpdateTime = DateTime.Now;
                    await xcDiscountUseInfoRepo.UpdateOneAsync(x => x.ID == useInfo.ID, useInfo);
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
                //if (!string.IsNullOrWhiteSpace(order.MallAllowanceID) && (order.MallAmountOffset > 0 || order.MallTimeOffset > 0))
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    var mallAllowance = await parkMallAllowanceRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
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
                    await parkMallAllowanceRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                    await DeleteDiscountUseInfo(order, type);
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

