using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.DiscountService.ContractModel;
using Mc.Mall.Code;
using MongoDB.Driver;

using Mc.Park.Entity;
using Newtonsoft.Json.Linq;
using MallCoo.Framework.MongoDB;

namespace Mc.Park.Discount.Service
{
    /// <summary>
    /// 会员权益
    /// </summary>
    [ParameterCheck]
    public class XcMemberRightDiscountService : XcDiscountServiceBase, IDiscountService
    {
        public XcMemberRightDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }
        /// <summary>
        /// 权益优惠类型 会员权益4
        /// </summary>
        readonly int type = 4;

        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            //result.Data.DisplayOrder = 2;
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

            var rightLog = await memberRightsLogRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID
                        && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));

            if (rightLog == null)
            {
                if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }

                var memberRight = !string.IsNullOrWhiteSpace(request.CardNo)
                    ? await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && x.CardNo == request.CardNo && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.UID == request.UID)
                    : await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && x.Mobile == request.Mobile && (x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date) && x.UID == request.UID);
                if (memberRight == null)
                {
                    //与之前的区别在于，这里不再重复取会员数据,同时不判断卡等级
                    memberRight = new Entity.ParkMemberRight(request.MallID, request.UID, request.Mobile, request.RefID, request.CardNo);
                    memberRight.Right.MemberLevel = request.CardTitle;
                    memberRight.Right.CardTypeID = request.CardTypeID;
                    await parkMemberRightsRepo.InsertAsync(memberRight, MongoDB.Driver.WriteConcern.Acknowledged);
                }
                if (memberRight.Status != Park.Enum.Status.Normal)
                {
                    result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                    result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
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
                var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
                if (park == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }
                var memberRightConfig = park.MemberRights.Find(x => x.CardTypeID == request.CardTypeID);
                if (memberRightConfig == null)
                {
                    memberRightConfig = park.MemberRights.Find(x => x.MemberLevel == request.CardTitle);
                }
                if (memberRightConfig == null)
                {
                    result.Code = Code.CodeEnum.RightConfigNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightConfigNotExsit.GetDesc();
                    return result;
                }
                if ((memberRightConfig.RightType == Enum.MallAllowanceType.Cash && memberRightConfig.MemberAmount == 0)
                    || (memberRightConfig.RightType == Enum.MallAllowanceType.Time && memberRightConfig.MemberTime == 0))
                {
                    result.Code = Code.CodeEnum.RightNotExsit.GetValue();
                    result.Message = Code.CodeEnum.RightNotExsit.GetDesc();
                    return result;
                }
                memberRightConfig.MemberAmount = memberRightConfig.RightType == Enum.MallAllowanceType.Time ? 0 : memberRightConfig.MemberAmount;
                memberRightConfig.MemberTime = memberRightConfig.RightType == Enum.MallAllowanceType.Cash ? 0 : memberRightConfig.MemberTime;

                if (memberRight.Right.GetHashCode() != memberRightConfig.GetHashCode())
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(x => x.ID == memberRight.ID, x => x.Set(u => u.Right, memberRightConfig).Set(u => u.UpdateTime, DateTime.Now));
                memberRight.Right = memberRightConfig;


                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = true;
                RightsModel m = new RightsModel();
                m.OrderRecord = request.OrderRecord;
                m.RightsID = memberRight.ID;
                m.RightsType = (int)memberRight.Right.RightType;
                m.Amount = (int)memberRight.Right.MemberAmount;
                m.Minutes = (int)memberRight.Right.MemberTime;
                if (m.RightsType == 0)
                {
                    m.RightsName = $"{request.CardTitle}会员停车享受{(m.Amount / (double)100.0).ToString("0.##")}元优惠";
                    // m.RightsName = string.Format("{1}会员免{0}元停车费", (m.Amount / (double)100.0).ToString("f2"), request.CardTitle);
                }
                else if (m.RightsType == 1)
                {
                    m.RightsName = $"{request.CardTitle}会员停车享受{Revert(m.Minutes)}优惠";
                    //m.RightsName = string.Format("{1}会员免{0}停车费", Revert(m.Minutes), request.CardTitle);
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
                result.Data.RightsList.Add(new RightsModel());
                result.Data.IsShow = true;//展示
                result.Data.Status = false;//不可用
            }
            //result.Data.Status = false;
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
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var check = await CheckDiscountUsedInfo(request.MallID, order.ParkID, order.PlateNo, type, request.UID);
                    if (check.Code != 1)
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }

                    //此处需要验证memberrightsid与uid相匹配
                    var memberRight = await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UID && x.ID == rightID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }
                    if (memberRight.CreateTime < DateTime.Now.Date || memberRight.CreateTime >= DateTime.Now.AddDays(1).Date)
                    {
                        result.Code = Code.CodeEnum.RightHasExpired.GetValue();
                        result.Message = Code.CodeEnum.RightHasExpired.GetDesc();
                        return result;
                    }
                    if ((memberRight.Status != Park.Enum.Status.Normal))
                    {
                        result.Code = Code.CodeEnum.RightHasUsed.GetValue();
                        result.Message = Code.CodeEnum.RightHasUsed.GetDesc();
                        return result;
                    }
                    // 检查金额
                    if ((memberRight.Right.RightType == Enum.MallAllowanceType.Cash && memberRight.Right.MemberAmount != amount)
                       || (memberRight.Right.RightType == Enum.MallAllowanceType.Time && memberRight.Right.MemberTime != minutes))
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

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
                //if (!string.IsNullOrWhiteSpace(order.MemberRightsID) && (order.MemberRightAmountOffset > 0 || order.MemberRightTimeOffset > 0))
                if (!string.IsNullOrWhiteSpace(rightModel.RightsID) && (rightModel.Amount > 0 || rightModel.Minutes > 0))
                {
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var memberRight = await parkMemberRightsRepo.GetAsync(x => x.MallID == request.MallID && (x.CardNo == request.CardNo || x.Mobile == request.Mobile) && x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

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
