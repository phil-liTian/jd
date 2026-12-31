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
    /// 会员权益
    /// </summary>
    [ParameterCheck]
    public class CDYDMemberDiscountService : CDYDServiceBase, IDiscountService
    {
        public CDYDMemberDiscountService(long mallID)
        {
            MallID = mallID;
        }

        public long MallID { get; set; }

        private string type = "CDYDMember";

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;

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
            string PlateNo = string.Empty;
            if (!string.IsNullOrEmpty(request.ExtendFields))
            {
                var extend = JObject.Parse(request.ExtendFields);
                try
                {
                    PlateNo = (string)extend["PlateNo"];
                }
                catch (Exception ex) { }
            }

            #region 基础判断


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
                    result.Message = "已使用";
                    result.Data.IsShow = true;
                    result.Data.Status = false;
                    result.Data.RightsList.Add(new RightsModel());
                    return result;
                }

                var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
                if (park == null || park.MemberRights == null)
                {
                    result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                    result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                    return result;
                }

                var rightsSet = await GetRightSet(request.MallID, request.ParkID);
                if (rightsSet == null || rightsSet.JMRightSetO == null)
                {
                    result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                    result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
                    return result;
                }

                #region 次数限制

                if (rightsSet.JMRightSetO.DailyLimit != 0)
                {
                    var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, PlateNo, request.UID, rightsSet.JMRightSetO.DailyLimit, type: type);
                    if (check.Code != 1)
                    {
                        result.Code = check.Code;
                        result.Message = check.Message;
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.ListTips = "该车辆已享受过优惠";
                        result.Data.RightsList.Add(new RightsModel());
                        return result;
                    }
                }

                #endregion

                #region 会员优惠配置信息

                MemberRight memberRightConfig = null;
                if (request.CardTypeID != 0)
                {
                    memberRightConfig = park.MemberRights.Find(x => x.CardTypeID == request.CardTypeID);
                }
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

                #endregion

                result.Data.IsIntellegent = park.MemberRightsIsIntellegent;
                result.Data.IntellegentType = 1;
                result.Data.ShowType = 0;
                result.Data.IsShow = true;//展示
                result.Data.Status = true;
                RightsModel r = new RightsModel();
                r.OrderRecord = request.OrderRecord;
                r.RightsID = memberRight.ID;
                r.RightsType = (int)memberRightConfig.RightType;
                r.Amount = (int)memberRightConfig.MemberAmount;
                r.Minutes = (int)memberRightConfig.MemberTime;
                if (r.RightsType == 0)
                {
                    r.RightsName = $"{request.CardTitle}会员停车享受{(r.Amount / (double)100.0).ToString("0.##")}元优惠";
                }
                else if (r.RightsType == 1)
                {
                    r.RightsName = $"{request.CardTitle}会员停车享受{Revert(r.Minutes)}优惠";
                }
                result.Data.RightsList.Add(r);
            }
            else
            {
                result.Data.RightsList.Add(new RightsModel());
                result.Data.IsShow = true;//展示
                result.Data.Status = false;//不可用
            }

            #endregion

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
                    if (string.IsNullOrWhiteSpace(request.CardNo) && string.IsNullOrWhiteSpace(request.Mobile))
                    {
                        result.Code = CodeEnum.ParamsError.GetValue();
                        result.Message = CodeEnum.ParamsError.GetDesc();
                        return result;
                    }

                    var park = await parkRepo.GetAsync(x => x.MallID == request.MallID && x.Status == Park.Enum.Status.Normal && x.ID == request.ParkID);
                    if (park == null || park.MemberRights == null)
                    {
                        result.Code = Code.CodeEnum.ParkNotExsit.GetValue();
                        result.Message = Code.CodeEnum.ParkNotExsit.GetDesc();
                        return result;
                    }


                    var rightsSet = await GetRightSet(request.MallID, request.ParkID);
                    if (rightsSet == null || rightsSet.JMRightSetO == null)
                    {
                        result.Code = Code.CodeEnum.NoConfigInfo.GetValue();
                        result.Message = Code.CodeEnum.NoConfigInfo.GetDesc();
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

                    #region 次数限制

                    if (rightsSet.JMRightSetO.DailyLimit != 0)
                    {
                        var check = await CheckDiscountUsedInfo(request.MallID, request.ParkID, order.PlateNo, request.UID, rightsSet.JMRightSetO.DailyLimit, "deduction", type, InsertDiscountUseInfo, rightsSet.JMRightSetO.DailyLimit != 0, order, rightID);
                        if (check.Code != 1)
                        {
                            result.Code = Code.CodeEnum.DayUseLimit.GetValue();
                            result.Message = Code.CodeEnum.DayUseLimit.GetDesc();
                            return result;
                        }
                    }

                    #endregion

                    await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Freezed).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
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
        /// 回滚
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
                    var memberRight = await parkMemberRightsRepo.GetAsync(x => x.ID == rightModel.RightsID, readPreference: ReadPreference.PrimaryPreferred);
                    if (memberRight == null)
                    {
                        result.Code = Code.CodeEnum.RightRecordNotExist.GetValue();
                        result.Message = Code.CodeEnum.RightRecordNotExist.GetDesc();
                        return result;
                    }
                    await parkMemberRightsRepo.FindOneAndUpdateAsync(filterExp: x => x.ID == rightModel.RightsID, updateExp: u => u.Set(x => x.Status, Park.Enum.Status.Normal).Set(x => x.UpdateTime, DateTime.Now), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    await jmRightUseInfoRepo.DeleteOneAsync(x => x.OrderTradeNo == order.OrderTradeNo && x.RightID == rightModel.RightsID);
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
    }
}
